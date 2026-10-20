# REA engine setup — Windows host + `rea-linux` WSL distro

Last updated: 2026-10-20

Two REA MCP servers are configured side by side in `C:\Users\lego37\.config\opencode\opencode.json`:

| Server | Runs on | Purpose |
|---|---|---|
| `rea` | Windows (Node 24) | Static analysis with Ghidra, Android (jadx), apktool |
| `rea-wsl` | `rea-linux` (Ubuntu 24.04, WSL1) | Everything Linux-only: Kuna, PTY capture, gdb, rizin, binwalk, unblob, tshark, pwntools |

Both expose the same 207 MCP tools; what differs is which engines are present behind them.

---

## 1. Windows server (`rea`)

```
command: C:\Program Files\nodejs\node.exe
         C:\Users\lego37\AppData\Roaming\npm\node_modules\rea-agents\scripts\rea.mjs mcp
```

Environment:

| Variable | Value |
|---|---|
| `GHIDRA_INSTALL_DIR` | `C:\Tools\ghidra_12.1.4_PUBLIC` |
| `JAVA_HOME` | `C:\Program Files\Eclipse Adoptium\jdk-25.0.4.101-hotspot` |
| `REA_JADX_MCP_JAR` | `C:\Tools\rea-android\jadx-headless-mcp-0.7.1-all.jar` |
| `REA_APKTOOL_COMMAND` | `C:\Tools\apktool\apktool.bat` |

Installed:

| Engine | Version | Notes |
|---|---|---|
| Ghidra | 12.1.4 | `rea doctor` → healthy |
| jadx bridge | 0.7.1 | SHA-256 verified against REA's pin `6e5eacf5…ff75` |
| apktool | 2.12.1 | jar + `.bat` wrapper in `C:\Tools\apktool` |
| adb | pre-existing | `C:\adb\adb.exe` |
| Frida | bundled | `rea-agents\node_modules\frida` |

