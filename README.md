# PlatformService Microservice

Dự án này là một microservice mẫu (REST API) dùng để học kiến trúc microservices với .NET 8, Docker và Kubernetes. Service quản lý danh sách các Platform (công nghệ / nền tảng) với các thao tác CRUD cơ bản (hiện tại: tạo, đọc, cập nhật). Dữ liệu chạy mặc định trên InMemory Database và được seed sẵn khi khởi động.

## Kiến trúc & Công nghệ chính
- .NET 8 Minimal Hosting + Controllers (Attribute Routing)
- Entity Framework Core (InMemory provider – dễ chuyển sang SQL Server)
- Repository Pattern + Dependency Injection
- AutoMapper cho mapping giữa Model và DTOs
- Swagger / OpenAPI để khám phá API
- Docker multi-stage build
- Triển khai Kubernetes (Deployment + Service NodePort)

## Cấu trúc thư mục chính
```
PlatformService/
  Controllers/        // API Controllers
  Configurations/     // DbContext + Seed (PrepDb)
  Dtos/               // DTO classes
  Models/             // Entity models
  Profiles/           // AutoMapper profiles
  Repositories/       // Repository interface & implementation
  Dockerfile          // Build container image
K8S/
  platform-depl.yaml  // Deployment
  platform-svc.yaml   // Service (NodePort)
```

## API Endpoints
Base path: `/api/Platform/`

| Method | Endpoint | Mô tả |
|--------|----------|-------|
| GET    | api/Platform/GetPlatforms | Lấy tất cả platforms |
| GET    | api/Platform/GetPlatformById/{id} | Lấy platform theo Id |
| POST   | api/Platform/CreatePlatform | Tạo platform mới |
| PUT    | api/Platform/{id} | Cập nhật platform (đơn giản) |

Swagger UI (dev): `/swagger`

## Model & DTOs
Entity `Platform` gồm: `Id, Name, Publisher, Cost`.
DTOs:
- `PlatformCreateDto`: dùng khi tạo mới
- `PlatformReadDto`: phản hồi ra ngoài

AutoMapper profile: `PlatformProfile` thiết lập mapping hai chiều giữa các lớp.

## Chạy Local (không Docker)
Yêu cầu: .NET 8 SDK.

```powershell
cd PlatformService
# Restore & run (https)
dotnet restore
dotnet run
```
Ứng dụng mặc định bật HTTPS (xem `launchSettings.json`). Mở trình duyệt: https://localhost:<port>/swagger

## Build & Run với Docker
```powershell
# Tại root có Dockerfile trong PlatformService
cd PlatformService
# Build image (đổi tag theo ý muốn)
docker build -t platformservice:dev .
# Run container map port 8080 -> 8080 trong container (app lắng  trên 8080/8081 tuỳ ASPNET_URLS)
docker run -d -p 8080:8080 --name platformservice platformservice:dev
```
Mở: http://localhost:8080/swagger

Nếu cần bật HTTPS trong container, cấu hình chứng chỉ bổ sung hoặc tắt HTTPS redirection (chỉ cho mục đích học) trong `Program.cs`.

## Push image lên Docker Hub (ví dụ)
```powershell
# Đăng nhập trước: docker login
# Đổi tên image theo repo cá nhân
docker tag platformservice:dev <your-dockerhub-username>/platformservice:latest
docker push <your-dockerhub-username>/platformservice:latest
```

Hiện deployment YAML đang tham chiếu: `dungha2012/platformservice:latest`.

## Triển khai Kubernetes
Giả sử đã có cluster (Kind / Minikube / k3d / Docker Desktop).

```powershell
# Áp dụng manifest
kubectl apply -f K8S/platform-depl.yaml
kubectl apply -f K8S/platform-svc.yaml

# Kiểm tra
kubectl get pods
kubectl get svc
```
Service type: NodePort (mặc định NodePort ~30xxx). Xem port:
```powershell
kubectl get svc platformservice-nodeport
```
Truy cập: http://<NodeIP>:<NodePort>/swagger

Với Minikube có thể dùng:
```powershell
minikube service platformservice-nodeport --url
```

## Chuyển sang SQL Server (Tuỳ chọn)
1. Thêm connection string trong `appsettings.json`.
2. Thay `UseInMemoryDatabase("InMem")` bằng `UseSqlServer(Configuration.GetConnectionString("PlatformsConn"))` (sử dụng `builder.Configuration`).
3. Thêm migrations: `dotnet ef migrations add InitialCreate` và `dotnet ef database update`.
4. Bỏ hoặc điều chỉnh phần seed nếu muốn.

## Các Ý tưởng Mở Rộng Học Tập
- Thêm service khác (ví dụ CommandService) và giao tiếp qua gRPC / Async Messaging (RabbitMQ).
- Sử dụng API Gateway (YARP / Ocelot).
- Implement Circuit Breaker / Retry (Polly).
- Thêm Observability: OpenTelemetry + Prometheus + Grafana.
- Tách Database thực, sử dụng Docker Compose.

## Troubleshooting Nhanh
| Vấn đề | Nguyên nhân thường gặp | Cách xử lý |
|--------|------------------------|------------|
| 404 khi gọi API | Quên `app.MapControllers()` (đã có sẵn) | Đảm bảo không xoá trong `Program.cs` |
| Không seed data | DB không rỗng hoặc lỗi DI | Xoá pod / restart, kiểm tra logs | 
| Container thoát ngay | Build fail hoặc thiếu DLL | Xem `docker logs platformservice` |
| Không truy cập được NodePort | Cluster chưa expose, firewall | Kiểm tra `kubectl get svc` và port mapping |

## License
Dự án dùng cho mục đích học tập. Bạn có thể fork và chỉnh sửa tự do.

---
Happy coding & khám phá Microservices! 🎯
