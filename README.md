# ExamProj

ASP.NET Core 8 MVC tətbiqi. Məktəb mühitində dərslər, şagirdlər və imtahanların idarə edilməsi üçün nəzərdə tutulmuşdur.

---

## Texnologiyalar

| Texnologiya | İstifadə məqsədi |
|---|---|
| ASP.NET Core 8 MVC | Web framework |
| Entity Framework Core 8 | ORM |
| SQL Server 2022 | Verilənlər bazası |
| FluentValidation | Server-side validasiya |
| Docker / Docker Compose | Konteynerləşdirmə |

---

## Layihə strukturu

```
ExamProj/
├── ExamProj.Domain/           # Entities (iş məntiqi modelləri)
│   └── Entities/
│       ├── Lesson.cs
│       ├── Student.cs
│       └── Exam.cs
│
├── ExamProj.Application/      # Servis interfeyslər, DTO-lar, validatorlar
│   ├── DTOs/
│   │   ├── LessonDto.cs
│   │   ├── StudentDto.cs
│   │   └── ExamDto.cs
│   ├── Services/
│   │   ├── ILessonService.cs / LessonService.cs
│   │   ├── IStudentService.cs / StudentService.cs
│   │   └── IExamService.cs / ExamService.cs
│   └── Validators/
│       ├── LessonValidator.cs
│       ├── StudentValidator.cs
│       └── ExamValidator.cs
│
├── ExamProj.Infrastructure/   # EF Core DbContext, Migrations
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   └── AppDbContextFactory.cs
│   └── Migrations/
│
└── ExamProj.Web/              # MVC Controllers, Views, Middleware
    ├── Controllers/
    │   ├── HomeController.cs
    │   ├── LessonController.cs
    │   ├── StudentController.cs
    │   └── ExamController.cs
    ├── Middleware/
    │   ├── ExceptionHandlingMiddleware.cs
    │   └── RateLimitingMiddleware.cs
    ├── Views/
    └── Program.cs
```

---

## Verilənlər bazası sxemi

### Lesson
| Sütun | Tip | Açıqlama |
|---|---|---|
| Id | int (PK, Identity) | Unikal identifikator |
| Code | nchar(3) | Unikal dərs kodu |
| Name | nvarchar | Dərsin adı |
| Grade | numeric(2,0) | Sinif (1–12) |
| TeacherName | nvarchar | Müəllimin adı |
| TeacherSurname | nvarchar | Müəllimin soyadı |
| IsActive | bit | Soft delete bayrağı (default: true) |

### Student
| Sütun | Tip | Açıqlama |
|---|---|---|
| Id | int (PK, Identity) | Unikal identifikator |
| Name | nvarchar | Ad |
| Surname | nvarchar | Soyad |
| Grade | numeric(2,0) | Sinif (1–12) |
| IsActive | bit | Soft delete bayrağı (default: true) |

### Exam
| Sütun | Tip | Açıqlama |
|---|---|---|
| Id | int (PK, Identity) | Unikal identifikator |
| ExamDate | datetime2 | İmtahan tarixi |
| Grade | numeric(1,0) | Qiymət (1–5) |
| LessonId | int (FK) | Lesson.Id → Restrict |
| StudentId | int (FK) | Student.Id → Restrict |

---

## Arxitektura qərarları

### Clean Architecture
Layihə 4 layərə bölünüb:
- **Domain** — heç bir xarici asılılıq yoxdur; yalnız entity-lər
- **Application** — iş məntiqi; Domain-ə bağlıdır, Infrastructure-dan xəbərsizdir
- **Infrastructure** — EF Core implementasiyası; Application interfeyslərini tətbiq edir
- **Web** — istifadəçi interfeysi; yalnız Application servisləri inject edir

Controller heç vaxt `DbContext`-ə birbaşa müraciət etmir — yalnız servis interfeysi inject olunur.

### Soft Delete
`Lesson` və `Student` entitylərindən silinmə fiziki deyil. `DeleteAsync` çağırıldıqda `IsActive = false` qoyulur. Bütün sorğular (`GetAll`, `GetById`, `Exists`) yalnız `IsActive == true` olan qeydləri qaytarır. `Exam` cədvəlində `IsActive` yoxdur — imtahanlar əlaqəli qeydlərə görə məhdudlaşır.

### Validasiya
FluentValidation ilə server-side validasiya həyata keçirilir. `AddFluentValidationAutoValidation()` sayəsində `ModelState` avtomatik doldurulur — controller-də əlavə kod lazım deyil.

---

## Middleware

### ExceptionHandlingMiddleware
`SqlException` və ümumi `Exception`-ları tutur, loglayır və istifadəçini `/Home/Error` səhifəsinə yönləndirir. Xəta mesajı query string vasitəsilə ötürülür.

```
İstifadəçi → RateLimitingMiddleware → ExceptionHandlingMiddleware → MVC Pipeline
```

### RateLimitingMiddleware
**Sliding window** alqoritmi ilə hər IP üçün 1 dəqiqə ərzində maksimum 60 sorğuya icazə verir.

| Parametr | Dəyər |
|---|---|
| Pəncərə | 60 saniyə |
| Limit | 60 sorğu |
| Blok cavabı | HTTP 429 + `Retry-After` header |

Fixed window-dan fərqi: pəncərə sərhədində burst mümkün deyil. Hər sorğunun timestamp-i `Queue`-da saxlanılır; hər yeni sorğuda köhnə timestamp-lər silinərək son 60 saniyənin sayı hesablanır.

---

## İşə salma (Docker)

**Tələblər:** Docker Desktop

```bash
docker compose up --build -d
```

Tətbiq `http://localhost:8080` ünvanında əlçatan olur.

`docker compose up` zamanı:
1. SQL Server 2022 (Express) konteyner sağlam vəziyyətə çatana qədər tətbiq gözləyir (`healthcheck`)
2. Tətbiq işə düşdükdə `db.Database.Migrate()` avtomatik olaraq bütün migration-ları tətbiq edir

### Mühit dəyişənləri (docker-compose.yml)

| Dəyişən | Dəyər |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | SQL Server bağlantı sətri |

---

## Lokal inkişaf (Docker olmadan)

```bash
# SQL Server connection string-i appsettings.Development.json-da konfiqurasiya et
# Migration-ları tətbiq et
dotnet ef database update --project ExamProj.Infrastructure --startup-project ExamProj.Web

# Tətbiqi işə sal
dotnet run --project ExamProj.Web
```

---

## Yeni migration əlavə etmə

```bash
dotnet ef migrations add <MigrationAdı> \
  --project ExamProj.Infrastructure \
  --startup-project ExamProj.Web
```

---

## Validasiya qaydaları

### Lesson
| Sahə | Qayda |
|---|---|
| Code | Tam 3 simvol, boş ola bilməz |
| Name | Boş ola bilməz, max 30 simvol |
| Grade | 1–12 arasında |
| TeacherName | Boş ola bilməz, max 20 simvol |
| TeacherSurname | Boş ola bilməz, max 20 simvol |

### Student
| Sahə | Qayda |
|---|---|
| Name | Boş ola bilməz, max 30 simvol |
| Surname | Boş ola bilməz, max 30 simvol |
| Grade | 1–12 arasında |

### Exam
| Sahə | Qayda |
|---|---|
| LessonId | 0-dan böyük olmalıdır |
| StudentId | 0-dan böyük olmalıdır |
| ExamDate | Boş ola bilməz, gələcək tarix ola bilməz |
| Grade | 1–5 arasında |
