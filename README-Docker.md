# Docker و Docker Swarm

این راهنما نحوه اجرای پروژه Reservatioan را با Docker Compose و Docker Swarm توضیح می‌دهد.

## ساختار اجرا

- `api`: برنامه ASP.NET Core Web API
- `database`: SQL Server 2022
- `ReservationDb`: دیتابیس مشترک ماژول‌ها
- Schemaهای دیتابیس:
  - `Appointment`
  - `Doctor`
  - `IdentityAccess`

در این پیاده‌سازی، ماژول‌ها در یک دیتابیس مشترک قرار دارند و هر Bounded Context از Schema جداگانه استفاده می‌کند.

## فایل‌های موردنیاز

فایل‌های زیر باید در ریشه Solution و کنار `Reservatioan.sln` باشند:

- `Dockerfile`
- `.dockerignore`
- `docker-compose.yml`
- `docker-stack.yml`
- `.env` (فقط روی سیستم اجراکننده؛ نباید در Git یا برای دیگران ارسال شود)

فایل `.env.example` صرفاً نمونه‌ای از متغیر موردنیاز است. برای اجرا، از روی آن یک فایل `.env` محلی بسازید و مقدار واقعی رمز را وارد کنید.

## پیش‌نیازها

- Docker Desktop
- Docker Engine فعال
- Docker Compose
- برای اجرای Swarm: فعال‌سازی Swarm با `docker swarm init`

## روش اول: اجرای پروژه با Docker Compose

از PowerShell، در ریشه Solution اجرا کنید:

```powershell
docker compose config
docker compose up -d --build
docker compose ps
```

پس از بالا آمدن سرویس‌ها:

- API: http://localhost:8080
- Swagger (در صورت فعال بودن محیط Development): http://localhost:8080/swagger
- Health check: http://localhost:8080/healthz
- SQL Server از سیستم میزبان: `localhost,14330`

توقف سرویس‌ها بدون حذف Volume دیتابیس:

```powershell
docker compose down
```

از اجرای `docker compose down -v` خودداری کنید؛ گزینه `-v` Volume دیتابیس را نیز حذف می‌کند.

## روش دوم: اجرای پروژه با Docker Swarm

### ۱. فعال‌سازی Swarm

این مرحله فقط یک بار روی هر Docker Engine لازم است:

```powershell
docker swarm init
```

اگر Swarm از قبل فعال باشد، نیازی به اجرای مجدد نیست.

### ۲. ساخت Image برنامه

در ریشه Solution اجرا کنید:

```powershell
docker build -t reservatioan-api:1.0 .
```

در این پیاده‌سازی Image به‌صورت محلی ساخته می‌شود. برای اجرا روی یک Node دیگر، Image باید در آن Node موجود باشد یا در یک Container Registry منتشر و از آن دریافت شود.

### ۳. بارگذاری متغیر محیطی

Docker Stack فایل `.env` را مانند Docker Compose به‌صورت خودکار بارگذاری نمی‌کند. بنابراین در PowerShell مقدار متغیر را از فایل `.env` به محیط فعلی وارد کنید:

```powershell
$env:MSSQL_SA_PASSWORD = (Get-Content .env | Where-Object { $_ -match '^MSSQL_SA_PASSWORD=' } | Select-Object -First 1) -replace '^MSSQL_SA_PASSWORD=', ''
```

این دستور را در همان پنجره PowerShell اجرا کنید که قرار است دستور Deploy را در آن اجرا کنید.

### ۴. بررسی و Deploy کردن Stack

```powershell
docker stack config -c docker-stack.yml
docker stack deploy -c docker-stack.yml reservatioan
```

### ۵. بررسی وضعیت سرویس‌ها

```powershell
docker stack services reservatioan
docker stack ps reservatioan
docker service logs reservatioan_api
docker service logs reservatioan_database
```

بررسی API:

```powershell
Invoke-WebRequest http://localhost:8080/healthz -UseBasicParsing
```

پاسخ مورد انتظار برای Health Check فعلی:

```text
StatusCode: 200
Content: Healthy
```

توجه: Health Check فعلی پروژه اتصال DoctorManagementDbContext را بررسی می‌کند؛ بنابراین به‌تنهایی سلامت هر سه DbContext را اثبات نمی‌کند.

### ۶. توقف Stack

```powershell
docker stack rm reservatioan
```

این دستور سرویس‌ها و شبکه Stack را حذف می‌کند، اما Volume خارجی دیتابیس با نام `reservatioan_reservation_sql_data` را حذف نمی‌کند. تا زمانی که این Volume حذف نشده باشد، داده‌های دیتابیس باقی می‌مانند.

برای مشاهده Volume:

```powershell
docker volume ls
```

**هشدار:** حذف دستی Volume باعث حذف دائمی داده‌های دیتابیس می‌شود. دستور زیر را اجرا نکنید مگر اینکه عمداً بخواهید داده‌ها را پاک کنید:

```powershell
docker volume rm reservatioan_reservation_sql_data
```

## پورت‌ها

| سرویس | پورت میزبان | پورت داخل شبکه Docker |
|---|---:|---:|
| ASP.NET Core API | 8080 | 8080 |
| SQL Server | 14330 | 1433 |

API برای اتصال به SQL Server داخل شبکه Docker از نام سرویس `database` و پورت داخلی `1433` استفاده می‌کند. پورت `14330` فقط برای اتصال از سیستم میزبان در نظر گرفته شده است.

## نکات امنیتی و محدودیت‌ها

- فایل `.env` شامل رمز دیتابیس است و نباید commit یا برای دیگران ارسال شود.
- در فایل `.gitignore` باید `.env` وجود داشته باشد.
- در این نسخه آموزشی، رمز SQL Server از طریق Environment Variable به سرویس داده می‌شود؛ این روش جایگزین مدیریت امن Secret در محیط Production نیست.
- رمز نمونه را برای محیط واقعی استفاده نکنید.
- Swarm فعلی روی یک Node به نام `docker-desktop` اجرا شده است. این کار اجرای Stack را نشان می‌دهد، اما هنوز استقرار چندگرهی و تحمل خرابی بین Nodeها پیاده‌سازی نشده است.
- اجرای موفق Health Check به معنی تست کامل تمام قابلیت‌های کسب‌وکار یا تمام ماژول‌ها نیست.

## اطلاعات پیاده‌سازی

- .NET 8
- SQL Server 2022
- Entity Framework Core 8
- Docker Compose
- Docker Swarm Stack
