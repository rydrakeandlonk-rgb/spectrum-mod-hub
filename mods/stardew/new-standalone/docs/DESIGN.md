# Stardew Stream Summons — Design Document

**Status:** Initial implementation in progress  
**Product version:** 0.1.0 development  
**Last updated:** 2026-12-31

## 1. Product goal

Create a standalone Stardew Valley SMAPI mod that lets any streamer connect their own Twitch channel and configure game reactions to Twitch activity. All event interpretation, trigger rules, and spawn decisions run locally in the mod. There is no Spectrum account, membership, pairing workflow, hosted relay, or required Spectrum service.

## 2. User experience

1. Install SMAPI and the mod.
2. Open the in-game mod configuration menu.
3. Select **Connect Twitch** and authorise the streamer's Twitch account.
4. Choose which event sources to enable: ordinary chat messages, a configured chat command, Bits, and channel point redemptions.
5. Configure each source independently: enabled state, monster count, chance, cooldown, and eventually monster pool.
6. Play while the mod listens to the connected channel.

Bits and channel point events are available only where Twitch grants the connected broadcaster the relevant feature/event permissions.

## 3. Architecture

### 3.1 Twitch transport

Owns OAuth, token refresh/revocation, Twitch EventSub WebSocket lifecycle, reconnects, and receipt of Twitch events. It does not know about Stardew monsters or spawn mechanics.

### 3.2 Event normalisation

Converts Twitch-specific payloads into provider-neutral events: event kind, viewer identity, message/command text, quantity/value, and event timestamp. Chat commands are recognised from ordinary chat messages but emitted as their own trigger kind. Initial policy: a command message triggers the command rule, not also the generic chat-message rule.

### 3.3 Trigger rules engine

Evaluates local configuration for each event source. It handles enablement, probability, channel-wide cooldown, and per-viewer cooldown. It emits a provider-neutral spawn request, not a game object.

Implementation baseline:
- Trigger kinds are independent: ordinary chat, chat command, Bits, and channel points.
- Each rule has its own enablement, spawn count, chance denominator, channel cooldown, and optional per-viewer cooldown.
- A denominator of 1 is guaranteed; 100 means a one-in-one-hundred chance.
- A failed probability roll does not consume cooldown.
- Channel and per-viewer cooldowns are recorded only for accepted events.
- Cooldown state can be reset when the game session lifecycle resets the rules engine.
- Automated tests run against this pure rules layer without SMAPI, Stardew, or Twitch references.

### 3.4 Stardew gameplay adapter

Owns progression snapshots, location eligibility, monster catalogue selection, safe tile selection, monster construction, and execution on the SMAPI game thread. It is independent of Twitch and should be reusable from local developer test commands.

### 3.5 Configuration and UI

Persists streamer preferences locally and exposes connection status and per-trigger controls in-game. No credentials are committed to source control. Token storage hardening is required before public release.

## 4. Event rules

Each trigger has independent settings:
- Enabled
- Spawn count (1–50)
- Chance denominator (1 = guaranteed; 100 = 1-in-100)
- Channel-wide cooldown (seconds)
- Per-viewer cooldown (seconds)
- Chat command text (command trigger only)

Initial defaults are disabled so installing the mod does not unexpectedly spawn monsters. Example target configuration: chat message = one monster at 1/100; Bits = five guaranteed; channel points = one guaranteed.

Bits amount scaling and channel-point reward filtering are future decisions.

## 5. Multiplayer

Only the host should own the Twitch connection and make spawn decisions. The host validates events and queues game actions. Twitch credentials are never sent to farmhands.

## 6. Security and reliability

- Use Twitch's supported desktop OAuth flow with PKCE and loopback redirect where applicable.
- Never embed a Twitch client secret in a distributed mod.
- Request minimum OAuth scopes for chat and desired channel events.
- Keep tokens out of logs and multiplayer messages.
- Refresh tokens before expiry and handle revoked grants.
- Reconnect EventSub with bounded backoff and respect reconnect handoff semantics.
- Deduplicate event deliveries using Twitch event/message IDs.
- Keep network callbacks off the game thread; enqueue work and mutate game state only on SMAPI's update thread.
- Do not contact production Spectrum endpoints from this project.

## 7. Reuse strategy

The old mod under `../standalone/` and immutable source snapshot under `../legacy/` are references only. Reuse gameplay catalogue, progression, pool, and spawn construction code selectively after removing Spectrum-specific dependencies. The new product owns its source files and project identity.

## 8. Non-goals

- No hosted event relay or mandatory backend.
- No Spectrum membership or account linking.
- No automatic deployment to the legacy mod or production services.
- No remote control dashboard required for first release.

## 9. Open decisions

- Twitch app registration/ownership and exact redirect URI strategy.
- Exact OAuth scopes and EventSub subscriptions for the supported Twitch API.
- Bits: trigger once per cheer event or scale spawn count by Bits amount.
- Channel points: all redemptions or selected reward IDs.
- Host-only connection controlling all players (initial design: yes).
- Credential storage protection across Windows/macOS/Linux.
