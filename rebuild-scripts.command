#!/bin/sh
# Recompile all UA server scripts -> Scripts/Output/Scripts.CS.dll with mcs (handles the NUL-byte source files)
export PATH="/Library/Frameworks/Mono.framework/Versions/Current/Commands:$PATH"
cd "$(dirname "$0")" || exit 1
mkdir -p Scripts/Output
echo "Compiling scripts with mcs..."
mcs -target:library -out:Scripts/Output/Scripts.CS.dll -recurse:'Scripts/*.cs' \
  -unsafe -optimize -d:NEWTIMERS -d:ServUO -d:x64 \
  -nowarn:169,219,414,618,642,649,105,67,162,164,168 \
  -r:System.dll -r:System.Web.dll -r:System.Xml.dll -r:System.Data.dll \
  -r:System.Drawing.dll -r:System.Windows.Forms.dll -r:System.Core.dll \
  -r:System.Runtime.Remoting.dll \
  -r:OrbServerSDK.dll -r:UOArchitectInterface.dll \
  -r:'Adventures Server.exe'
echo "Done -> Scripts/Output/Scripts.CS.dll"
