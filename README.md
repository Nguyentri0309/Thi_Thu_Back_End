# GAM106 – Quản lý Giảng viên, Lớp học và Sinh viên

ASP.NET Core Web API **.NET 10** + Entity Framework Core **10** + Microsoft SQL Server + JWT HttpOnly Cookie + Swagger/OpenAPI.

## Công nghệ

- ASP.NET Core Web API `net10.0`
- C#
- Microsoft SQL Server
- EF Core 10.0.15
- JWT Bearer + Authorization
- `Microsoft.AspNetCore.Identity.PasswordHasher<T>` safe password hashing
- Swashbuckle Swagger/OpenAPI 10.3.1

## Chạy local

1. Cài .NET 10 SDK và SQL Server.
2. `dotnet tool restore`
3. `dotnet restore`
4. `dotnet build`

### Secret local (không commit)

```powershell
dotnet user-secrets init
dotnet user-secrets set Jwt:Key "<random-32-byte-secret>"
```

Không đưa JWT key vào `appsettings.json`, GitHub, log. Production dùng environment `Jwt__Key`. `Jwt:Key` UTF-8 phải >=32 byte.

### SQL Server

Connection string mặc định local không secret:

```text
Server=localhost;Database=GAM106;Trusted_Connection=true;TrustServerCertificate=true;
```

Có thể override không commit bằng `ConnectionStrings__DefaultConnection`. Nếu dùng SQL login, đặt secret ngoài repo. Không commit password database.

### Migration (không tự chạy)

Review migration trước. Chỉ áp dụng khi đã đồng ý thay đổi database:

```powershell
dotnet ef migrations add <TenMigration>
dotnet ef database update
```

### Dữ liệu mẫu

Sau khi database đã migration:

```powershell
dotnet run --launch-profile http -- --seed
```

Seed idempotent: 2 giảng viên, 3 lớp, 10 sinh viên. Mật khẩu mặc định `Abc@123`, hash trước khi lưu. Không trả `PasswordHash`.

### Chạy app + Swagger

```powershell
dotnet run --launch-profile https
```

- Swagger UI: `https://localhost:7198/swagger`
- OpenAPI: `https://localhost:7198/swagger/v1/swagger.json`
- Login: `POST /api/auth/login`

Login body:

```json
{
  "accountType": "Teacher",
  "username": "GV001",
  "password": "Abc@123"
}
```

`accountType` = `Teacher` hoặc `Student`; `username` = `MSGV` hoặc `MSSV`. JWT lưu `gam106_auth`, `HttpOnly`, `Secure`, `SameSite=Strict`; không trả token body. Logout `POST /api/auth/logout`. Chỉ login anonymous.

## GitHub Public Repository

Repo này không commit secret. `bin/`, `obj/`, local appsettings, User Secrets ignored. `.gitignore` sẵn. Secret local nằm `%APPDATA%\Microsoft\UserSecrets\...`, không trong repo. Public repo vẫn cần giữ migration, không commit database backup, không commit `Abc@123` production password; mật khẩu mẫu mặc định chỉ theo yêu cầu đề.
