# Architecture Decisions and Open Questions

This is the project decision log. Record important decisions here so future implementation work does not rely on assumptions from chat discussions.

## Confirmed project decisions

### D-001 — Independent project
**Status:** Accepted

The standalone Mod Hub is a new project in `rydrakeandlonk-rgb/spectrum-mod-hub`. It is not a replacement for the current Control Center.

### D-002 — Existing production behaviour is protected
**Status:** Accepted

The existing Control Center, Event Hub and production game mods remain unchanged while standalone development proceeds. Migration work must be isolated and tested.

### D-003 — Control Center is optional
**Status:** Accepted

A supported standalone mod's core functionality must work without a Control Center account, membership, pairing code or mandatory Event Hub relay. Optional advanced integrations may remain available.

### D-004 — Direct downloads remain available
**Status:** Accepted

The Mod Hub must support direct mod downloads. A Windows installer is an additional convenience, not the only installation method.

### D-005 — Shared event contract, runtime-specific clients
**Status:** Accepted in principle

The game integrations should share a language-neutral event contract. .NET and Java require appropriate runtime-specific implementations rather than assuming one compiled library fits all games.

### D-006 — Audit before migration
**Status:** Accepted

No migration implementation should begin until the relevant existing repository has been inspected and its dependencies and behaviour recorded.

### D-007 — Proposed migration order
**Status:** Provisional

R.E.P.O. → PEAK → Minecraft → Stardew Valley. Confirm or revise after the audit.

## Open decisions

### O-001 — Website and local OAuth application structure
Options to evaluate:
- one Twitch application with separate web and native redirect flows;
- separate Twitch applications for website and local mods;
- a shared identity strategy with distinct client registrations.

Evaluate Twitch policy, redirect support, scope separation, token handling, operational simplicity and user consent. Do not choose solely for implementation convenience.

### O-002 — Website authentication purpose
Decide whether sign-in is initially required for downloads or is used only for personal features, beta access, saved mod lists and release preferences. Prefer public downloads without mandatory login unless there is a clear reason to gate them.

### O-003 — Twitch chat transport
Confirm the currently supported Twitch chat API and required scopes. Evaluate how chat delivery differs from EventSub channel-point events and how a local client should handle each.

### O-004 — Local token storage
Choose and document the storage mechanism for Windows first, then any other supported OS. Consider game server environments and headless deployments, especially Minecraft.

### O-005 — Local connection ownership
For each game, decide where the Twitch connection runs: game process, dedicated server, companion process or host machine. This is particularly important for Minecraft servers and Stardew multiplayer.

### O-006 — Optional hosted integration routing
Define how a mod selects direct Twitch versus Event Hub for each event category. Prevent duplicate event handling and make connection status visible.

### O-007 — Package format and installer technology
Choose only after the first migrated mod and dependency model are understood. Evaluate maintainability, signing, updates, repair, rollback and game-specific installation needs.

### O-008 — Hosting and deployment
Cloudflare Pages, Workers, D1 and R2 are candidates because they align with existing infrastructure. Confirm account boundaries, deployment secrets, domains, costs, backup and operational ownership.

### O-009 — Licensing and distribution
Confirm the licence for this new repository and the redistribution rights for each dependency and bundled mod-loader component. Do not redistribute third-party installers or binaries without checking their terms.

### O-010 — Public release and support policy
Define supported operating systems, game versions, beta channels, support expectations, security reporting and deprecation policy.

### O-011 — Installer trust model
Decide whether signed packages, signed manifests, code signing certificate and update channel are required for the first public Windows installer. Establish key rotation and compromised-release response.

### O-012 — Multi-streamer and collab support
Define how standalone mods support multiple broadcaster identities in one lobby, who authorises each account, how events are attributed, and whether any shared coordination necessarily requires a hosted service.

## Decision record template

For each new decision, add:

- **ID and title**
- **Status:** proposed / accepted / superseded
- **Context:** why a decision is needed
- **Options considered**
- **Decision**
- **Consequences and trade-offs**
- **Date / related issue or pull request**

Do not silently change an accepted decision. Mark it superseded and link the replacement.
