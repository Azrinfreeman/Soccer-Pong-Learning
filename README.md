# Soccer Pong Learning — World Cup Bahasa Melayu

Unity 6 educational pong game built for Hanana Academy pupils. Score a goal,
hear a Bahasa Melayu word, and pick the matching picture to earn stars.

**Play the live demo:** https://azrinfreeman.github.io/Soccer-Pong-Learning/

![Main menu](Docs/media/menu.webp)
![Poster](Docs/media/poster.webp)

## Gameplay

- **1P vs AI** — drag the paddle with the mouse, or use `W`/`S` (arrow keys also work)
- **2P local** — `W`/`S` vs `↑`/`↓` on one keyboard
- Every goal triggers a Malay vocabulary question (audio + picture choices)
- Power-ups, countdown kick-off, learner profiles and a ranking board

## Portfolio demo mode (WebGL)

The browser build runs fully offline:

- No requests to the production server — scores/profiles stay in browser
  storage (with an in-memory fallback inside sandboxed portfolio embeds)
- `PORTFOLIO_DEMO` scripting define (WebGL only) selects the local backend
- One-click guest mode: "Main sebagai Tetamu" creates a guest profile instantly
- Backend endpoints are never hardcoded: `BackendConfig` ScriptableObjects
  (`BackendConfigProduction` for Android, `BackendConfigDemo` for Web) drive
  `IScoreBackend` (`RemoteScoreBackend` / `LocalScoreBackend`)

The Android build still uses the real `app-hanana.com` score server via the
production config asset.

## Building the WebGL demo

In the Unity Editor:

1. `Tools > Portfolio Demo > Create Backend Configs` (once)
2. `Tools > Portfolio Demo > Apply Web Release Settings`
3. `Tools > Portfolio Demo > Optimize WebGL Media (large files)`
4. Build with target **WebGL** into `Build/WebGL`

GitHub Pages hosting notes: Gzip + Decompression Fallback ON, Data Caching OFF
(no custom response headers on Pages; IndexedDB unavailable in sandboxed iframes).

Deploy: zip `Build/WebGL` as `soccer-pong-webgl.zip`, attach it to a GitHub
release, then run the **Deploy WebGL demo** workflow on `main` with that tag.

## Disclosure

Built at Hanana Academy Sdn Bhd and cleared for public portfolio release.
The browser demo disables remote reporting and runs with local rankings only.
