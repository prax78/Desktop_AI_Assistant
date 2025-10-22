Contributing to IntelliShell

Thank you for your interest in contributing to IntelliShell. This document explains how to get started, how to report issues, and guidelines for contributing code, documentation, and security disclosures.

Getting started

1. Fork the repository and clone your fork locally.
2. Ensure you have the prerequisites installed (see `readme.md`).
3. Create a feature branch: `git checkout -b feat/your-feature`.
4. Run the app and tests (if any) before submitting changes.

How to report issues

- Use the repository's Issues tab to report bugs, propose enhancements, or request features.
- Provide steps to reproduce, expected vs actual behavior, environment details (OS, .NET version), and relevant logs or screenshots.

Pull requests

- Base branch: `master` (or follow the repository's branching policy).
- Write clear, focused PRs. One feature/bug per PR is preferred.
- Include a description of what the change is, why it's needed, and any testing notes.
- Update documentation or README when adding features or changing behavior.

Coding guidelines

- Follow existing code style and patterns in the project.
- Keep changes small and focused.
- Include unit tests where appropriate.

Security and responsible disclosure

IntelliShell executes generated scripts on the local machine. This can be dangerous. If you discover a security vulnerability:

1. Do not post details publicly.
2. Open a private issue describing the vulnerability and how to reproduce it.
3. If the vulnerability involves sensitive data or active exploitation, contact the maintainers directly (provide email/contact in your issue) and avoid sharing proofs of concept in public until a fix is available.

Privacy

- Do not include secrets, API keys, or other sensitive data in commits or PRs.
- Use environment variables or local configuration files (excluded from version control) to manage credentials.

Style and formatting

- Keep code readable and well-documented.
- Use meaningful commit messages.

License

By contributing to this project, you agree that your contributions will be licensed under the project's MIT License.

Thank you for helping improve IntelliShell.