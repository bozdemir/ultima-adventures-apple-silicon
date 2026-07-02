#!/bin/sh
# Ultima Adventures server — x86_64 Mono via Rosetta 2 on Apple Silicon
export PATH="/Library/Frameworks/Mono.framework/Versions/Current/Commands:$PATH"
cd "$(dirname "$0")" || exit 1
# UA_PRECOMPILED=1 -> load Scripts/Output/Scripts.CS.dll (precompiled), bypassing mono CodeDom (ARG_MAX) issue
exec env UA_PRECOMPILED=1 mono "Adventures Server.exe"
