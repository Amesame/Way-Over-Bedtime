# Android Keystore helper

`KeystoreTokenStore.java` is compiled into `Assets/Plugins/Android/WayOverBedtimeKeystore.aar`.
The AAR is committed so Unity does not need a Java toolchain at build time.

Rebuild with the Unity Android OpenJDK and platform JAR:

```sh
JAVA="$HOME/Unity/Hub/Editor-Android/6000.3.8f1/Editor/Data/PlaybackEngines/AndroidPlayer/OpenJDK/bin"
ANDROID_JAR="$HOME/Unity/Hub/Editor-Android/6000.3.8f1/Editor/Data/PlaybackEngines/AndroidPlayer/SDK/platforms/android-34/android.jar"
mkdir -p /tmp/wob-keystore/classes /tmp/wob-keystore/aar
"$JAVA/javac" -source 8 -target 8 -bootclasspath "$ANDROID_JAR" \
  -d /tmp/wob-keystore/classes KeystoreTokenStore.java
"$JAVA/jar" cf /tmp/wob-keystore/aar/classes.jar -C /tmp/wob-keystore/classes .
cat > /tmp/wob-keystore/aar/AndroidManifest.xml <<'EOF'
<manifest xmlns:android="http://schemas.android.com/apk/res/android" package="com.smaicao.wayoverbedtime.keystore" />
EOF
(cd /tmp/wob-keystore/aar && zip -q -r WayOverBedtimeKeystore.aar classes.jar AndroidManifest.xml)
cp /tmp/wob-keystore/aar/WayOverBedtimeKeystore.aar ../../Assets/Plugins/Android/
```

The Java class uses an AES/GCM key in `AndroidKeyStore` with alias
`wayoverbedtime_guest_v1`. The C# `GuestSession` stores only the IV+ciphertext
in app-private preferences and falls back to the editor/desktop plain store when
the Keystore is unavailable.
