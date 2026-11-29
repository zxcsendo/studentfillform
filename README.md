# FillupForm

Standalone **student fill-up / registration** WinForms app for Datamex College of Saint Adeline.

Separate from `vb10LanBased` so fill-up and registrar do not share one solution. Both talk to the same SQL database.

## Theme

Matches the registrar (ClientPC) Datamex look:

- Maroon `#800020` / dark `#5c0017`
- Soft blush page gradients
- Georgia brand headlines, Segoe UI body
- Pill inputs, primary/ghost buttons
- Sticky brand top bar + connection chip (layout cleanup vs old ServerPC)

## Database

| Setting | Value |
|--------|--------|
| Database | `StudentInformationSystem` |
| Table | `Students` (same columns as ClientPC registrar) |
| Auth | `sis_user` / `Sis@12345` |
| Local | `lan_ip.txt` → `127.0.0.1` → `.\SQLEXPRESS` |
| Remote Wi‑Fi | `lan_ip.txt` → `192.168.100.171` → `192.168.100.171,1433` |

Edit `lan_ip.txt` (copied next to the EXE on build). Restart the app after changing it.

## How to run (this PC)

1. Build: `build.bat` or MSBuild the `.vbproj`
2. Or double-click Desktop `RUN-FILLUPFORM.bat` (after first build)
3. Title bar / chip should show SQL target
4. Submit → “Registration saved.”

## Pairing with registrar on the other PC

1. Same Wi‑Fi / LAN as the SQL host
2. On the **SQL host** (usually registrar PC): SQL Express listening on TCP **1433**, firewall open, DB + `sis_user` ready
3. On **this fill-up PC**: set `bin\Debug\lan_ip.txt` to the registrar Wi‑Fi IP (e.g. `192.168.100.171` from `wireless.txt`) — **not** `127.0.0.1` when SQL is remote
4. `ping` that IP, then run FillupForm
5. On registrar PC run **ClientPC** — new rows appear in Students / live sync

Keep using `vb10LanBased\ClientPC` for registrar; use **this** project only for fill-up.
