set -e
true
cd /proj/android && chmod +x gradlew
./gradlew --no-daemon -I /proj/init-repo.gradle assembleDebug -q 2>&1 | tail -30
ls -la app/build/outputs/apk/debug/
