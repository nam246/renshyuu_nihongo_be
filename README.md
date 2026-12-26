# Renshyuu Nihongo API

Backend ASP.NET Core cho hệ thống học tiếng Nhật và luyện thi JLPT.
Hệ thống cung cấp API để quản lý bài học, từ vựng, Kanji, ngữ pháp,
bài kiểm tra mô phỏng và nội dung người dùng đã đánh dấu để ôn tập.

Repository hiện chỉ chứa backend API; chưa có mã nguồn frontend trong
dự án này.

## Chức năng

- **Xác thực**
    - Đăng ký tài khoản.
    - Đăng nhập bằng JWT.
- **Người dùng**
    - Tạo và truy vấn thông tin người dùng.
- **Bài học**
    - Xem danh sách, xem chi tiết và tạo bài học.
- **Từ vựng**
    - Tạo, xem, cập nhật, xóa và phân trang từ vựng.
- **Kanji**
    - Xem danh sách Kanji.
- **Ngữ pháp**
    - Tạo, xem, cập nhật, xóa và phân trang ngữ pháp.
- **Bài kiểm tra JLPT**
    - Xem danh sách bài kiểm tra, câu hỏi, section và mondai.
- **Đánh dấu ôn tập**
    - Lưu và bỏ lưu từ vựng, Kanji hoặc ngữ pháp.
    - Truy vấn các mục đã được đánh dấu, yêu cầu JWT hợp lệ.

## Công nghệ

| Thành phần          | Công nghệ                                          |
|---------------------|----------------------------------------------------|
| Runtime             | .NET 10 / ASP.NET Core                             |
| Kiến trúc API       | ASP.NET Core Web API, controller-based             |
| Cơ sở dữ liệu       | PostgreSQL 16                                      |
| ORM                 | Entity Framework Core 10                           |
| Provider PostgreSQL | Npgsql Entity Framework Core Provider              |
| Xác thực            | JWT Bearer                                         |
| Mã hóa mật khẩu     | BCrypt.Net-Next                                    |
| API documentation   | OpenAPI + Scalar, chỉ bật ở môi trường Development |
| Container           | Docker + Docker Compose                            |

## Cấu trúc thư mục

```text
RenshyuuNihongo/
├── RenshyuuNihongoApi/
│   ├── Controllers/          # HTTP endpoints
│   ├── DTOs/                 # Request/response/query DTO theo từng module
│   ├── Data/
│   │   ├── Configurations/   # EF Core entity configurations
│   │   ├── Migrations/       # EF Core migrations
│   │   └── AppDbContext.cs
│   ├── Middlewares/          # Exception handling và cross-cutting concerns
│   ├── Models/               # Entity và enum
│   ├── Services/             # Business logic; mỗi module có interface + implementation
│   ├── Properties/
│   ├── appsettings.json
│   └── Program.cs            # DI, database, authentication, middleware, pipeline
├── Dockerfile
├── docker-compose.yaml
├── RenshyuuNihongo.sln
└── README.md
```

Luồng xử lý chuẩn:

```text
HTTP Request
  -> Controller
  -> Service interface
  -> Service implementation
  -> AppDbContext / Entity Framework Core
  -> PostgreSQL
```

## Chạy local

### Yêu cầu

- .NET SDK 10
- PostgreSQL 16 hoặc Docker Desktop

### Cách 1: Docker Compose

```powershell
docker compose up --build
```

Sau khi khởi động:

| Thành phần           | URL                             |
|----------------------|---------------------------------|
| API                  | http://localhost:5262           |
| Scalar API Reference | http://localhost:5262/scalar/v1 |
| pgAdmin              | http://localhost:5050           |

Thông tin PostgreSQL mặc định trong Compose:

- Host nội bộ: `postgres`
- Port bên ngoài: `5432`
- Database: `renshyuu_nihongo_net_db`
- Username: `postgres`
- Password: `postgres`

Thông tin pgAdmin mặc định:

- Email: `admin@admin.com`
- Password: `admin123`

Các giá trị mặc định này chỉ dùng cho development. Không sử dụng cho
production.

### Cách 2: Chạy bằng .NET CLI

```powershell
dotnet restore RenshyuuNihongo.sln
dotnet build RenshyuuNihongo.sln
dotnet run --project RenshyuuNihongoApi
```

Profile mặc định mở API tại `http://localhost:5228`. URL HTTPS là
`https://localhost:7001` khi chạy profile `https`.

Khi chạy ngoài Docker, PostgreSQL được cấu hình trong
`RenshyuuNihongoApi/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=renshyuu_nihongo_net_db;Username=postgres;Password=postgres"
  }
}
```

