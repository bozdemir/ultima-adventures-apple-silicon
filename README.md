# Ultima Adventures — Apple Silicon (macOS) Server 🍎🗡️

Run the **[Ultima Adventures](https://www.ultima-adventures.com/)** Ultima Online
server (a RunUO 2.7 fork) on an **Apple Silicon** (M1–M4) Mac.

This repo is the **UA 2.22 server tree** plus a handful of small patches and
launcher scripts that make it build, compile its scripts, and run under macOS.
The first commit is the unmodified upstream import; the second is the macOS/arm64
work — so you can see exactly what changed with `git log -p`.

The matching client (TazUO on Apple Silicon) lives in a separate repo:
**[TazUO — Apple Silicon](https://github.com/bozdemir/TazUO/blob/apple-silicon/APPLE_SILICON.md)**.

---

## ⚠️ You must bring your own UO data files

The server needs its own copy of the UO **map / statics** files
(`Files/map*.mul`, `Files/statics*.mul`, `Files/staidx*.mul`, …). Those are
copyrighted by **Electronic Arts / Broadsword** and are **not** included here —
the `Files/` directory is git-ignored. Copy them in from your own UO install
before first run.

Also **not** in the repo (by design): world saves & backups (they contain
account credentials), bundled Windows tools (`Utilities/`), and all build
outputs.

---

## How it runs on Apple Silicon

There are no native arm64 builds of the required libraries (server `zlib`, the
FNA native stack), so the **server** runs as arch-neutral IL on **x86_64 Mono
6.12 under Rosetta 2**. (The *client* additionally runs fully native arm64 — see
its repo. The server stays on Rosetta and that's fine; it's not framerate-bound.)

Two macOS-specific problems had to be solved:

1. **Mono's runtime script compiler can't build UA's ~8000 scripts.** The file
   list (~500 KB) blows past `ARG_MAX`, and Mono's CodeDom bridge fails with an
   empty error. **Fix:** precompile the scripts to a DLL with **`mcs`** and load
   that DLL directly.
   - Why `mcs` and not Roslyn? Several UA script files contain stray **NUL
     bytes** that Roslyn rejects but `mcs` tolerates.
   - `Server/ScriptCompiler.cs` is patched so that, when
     `Scripts/Output/Scripts.CS.dll` exists **and** the env var
     `UA_PRECOMPILED=1` is set, it loads that prebuilt DLL instead of compiling.

2. **Local logins were being rate-limited.** RunUO's `IPLimiter` /
   `AccountAttackLimiter` throttled loopback connections. Patched to exempt
   `127.0.0.1` so single-box local play works.

---

## Requirements

- Apple Silicon Mac with **Rosetta 2** (`softwareupdate --install-rosetta`)
- **x86_64 Mono MDK 6.12** — the official `mono.pkg`, installed to
  `/Library/Frameworks/Mono.framework`. (`mcs` and `mono` come with it.)
- Your own **UO data files** in `Files/` (see warning above)

## 1. Build the server binary

```sh
msbuild "Adventures Server.sln" /p:Configuration=Release /restore
# -> Adventures Server.exe
```

## 2. Precompile the scripts (with mcs)

```sh
./rebuild-scripts.command      # -> Scripts/Output/Scripts.CS.dll
```

Re-run this every time you edit anything under `Scripts/`.

## 3. Run the server

```sh
./run-server.command           # sets UA_PRECOMPILED=1 and launches under Rosetta mono
```

The world boots fully (loads items/mobiles) and listens on **:2593**.

> A `NullReferenceException` in `ServerConsole.Next` only happens when stdin is
> `/dev/null` (non-interactive). In a real terminal it's harmless.

---

## Connecting the client cleanly

On startup the server runs a long **"Daily Tasks"** pass that briefly locks the
main thread. If the client connects during that window the login can hang on
"connecting", and retries can trip the (now loopback-exempt) attack limiters.
Recommended: wait until the server log prints **`End Daily Tasks`** before
launching / logging in with the client.

---

## What's patched (the whole diff)

| File | Change |
|---|---|
| `Server/ScriptCompiler.cs` | Load `Scripts/Output/Scripts.CS.dll` when `UA_PRECOMPILED=1` (bypass Mono CodeDom / ARG_MAX). |
| `Scripts/Server Functions/Accounting/IPLimiter.cs` | Exempt `127.0.0.1` from the IP connection limit. |
| `Scripts/Server Functions/Accounting/AccountAttackLimiter.cs` | Never throttle loopback logins. |
| `rebuild-scripts.command` | Compile all scripts with `mcs` → `Scripts.CS.dll`. |
| `run-server.command` | Launch under x86_64 Rosetta mono with `UA_PRECOMPILED=1`. |

`git log -p` shows every line.

---

## Credits & license

- **Ultima Adventures** — by its volunteer dev team. Per the project's
  `_README.txt`, it is distributed free and open on a **strictly not-for-profit
  basis**; using this package means agreeing to those terms. Please keep it
  non-commercial and share improvements openly.
- Built on **RunUO 2.x**.
- Ultima Online is a trademark of **Electronic Arts / Broadsword**. This repo
  ships **no** copyrighted game assets.

The Apple Silicon patches here are offered in the same free, non-commercial
spirit as the upstream project.
