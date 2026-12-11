# Azure DevOps Pipeline Setup

This document explains how to set up the Azure DevOps pipeline for running Playwright E2E tests.

## Pipeline Configuration

The pipeline is defined in `e2e.yaml` and includes:
- Installing Node.js and dependencies
- Installing Playwright Chromium browser
- Running E2E tests
- Publishing test results and reports as artifacts

### Self-Hosted Agent Pool Requirement

**Important:** This pipeline runs on a **self-hosted agent pool** (`Self-Hosted DotNet4X`). This is required because:
- The pipeline retrieves MFA codes from Gmail via IMAP (port 993)
- The playwright tests that involve email functionality (e.g. making sure notification emails are sent) require access to external email servers
- Azure Hosted agents block outbound TCP requests on port 993
- A self-hosted agent with unrestricted network access is necessary for email functionality

If you need to run this pipeline, ensure you have a self-hosted agent pool configured with access to external SMTP/IMAP services.

## Required Pipeline Variables

Before running the pipeline, configure the following variables in Azure DevOps:

### Variable Group Setup

1. In Azure DevOps, go to **Pipelines** → **Library**
2. Create a new Variable Group named `E2E-Test-Variables`
3. Add the following variables:

| Variable Name | Description | Secret |
|--------------|-------------|--------|
| `BASE_URL` | Application base URL (e.g., `https://tss-sst-app.dev.tc.canada.ca/`) | No |
| `GMAIL_USER` | Gmail address for receiving MFA codes | No |
| `GMAIL_APP_PASSWORD` | Gmail app password (16 chars, no spaces) | **Yes** |
| `APPLICANT_USER_EMAIL` | Test applicant user email | No |
| `APPLICANT_USER_GCKEY_NAME` | Test applicant GCKey username | No |
| `APPLICANT_USER_GCKEY_PASSWORD` | Test applicant GCKey password | **Yes** |
| `PASS_OFFICE_ADMIN_USER_EMAIL` | Test pass office admin email | No |
| `PASS_OFFICE_ADMIN_USER_GCKEY_NAME` | Test pass office admin GCKey username | No |
| `PASS_OFFICE_ADMIN_USER_GCKEY_PASSWORD` | Test pass office admin GCKey password | **Yes** |

4. Link the variable group to your pipeline

## Gmail App Password Setup

The pipeline requires a Gmail App Password for fetching MFA codes:

1. Go to [Google Account Security](https://myaccount.google.com/security)
2. Enable 2-Step Verification if not already enabled
3. Go to [App Passwords](https://myaccount.google.com/apppasswords)
4. Generate a new app password for "Mail"
5. Copy the 16-character password (no spaces)
6. Add it to your pipeline variables as `GMAIL_APP_PASSWORD`

## Test Results

After each pipeline run, the following artifacts are published:

- **playwright-report**: HTML test report with screenshots and traces
- **test-results**: Raw test results including videos and screenshots
- **auth-state**: Authentication state files (for debugging)

To view the HTML report:
1. Go to the pipeline run
2. Click **Artifacts**
3. Download `playwright-report`
4. Extract and open `index.html` in a browser

## Triggering the Pipeline

The pipeline automatically runs when:
- Code is pushed to `main` or `develop` branches
- Changes are made in the `Tests/E2E/TSS.E2E.Playwright` directory

## Local Testing

To run tests locally with the same configuration:

```bash
# Set CI environment variable
$env:CI = "true"

# Run tests
npm test

# View report
npm run test:report
```

## Troubleshooting

### Tests failing in CI but passing locally
- Check that all environment variables are set correctly
- Verify the BASE_URL is accessible from Azure DevOps agents
- Review authentication state artifacts for session issues

### Browser installation failures
- The pipeline uses `npx playwright install --with-deps` to install browsers with system dependencies

### Timeout issues
- The pipeline has a 30-minute timeout
- Individual tests timeout after 60 seconds (configurable in `playwright.config.ts`)
- MFA email fetching has a 60-second timeout

## CI-Specific Configuration

The `playwright.config.ts` automatically adjusts settings when `CI` environment variable is set:
- Enables JUnit XML reporter for Azure DevOps integration
- Sets retries to 2 (for flaky test handling)
- Limits workers to 1 (serialized execution)
- Enables `ignoreHTTPSErrors` for self-signed certificates
- Enforces `forbidOnly` (prevents `.only` in tests)