Không commit khóa JWT hoặc credential production. Có thể ghi đè cấu hình
bằng environment variable, ví dụ:

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=renshyuu_nihongo_net_db;Username=postgres;Password=postgres"
$env:Jwt__SigningKey = "khóa-bí-mật-dài-đủ-mạnh"
$env:Jwt__Issuer = "RenshyuuNihongoApi"
$env:Jwt__Audience = "RenshyuuNihongoClient"
dotnet run --project RenshyuuNihongoApi
```

## Entity Framework Core

Tạo migration sau khi thay đổi entity hoặc entity configuration:

```powershell
dotnet ef migrations add <TenMigration> --project RenshyuuNihongoApi --startup-project RenshyuuNihongoApi
```

Cập nhật database:

```powershell
dotnet ef database update --project RenshyuuNihongoApi --startup-project RenshyuuNihongoApi
```

Các migration hiện có nằm trong
`RenshyuuNihongoApi/Data/Migrations/`.

## API endpoints chính

Controller routes dùng convention `[controller]`, vì vậy tên controller
được giữ trong route.

| Nhóm       | Method            | Route                          |
|------------|-------------------|--------------------------------|
| Auth       | `POST`            | `/api/Auth/register`           |
| Auth       | `POST`            | `/api/Auth/login`              |
| User       | `POST`            | `/api/User`                    |
| User       | `GET`             | `/api/User/{id}`               |
| Lesson     | `GET`             | `/api/Lesson`                  |
| Lesson     | `GET`             | `/api/Lesson/{id}`             |
| Lesson     | `POST`            | `/api/Lesson`                  |
| Vocabulary | `GET`             | `/api/Vocabulary`              |
| Vocabulary | `GET`             | `/api/Vocabulary/{id}`         |
| Vocabulary | `POST`            | `/api/Vocabulary`              |
| Vocabulary | `PUT`             | `/api/Vocabulary/{id}`         |
| Vocabulary | `DELETE`          | `/api/Vocabulary/{id}`         |
| Grammar    | `GET`             | `/api/Grammar`                 |
| Grammar    | `GET`             | `/api/Grammar/{id}`            |
| Grammar    | `PUT`             | `/api/Grammar/{id}`            |
| Grammar    | `DELETE`          | `/api/Grammar/{id}`            |
| Kanji      | `GET`             | `/api/Kanji`                   |
| Mock test  | `GET`             | `/api/MockTest`                |
| Mock test  | `GET`             | `/api/MockTest/{id}`           |
| Mock test  | `GET`             | `/api/MockTest/questions`      |
| Mock test  | `GET`             | `/api/MockTest/questions/{id}` |
| Review     | `GET/POST/DELETE` | `/api/Review/...`              |

Các endpoint `/api/Review` yêu cầu header `Authorization: Bearer <token>`.
Danh sách chi tiết route có thể xem trong Swagger/OpenAPI hoặc Scalar khi
API chạy ở môi trường Development.

## Convention

### C# và kiến trúc

- Dùng PascalCase cho namespace, class, enum và public member.
- Dùng camelCase cho local variable, parameter và private field.
- Controller chỉ chịu trách nhiệm nhận request, gọi service và trả response.
- Service chứa business logic; đặt service theo module:
  `I<Module>Service` và `<Module>Service`.
- Method bất đồng bộ phải có hậu tố `Async`.
- Luôn truyền `CancellationToken` từ controller xuống service khi có thể.
- DTO thuộc thư mục `DTOs/<Module>/` và phân biệt Create, Update,
  QueryParams, Response.
- Entity kế thừa `BaseModel` khi cần `Id`, `CreatedAt` và `UpdatedAt`.
- EF Core entity configuration nằm trong `Data/Configurations/`.
- Đăng ký service mới bằng `AddScoped` trong `Program.cs`.
- Không truy cập `DbContext` trực tiếp trong Controller.
- Dùng global exception middleware cho lỗi không xử lý; Controller không
  nên trả chuỗi exception ra client.

### Đặt tên file

- Controller: `<Module>Controller.cs`
- Service interface: `I<Module>Service.cs`
- Service implementation: `<Module>Service.cs`
- DTO: `<Purpose><Module | Entity><Create|Update|QueryParams|Response>Dto.cs`
  hoặc tên mô tả tương ứng nếu nằm trong cùng module.
- Entity: `<Entity>.cs`
- Entity configuration: `<Entity>EntityConfiguration.cs`

### API và JSON

- Route REST dùng dạng `/api/<controller>/<resource>`.
- Response JSON serialize enum thành chuỗi.
- Mã hóa Guid dùng định dạng GUID chuẩn.
- Tham số phân trang và lọc được đóng gói trong lớp `QueryParams`.
- Trả HTTP status phù hợp: `200 OK`, `201 Created`, `204 No Content`,
  `404 Not Found`, `409 Conflict` hoặc `401/403` với endpoint bảo vệ.

### Git

- Commit chỉ giải quyết một thay đổi logic.
- Commit message ngắn gọn theo dạng:
  `feat: mô tả`, `fix: mô tả`, `refactor: mô tả`, `docs: mô tả`,
  `chore: mô tả`.
- Không commit thư mục `bin/`, `obj/`, `.idea/`, `.agents/` hoặc credential.
- Thay đổi entity đi kèm migration và không chỉnh sửa migration đã áp dụng
  nếu có thể tránh khỏi.

## Kiểm tra

Chạy build trước khi gửi thay đổi:

```powershell
dotnet build RenshyuuNihongo.sln
dotnet test RenshyuuNihongo.sln
```

Hiện repository chưa có project test `.NET`; lệnh test có thể không
thực hiện được cho đến khi thêm test project.
