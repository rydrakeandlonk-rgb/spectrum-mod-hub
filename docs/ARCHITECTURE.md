# Architecture

## 1. High-level shape

The Mod Hub is an independent product with three main surfaces:

1. **Web Mod Hub** — catalogue, Twitch website sign-in, documentation and download experience.
2. **Local game integrations** — each installed mod authenticates its broadcaster and receives Twitch events locally.
3. **Optional Spectrum services** — Control Center, Event Hub and other hosted services remain available as opt-in enhancements, not prerequisites for core standalone functionality.

Conceptual flow:

```text
                  +-----------------------------+
                  |       Spectrum Mod Hub      |
                  | Website / Catalogue / Auth  |
                  | Release API / Downloads     |
                  +--------------+--------------+
                                 |
                        signed release metadata
                         and downloadable files
                                 |
             +-------------------+-------------------+
             |                   |                   |
        +----v-----+        +----v-----+        +----v------+
        |  R.E.P.O.|        |   PEAK   |        |  Stardew  |
        |  .NET    |        |  .NET    |        |  .NET     |
        +----+-----+        +----+-----+        +----+------+
             |                   |                   |
             +-------------------+-------------------+
                                 |
                       normalized event contract
                                 |
                         Twitch client adapter
                                 |
                         Twitch OAuth / APIs
                                 |
                              Twitch

        +--------------------------------------------------+
        | Minecraft Fabric mod: Java implementation        |
        | Implements the same event contract independently |
        +---------------------------+----------------------+
                                    |
                              Twitch APIs

        Optional: local mods may connect to approved
        Spectrum hosted services for advanced features.
```

The diagram is conceptual. It does not prescribe that every game shares one compiled library. .NET and Java require runtime-appropriate implementations that conform to the same documented event contract.

## 2. Separate identity domains

Website sign-in and local mod authentication solve different problems.

### Website identity
- Twitch OAuth establishes the identity of the person using the website.
- The website creates its own secure session.
- Website login controls website account features, such as saved preferences or download history if those are introduced.
- A website session must not be copied into a game mod or treated as a local Twitch API token.

### Local mod identity
- The mod initiates its own native-app OAuth flow.
- The streamer authorises the local application and required scopes.
- The mod stores its token using an appropriate OS-protected credential store where available.
- The mod validates the token and confirms the broadcaster identity before enabling broadcaster-specific features.
- The mod can be connected even if the user has never signed in to the website.

A website login is not a prerequisite for local Twitch connection, and local connection is not proof of website login.

## 3. Twitch connectivity

### Authentication
Use a native-app OAuth approach appropriate to Twitch's current supported flows. Authorization Code with PKCE is the leading candidate for desktop clients. The implementation must be checked against current Twitch documentation before coding.

- No client secret in a game mod, installer or browser bundle.
- Use exact registered redirect URIs and state validation.
- Validate tokens and required scopes.
- Handle expiration, refresh where supported, revocation and user disconnect.
- Do not log access or refresh tokens.
- Avoid collecting or retaining credentials on the Mod Hub server unless there is a documented need.

### Event transport
Twitch EventSub WebSockets are the leading candidate for local event delivery. The client must manage:
- WebSocket session establishment.
- Subscription creation and required authorization.
- Welcome, keepalive and reconnect messages.
- Session-reconnect handoff.
- Revocation and notification messages.
- Backoff and retry limits.
- Duplicate notification handling.
- Graceful shutdown and user-visible connection status.

Chat delivery may use a Twitch-supported chat interface appropriate to the scopes and current API requirements. Do not assume chat messages and channel-point redemptions use the same subscription mechanism or permission scopes.

### Broadcaster and channel identity
The authenticated Twitch identity must be authoritative. Do not accept an arbitrary broadcaster ID or username from a local config file as sufficient authorisation. If the product supports a mod running for a channel other than the authenticated account, design an explicit, authorised role model for that use case.

## 4. Shared event contract

The .NET and Java clients should emit the same logical event shape. The exact schema is a Phase 2 deliverable, but should contain fields equivalent to:

- schema version
- event type
- unique source event ID
- event timestamp
- broadcaster/channel ID
- actor/user ID where available
- actor display name where available
- message or redemption details relevant to that event
- source and delivery metadata needed for diagnostics