Ghidra path note: the user environment variable and this config both point at `C:\Tools\ghidra_12.1.4_PUBLIC`.
A second copy exists under `Downloads\ghidra_12.1.4_PUBLIC_20260921\` — the stable `C:\Tools` copy is the configured one.

---

## 2. WSL server (`rea-wsl`)

```
command: C:\Windows\System32\wsl.exe -d rea-linux -- /bin/sh -lc "/usr/local/bin/rea mcp"
```

Distro: Ubuntu 24.04.5 base rootfs, registered as `rea-linux`, WSL1 (no virtualization available on this host).
REA 6.7.0 runs on Node 22.23.3 at `/usr/local/lib/nodejs/` (Node 24 cannot exec on WSL1).

Environment is set twice, on purpose:

* `/etc/profile.d/rea.sh` — applies to every login shell, so both `rea mcp` and PTY-captured commands inherit it.
* The `rea-wsl` block in `opencode.json` — makes the values explicit next to the server definition.

| Variable | Value |
|---|---|
| `REA_KUNA_COMMAND` | `/usr/local/bin/kuna` |
| `REA_PWNTOOLS_PYTHON` | `/usr/bin/python3` |
| `REA_APKTOOL_COMMAND` | `/usr/local/bin/apktool` |
| `REA_BINWALK_COMMAND` | `/usr/local/bin/binwalk` |
| `REA_UNBLOB_COMMAND` | `/usr/local/bin/unblob` |
| `REA_SIGROK_COMMAND` | `/usr/bin/sigrok-cli` |
| `REA_SIGROK_PRLIMIT_COMMAND` | `/usr/bin/prlimit` |

Installed (verified working through MCP):

| Engine | Version | Path | Used by |
|---|---|---|---|
| Kuna | 1.946 | `/opt/kuna/kuna-v1.946-linux-x86_64/kuna` | deep analysis, `binary_overview`, decompile |
| pwntools / pyelftools / unicorn | 4.15.0 / 0.33 / 2.1.2 | `/usr/bin/python3` | `inspect_binary_layout`, `inspect_recorded_crash` |
| gdb | 15.1 | `/usr/bin/gdb` | `start_gdb_session`, `gdb_console` (MI3) |
| rizin | 0.9.1 (static) | `/opt/rizin` → `/usr/local/bin/rizin` | `execute_rizin_command` |
| binwalk | 3.1.0 (built from source) | `/usr/local/bin/binwalk` | `inspect_firmware_regions` |
| unblob | 26.6.4 | `/usr/local/bin/unblob` | `extract_firmware` |
| apktool | 2.12.1 | `/usr/local/bin/apktool` (jar lives on `C:\`) | `inspect_apktool_client`, `decode_android_resources` |
| tshark / capinfos | 4.2.2 | `/usr/bin` | `inspect_pcap_capture` |
| binutils (objdump) | 2.42 | `/usr/bin/objdump` | `inspect_with_objdump` |
| sigrok-cli | 0.7.2 | `/usr/bin/sigrok-cli` | installed, but see gaps |
| python3 / pip | 3.12.3 / 24.0 | `/usr/bin` | general |

---

## 3. Known gaps

| Capability | Status | Cause |
|---|---|---|
| `start_rizin_debug_session` | fails (`cleanup_incomplete`) | WSL1 has no `/proc/PID/mem`; REA cannot verify inferior detach within 1 s |
| sigrok decode tools | rejected | `sigrok-cli --version` prints nothing and exits 0 in WSL1 (no USB backend); REA's version probe fails |
| sqlite inspection in WSL | unavailable | requires Node ≥ 24.15; Node 24 cannot exec on WSL1 |
| Kuna on Windows | refused | REA only admits Kuna on Linux/macOS (process-tree ownership) |
| Hopper | impossible | macOS only |
| IDA / JEB | not configured | need the paid product + upstream MCP registration (`REA_IDA_MCP_CONFIG`, `REA_JEB_MCP_URL`) |
| macOS-native ops (9) + Apple asset catalogs | impossible | macOS only |
| Windows tshark / objdump | not installed | machine-wide installers need admin; use `rea-wsl` instead |

---

## 4. Rebuild / upgrade notes

**binwalk 3.1.0** (no prebuilt binaries exist; REA rejects 2.x):

```sh
apt-get install -y build-essential pkg-config liblzma-dev libbz2-dev libfreetype-dev libfontconfig1-dev curl
curl -sSf https://sh.rustup.rs | sh -s -- -y --profile minimal --default-toolchain stable
git clone --depth 1 --branch v3.1.0 https://github.com/ReFirmLabs/binwalk /tmp/binwalk-src
cd /tmp/binwalk-src && cargo build --release --locked
cp target/release/binwalk /usr/local/bin/binwalk
rustup self uninstall -y && rm -rf /tmp/binwalk-src/target
```

Ubuntu's apt rustc 1.75 is too old (`font-kit` needs 1.77) — use rustup.

**apktool** (both platforms share one jar):

```sh
# WSL wrapper
#!/bin/sh
exec /usr/bin/java -jar "/mnt/c/Tools/apktool/apktool.jar" "$@"
```

**pip** — Ubuntu 24.04 marks the system Python as externally managed, so `/etc/pip.conf` contains:

```ini
[global]
break-system-packages = true
```

Delete that file to restore PEP 668 behaviour and use venvs instead.

**MCP env changes need a server restart.** Editing `opencode.json` does not respawn an already-running server;
toggle its `"enabled"` flag off and back on to force a fresh process.

---

## 5. Disk

| Item | Size |
|---|---|
| `/opt/rizin` (static build) | 768 MB |
| `/usr/local/lib/python3.12/dist-packages` (pwntools, unblob, …) | 276 MB |
| `/usr/local/lib/nodejs` (Node 22 + REA) | 437 MB |
| `/opt/kuna` | 47 MB |
| `C:\Tools\apktool` | 25 MB |
| `C:\Tools\rea-android` | ~15 MB |
