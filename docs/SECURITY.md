# Security Model

## 1. Security goals

The Mod Hub distributes software that can access a streamer's Twitch account and interact with local game installations. Security must be designed into the website, local clients, release pipeline and installer.

Primary goals:
- protect Twitch credentials;
- request only permissions required for documented features;
- authenticate the correct Twitch account/broadcaster;
- prevent tampered packages and unauthorised releases;
- limit server-side exposure of personal data;
- make disconnect, revocation and recovery understandable.

This is a design baseline. Confirm current Twitch policies and technical requirements before implementation or public release.

## 2. Secrets and credentials

Never embed any of the following in public source, browser code, downloadable packages or installer binaries:
- Twitch client secrets;
- Cloudflare API tokens;
- database credentials;
- private signing keys;
- webhook secrets;
- privileged service credentials.

A public OAuth client identifier is not a client secret, but its use must still be reviewed for the chosen application type and redirect flow.

Local mods should use a native-app OAuth flow and store tokens in an OS-protected credential store where available. If a platform has no secure store, document the fallback and its risks. Do not store tokens in ordinary game configuration files, logs, crash reports or exported settings.

The Mod Hub should not collect local mod tokens unless a specific feature requires it and a separate security review approves the design.

## 3. OAuth requirements

- Use the flow supported by Twitch for the application type.
- Prefer Authorization Code with PKCE for native clients where supported.
- Use cryptographically random state and PKCE verifier/challenge values.
- Validate callback state and exact redirect handling.
- Validate token and scopes before enabling protected functionality.
- Identify the authenticated Twitch user from trusted Twitch responses.
- Do not trust user IDs/names passed from local files, URLs or user-editable settings as proof of identity.
- Handle expiry, refresh where supported, revocation and explicit disconnect.
- Request minimum scopes and explain why they are needed.
- Keep website sessions separate from local game-mod tokens.

## 4. Event handling

- Treat all incoming chat and event payloads as untrusted input.
- Validate event type, required fields, lengths and encoding.
- Deduplicate using the provider's event identifier where available.
- Do not execute commands, scripts or file paths from event payloads.
- Apply rate limits and gameplay safeguards.
- Keep Twitch transport and payload parsing outside game-action code.
- Avoid persistent storage of chat content unless required and disclosed.

## 5. Web/API security

- Use HTTPS for all production endpoints.
- Protect OAuth callbacks against CSRF and redirect abuse.
- Use secure, HttpOnly, SameSite cookies for web sessions as appropriate.
- Apply least privilege to Worker bindings and deployment credentials.
- Validate all release metadata and maintainer inputs.
- Rate-limit sensitive endpoints.
- Keep admin/publishing endpoints separate from public catalogue/download endpoints.
- Do not expose internal storage keys or privileged database operations.
- Log security-relevant actions without logging tokens or unnecessary personal data.

## 6. Release integrity and installer safety

- Publish packages from a controlled, auditable release workflow.
- Generate a cryptographic hash for every release artifact.
- Verify hashes before installation and update.
- Consider signed manifests/packages and a key-rotation/revocation plan before public installer distribution.
- The installer must only write to a user-confirmed game installation and declared mod locations.
- Back up files/configuration before replacement.
- Never run arbitrary scripts embedded in a mod package.
- Avoid automatic privilege elevation; explain any operation that requires it.
- Provide rollback or repair where practical.
- Do not download and execute an update without verifying its origin and integrity.

## 7. Privacy and data minimisation

Define and publish:
- what data is collected;
- why it is collected;
- where it is stored;
- how long it is retained;
- how users disconnect Twitch;
- how users request deletion where applicable;
- whether telemetry or crash reporting is opt-in.

Initial preference:
- do not centralise chat messages;
- do not store Twitch tokens server-side for local mods;
- avoid unnecessary download/user analytics;
- redact IDs and payloads in diagnostics unless essential;
- make diagnostic uploads opt-in.

## 8. Threat scenarios to test

- OAuth callback forged or state mismatch.
- User authorises the wrong Twitch account.
- Token expires or is revoked while the game is running.
- WebSocket disconnect/reconnect creates duplicate subscriptions.
- Malformed or oversized chat/event payload.
- A release manifest is altered.
- Package download is truncated or replaced.
- Installer targets the wrong game directory.
- Malicious or compromised release workflow attempts to publish an artifact.
- Optional hosted service is unavailable or returns invalid data.
- Logs or crash dumps accidentally contain credentials.

## 9. Release gate

No public standalone release should ship until:
- OAuth flow and token handling have been reviewed;
- required scopes are justified and tested;
- release hashes are verified by the installer/manual verification process;
- publishing permissions are least-privilege;
- logs are checked for credential leakage;
- privacy and support documentation is available;
- a security issue reporting route is documented.
