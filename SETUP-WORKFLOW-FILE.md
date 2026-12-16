# گام آخر: ساخت فایل ورک‌فلو (۱ دقیقه، فقط با کپی‌پیست)

اتصال خودکار من به GitHub اجازهٔ نوشتن مستقیم در پوشهٔ `.github/workflows/` را ندارد، پس این **یک فایل** را باید خودتان با کپی‌پیست بسازید. بعد از این کار، همه چیز آماده است.

## مراحل (دقیقاً همین ترتیب)

۱. در همین صفحهٔ مخزن، روی دکمهٔ **Add file → Create new file** کلیک کنید.
۲. در کادر نام فایل، این مسیر را دقیقاً تایپ کنید (خودش پوشه‌ها را می‌سازد):

```
.github/workflows/build-android.yml
```

۳. کل متن کادر پایین را کپی کنید و در ادیتور پیست کنید.
۴. پایین صفحه، دکمهٔ سبز **Commit changes** را بزنید.

## متن فایل (این کادر را کامل کپی کنید)

```yaml
name: Build Android APK

on:
  workflow_dispatch:

jobs:
  activation:
    name: Activate Unity license (Personal)
    runs-on: ubuntu-latest
    steps:
      - name: Activate Unity
        uses: game-ci/unity-activate@v2
        env:
          UNITY_EMAIL: ${{ secrets.UNITY_EMAIL }}
          UNITY_PASSWORD: ${{ secrets.UNITY_PASSWORD }}
      - name: Upload activation artifact
        uses: actions/upload-artifact@v4
        with:
          name: Unity-License-File
          path: artifacts/

  buildAndroid:
    name: Build APK
    needs: activation
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4

      - name: Build Android APK
        uses: game-ci/unity-builder@v4
        env:
          UNITY_EMAIL: ${{ secrets.UNITY_EMAIL }}
          UNITY_PASSWORD: ${{ secrets.UNITY_PASSWORD }}
          UNITY_LICENSE: ${{ secrets.UNITY_LICENSE }}
        with:
          projectPath: SHAHR-E-FARSH
          unityVersion: auto
          targetPlatform: Android
          buildMethod: BuildAndroid.BuildAPKFromCLI

      - name: Upload APK artifact
        uses: actions/upload-artifact@v4
        with:
          name: SHAHR-E-FARSH-APK
          path: SHAHR-E-FARSH/Builds/*.apk
```

## بعد از Commit

۱. تب **Settings → Secrets and variables → Actions → New repository secret** — دو Secret بسازید:
   - `UNITY_EMAIL` = ایمیل اکانت Unity
   - `UNITY_PASSWORD` = رمز اکانت Unity
۲. تب **Actions → Build Android APK → Run workflow → Run**
۳. بعد از ~۳۰ تا ۶۰ دقیقه، از بخش **Summary** همان اجرا، فایل **SHAHR-E-FARSH-APK** را دانلود کنید؛ داخلش APK بازی است.
