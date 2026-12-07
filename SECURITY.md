# Security Policy

## Supported Versions

Use this table to get the supported version of the project and its security status.

| Version | Supported |
|---------|-----------|
| Latest  | :white_check_mark: Security fixes applied |

## Reporting Vulnerabilities

If you discover a security vulnerability in this project, please report it responsibly by:

1. **Do not** create a public issue about the vulnerability
2. **Do** send an email to codelab.italia@gmail.com with a detailed description of the issue
3. Include as much information as possible:
   - Type of vulnerability
   - Affected components or files
   - Steps to reproduce
   - Potential impact
   - Suggested fix (if available)

## Security Best Practices

This project follows these security practices:

- **Input Validation**: All user inputs are validated to prevent injection attacks
- **Dependency Management**: NuGet packages are regularly updated to their latest stable versions
- **No Secrets in Code**: No API keys, passwords, or tokens are hardcoded in the source
- **Regular Updates**: Dependencies (especially Raylib-cs) are kept up to date
- **Minimal Permissions**: The application only requests window and input permissions

## Preferred Reporting Method

Please report security issues directly via email to codelab.italia@gmail.com. We will acknowledge receipt within 48 hours and will aim to provide a preliminary response within 5 business days.

## Public Disclosure

We ask that security researchers allow us a reasonable period of time to resolve the issue before public disclosure. We will credit security researchers in the README (unless otherwise requested) for their contribution to keeping this project secure.