Principles:
- Preserve Twitch's unique event ID for deduplication.
- Keep raw Twitch payloads out of game logic.
- Normalise optional fields without inventing values.
- Version the contract and test both language implementations against shared fixtures.
- Do not include OAuth tokens or secrets in events.
- Avoid storing message content longer than required for processing.

A game mod should consume an interface resembling “event received” and translate supported event types into game-specific actions. It should not need to understand OAuth or WebSocket protocol details.

## 5. Game adapters

Each game retains its own responsibilities:
- game lifecycle and framework hooks;
- gameplay actions and validation;
- game-specific settings;
- multiplayer/server authority;
- compatibility with game and mod-loader versions;
- local test mode and diagnostics.

Shared Twitch code must not absorb game-specific rules. The goal is a reusable transport/authentication layer plus a stable event contract, not a universal game-mod framework.

## 6. Optional hosted integrations

Control Center and Event Hub remain separate, existing systems. Standalone mods may expose optional adapters for capabilities that genuinely require hosted coordination, for example:
- charity donation fan-out across channels or game instances;
- coordinated multi-streamer lobbies;
- centralised configuration or management;
- community membership or guest permissions;
- other server-side workflows.

Rules:
- Core standalone operation must not silently depend on these services.
- The user must be able to see whether an optional service is connected.
- Failure of an optional service must not disable unrelated local Twitch functionality.
- Define an explicit event-source mode or routing policy to prevent the same event being processed both directly and through Event Hub.
- Document which features are standalone, hosted-enhanced, or hosted-only.

## 7. Mod Hub web/API layer

Candidate deployment (to be confirmed):
- Cloudflare Pages or equivalent for the frontend.
- Cloudflare Workers for API/auth endpoints.
- Cloudflare D1 for catalogue and release metadata.
- Cloudflare R2 for release packages and installer binaries.

Suggested responsibilities:
- Website OAuth callback and secure session lifecycle.
- Public catalogue and release metadata.
- Download authorisation and rate limiting where needed.
- Maintainer-only release publishing.
- Package hash and metadata delivery.
- Audit trail for release publication.

Do not place private signing keys or Twitch client secrets in client-side configuration. Use platform secret storage for server-side credentials. Public release files may be served through signed or public URLs depending on the final distribution policy.

## 8. Release manifest

Define a versioned machine-readable manifest for every release. Candidate fields:

- product/mod identifier
- game identifier
- semantic version
- release channel (stable, beta, alpha)
- release date
- supported game versions
- supported loader/framework versions
- operating system / architecture if relevant
- package format and download location
- cryptographic package hash
- required dependencies and minimum versions
- optional dependencies
- install instructions or installer handler identifier
- changelog URL/text
- deprecation and known-issue notes

The manifest schema must be validated before a release is published. The installer and website should consume the same manifest to avoid inconsistent requirements.

## 9. Installer architecture

The installer is a separate client that consumes the public release manifest.

Core responsibilities:
- detect known game installations;
- let the user confirm the target path;
- validate game and loader versions;
- verify package integrity before installation;
- install only the files declared by the package;
- preserve user configuration and back up files before replacing them;
- support update, repair and uninstall;
- provide clear failure messages and logs.

Each game has a dedicated installation handler. Never assume that BepInEx, SMAPI and Fabric have interchangeable directory layouts or dependency rules.

Direct manual downloads remain available.

## 10. Data minimisation and observability

Collect only what is required to operate the service. The initial product does not need detailed viewer analytics. Avoid central storage of chat content. Logs should focus on operational events (connection state, subscription state, package version, error category) and redact tokens and personal data.

Any telemetry, crash reporting or download analytics should have a documented purpose, retention period and user-facing disclosure. Prefer opt-in for diagnostic uploads.


## 11. In-repository game source organisation

The Mod Hub repository also serves as the migration workspace. Each game has two intentionally separate areas:

- `mods/<game>/legacy/`: frozen source snapshot from the existing production repository, pinned to an immutable commit.
- `mods/<game>/standalone/`: new independent implementation and its build/package configuration.

This is a source-management convention, not a runtime dependency. The standalone projects must not import or execute code from the legacy folders at runtime. Copy relevant source into standalone when beginning a migration, then refactor it there. Keep provenance and comparison information in the baseline manifest.

A baseline import must be a real, verified source snapshot. Empty directories and explanatory README files are scaffolding only, not a substitute for importing the original files.
