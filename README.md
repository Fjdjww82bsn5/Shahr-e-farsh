# SHAHR-E FARSH — شهر فرش (بیلد خودکار APK)

این مخزن پروژهٔ Unity 6 اندروید **شهر فرش** را با بیلد خودکار روی GitHub Actions نگه می‌دارد. بعد از تنظیم یک‌بارهٔ زیر، هر بار که خودتان اجرا کنید، یک **APK آمادهٔ نصب** به‌عنوان Artifact ساخته می‌شود — بدون نیاز به نصب Unity روی سیستم شما.

## راه‌اندازی (فقط یک‌بار — حدود ۲ دقیقه)

۱. در همین صفحه: **Settings → Secrets and variables → Actions → New repository secret**
۲. دو Secret بسازید (مقادیر اکانت Unity شما؛ لایسنس Personal رایگان است):
   - نام: `UNITY_EMAIL` → مقدار: ایمیل اکانت Unity شما
   - نام: `UNITY_PASSWORD` → مقدار: رمز عبور اکانت Unity شما
۳. تب **Actions** → سمت چپ **Build Android APK** → دکمهٔ **Run workflow** → **Run workflow**
۴. صبر کنید (~۳۰ تا ۶۰ دقیقه). در پایان، در صفحهٔ همان اجرا، بخش **Summary**، فایل **SHAHR-E-FARSH-APK** را دانلود کنید؛ داخلش فایل APK است.

> اگر حساب Unity شما Professional/Plus است، به‌جای موارد بالا یک Secret به نام `UNITY_SERIAL` با شمارهٔ سریال بسازید.

## بیلد محلی (بدون CI)

روی ویندوز: دابل‌کلیک `BUILD-APK-WINDOWS.bat` (نیازمند نصب Unity 6000.0.32f1 با Android Build Support).
خروجی: `SHAHR-E-FARSH/Builds/SHAHR-E-FARSH.apk`

## نکته‌های فنی

- صحنه‌های بازی و فایل‌های بافت فرش‌ها به‌صورت خودکار هنگام بیلد ساخته/بازسازی می‌شوند (`BuildAndroid.cs` و `RestoreTextures.cs` در `Assets/Editor/`).
- تنظیمات بیلد خودکار: افقی، IL2CPP، ARMv7+ARM64، خروجی APK.
- پوشهٔ `Documentation/` و شیت‌های رفرنس کاراکترها در مخزن نیستند؛ برای بیلد لازم نیستند.
- فایل ورک‌فلو CI در `SETUP-WORKFLOW-FILE.md` توضیح داده شده است.
