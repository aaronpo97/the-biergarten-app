---
title: 'User Authentication Flow — Error Handling'
description: 'Shared GlobalExceptionFilter mapping used by every authentication flow.'
---

Global exception mapping performed by `Biergarten.Api`'s `GlobalExceptionFilter`.
Applies uniformly across every authentication endpoint (registration, login,
refresh, confirm, resend, update-username/email/password/profile,
delete-account) — see the per-flow diagrams for where each exception type is
thrown.

```mermaid file=./error-handling.mmd

```
