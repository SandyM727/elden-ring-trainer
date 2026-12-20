# Anti-Cheat Notes

Elden Ring ships with Easy Anti-Cheat (EAC). The trainer's `StealthBypassService`
checks for EAC presence before enabling memory writes. **Do not use in online /
multiplayer sessions** — FromSoftware issues permanent bans.

Recommended: launch the game in **offline mode** (in-game menu) before attaching.
The `StealthBypassService` refuses to activate when `EasyAntiCheat.exe` is
detected.