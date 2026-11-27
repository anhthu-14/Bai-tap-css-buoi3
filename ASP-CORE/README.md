# BÀI TẬP CÁ NHÂN ASP.NET CORE MVC

## 1. Giới thiệu dự án

CINEMAX là website được xây dựng bằng ASP.NET Core MVC nhằm giới thiệu và quản lý thông tin phim. Website cho phép người dùng xem danh sách phim, tìm hiểu thông tin từng phim và lựa chọn các sản phẩm phù hợp. Bên cạnh đó, hệ thống còn hỗ trợ giỏ hàng và quy trình đặt hàng, giúp hoàn thiện các thao tác mua hàng trên website.

Trong quá trình thực hiện, dự án tập trung vận dụng kiến thức về lập trình web theo mô hình MVC, kết nối và quản lý cơ sở dữ liệu, xây dựng giao diện, xử lý hình ảnh, quản lý tài khoản và lưu trữ thông tin đơn hàng.

## 2. Công nghệ sử dụng

Các công nghệ và công cụ được sử dụng trong quá trình xây dựng website:

| Công nghệ / Công cụ | Mục đích sử dụng |
|---|---|
| C# | Ngôn ngữ lập trình chính của dự án. |
| ASP.NET Core MVC (.NET 10) | Xây dựng ứng dụng web theo mô hình Model - View - Controller. |
| Entity Framework Core | Hỗ trợ kết nối và thao tác với cơ sở dữ liệu. |
| SQL Server | Quản lý và lưu trữ dữ liệu của website. |
| ASP.NET Core Identity | Hỗ trợ đăng ký, đăng nhập và xác thực người dùng. |
| Razor | Kết hợp dữ liệu và xây dựng giao diện trong các tệp View. |
| HTML, CSS, JavaScript | Xây dựng cấu trúc, định dạng và bổ sung tương tác cho website. |
| Bootstrap | Hỗ trợ thiết kế giao diện và bố cục trang web. |
| Visual Studio Code | Môi trường phát triển và chỉnh sửa mã nguồn. |
| Git và GitHub | Quản lý phiên bản và lưu trữ mã nguồn dự án. |

## 3. Các chức năng chính

Website CINEMAX được xây dựng với những chức năng chính sau:

- **Quản lý phim:** Hiển thị danh sách phim, xem thông tin chi tiết, thêm mới, chỉnh sửa và xóa thông tin phim.
- **Quản lý thể loại:** Hiển thị và quản lý các thể loại phim, đồng thời liên kết phim với thể loại tương ứng.
- **Tải lên và hiển thị hình ảnh:** Cho phép tải hình ảnh phim lên hệ thống, lưu đường dẫn hình ảnh và hiển thị hình ảnh trên giao diện website.
- **Quản lý tài khoản:** Hỗ trợ đăng ký, đăng nhập và xác thực tài khoản thông qua ASP.NET Core Identity.
- **Giỏ hàng:** Cho phép thêm phim vào giỏ hàng, điều chỉnh số lượng, xóa phim và tính tổng tiền cần thanh toán.
- **Thanh toán và đặt hàng:** Tiếp nhận thông tin giao hàng, tạo hóa đơn và lưu thông tin chi tiết đơn hàng vào cơ sở dữ liệu.
- **Lưu trữ thông tin đơn hàng:** Ghi nhận thông tin hóa đơn, chi tiết hóa đơn và thông tin giao hàng sau khi khách hàng hoàn tất đặt hàng.

## 4. Cấu trúc thư mục dự án

Mã nguồn ASP.NET Core MVC được đặt trong thư mục `ASP-CORE/SourceCode/MvcMovie_Core/31241026521_NguyenDangAnhThu/`. Các thư mục được sắp xếp theo từng chức năng để thuận tiện cho việc quản lý và phát triển ứng dụng.

Cấu trúc chính của dự án:

```text
31241026521_NguyenDangAnhThu/
│
├── Areas/                  # Các khu vực chức năng của ứng dụng
├── Controllers/            # Tiếp nhận và xử lý yêu cầu từ người dùng
├── Data/                   # Cấu hình DbContext và truy cập dữ liệu
├── Extension/              # Các phương thức mở rộng
├── Migrations/             # Lưu các migration của cơ sở dữ liệu
├── Models/                 # Các lớp mô hình dữ liệu
├── Properties/             # Cấu hình khởi chạy ứng dụng
├── Validation/             # Các thành phần kiểm tra dữ liệu
├── Views/                  # Các giao diện hiển thị của website
├── wwwroot/                # Chứa CSS, JavaScript, hình ảnh và tài nguyên tĩnh
│
├── .gitignore              # Quy định các tệp không đưa lên Git
├── 31241026521_NguyenDangAnhThu.csproj
│                           # Tệp cấu hình dự án và các package
├── app.db                  # Tệp dữ liệu có trong thư mục dự án
├── appsettings.example.json
│                           # Tệp cấu hình mẫu
├── Program.cs              # Điểm khởi chạy và cấu hình ứng dụng
└── README.md               # Tài liệu hướng dẫn dự án
```

Ngoài thư mục mã nguồn, thư mục `ASP-CORE` còn chứa báo cáo và các hình ảnh minh chứng:

```text
ASP-CORE/
│
├── README.md
│
├── SourceCode/
│   └── MvcMovie_Core/
│       └── 31241026521_NguyenDangAnhThu/
│
└── Report/
    ├── BaiTap_CaNhan_ASP_CORE_LMS.docx
    └── images/
        └── Các hình ảnh minh chứng quá trình thực hiện
```

Trong đó, `SourceCode` chứa mã nguồn website, còn `Report` lưu báo cáo bài tập cá nhân và các hình ảnh minh chứng cho quá trình xây dựng ứng dụng.

## 5. Cấu hình cơ sở dữ liệu

Dự án sử dụng Entity Framework Core để kết nối và thao tác với cơ sở dữ liệu SQL Server. Thông tin kết nối được thiết lập trong tệp `appsettings.json` thông qua Connection String có tên `DefaultConnection`.

### 5.1. Chuẩn bị tệp cấu hình

Tệp `appsettings.json` có thể chứa thông tin kết nối cơ sở dữ liệu và các dữ liệu cấu hình riêng của người thực hiện. Vì vậy, tệp này được đưa vào `.gitignore` để tránh đưa thông tin nhạy cảm lên GitHub.

Sau khi tải mã nguồn về máy, thực hiện các bước sau:

1. Mở thư mục `31241026521_NguyenDangAnhThu`.
2. Sao chép tệp `appsettings.example.json`.
3. Đổi tên bản sao thành `appsettings.json`.
4. Mở tệp vừa tạo và cập nhật thông tin kết nối SQL Server theo môi trường đang sử dụng.

Ví dụ cấu trúc Connection String:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=YOUR_DATABASE;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
  }
}
```

Thay các giá trị mẫu bằng thông tin máy chủ, tên cơ sở dữ liệu, tài khoản và mật khẩu SQL Server tương ứng.

**Lưu ý:** Các giá trị trên chỉ mang tính minh họa, không thể sử dụng trực tiếp để kết nối. Cần bảo đảm thông tin trong `appsettings.json` phù hợp với cấu hình SQL Server thực tế.

### 5.2. Cập nhật cơ sở dữ liệu

Sau khi hoàn tất cấu hình kết nối, cần bảo đảm SQL Server đang hoạt động và cơ sở dữ liệu có thể được truy cập bằng Connection String đã thiết lập.

Mở Terminal tại thư mục chứa tệp `.csproj`, sau đó chạy lệnh:

```bash
dotnet ef database update
```

Lệnh này sử dụng các migration đã có trong thư mục `Migrations` để tạo mới hoặc cập nhật cấu trúc các bảng trong cơ sở dữ liệu.

Nếu máy tính chưa cài đặt công cụ Entity Framework Core CLI, có thể cài đặt bằng lệnh:

```bash
dotnet tool install --global dotnet-ef
```

Nếu công cụ đã được cài đặt trước đó thì không cần thực hiện lại bước này.

## 6. Hướng dẫn khôi phục package và chạy dự án

### 6.1. Yêu cầu môi trường

Để mở và chạy dự án, máy tính cần được cài đặt các công cụ sau:

- .NET 10 SDK.
- SQL Server.
- Visual Studio Code hoặc môi trường phát triển hỗ trợ .NET.
- Kết nối Internet để khôi phục các package NuGet khi cần thiết.

Có thể kiểm tra phiên bản .NET SDK đã cài đặt bằng lệnh:

```bash
dotnet --version
```

### 6.2. Mở thư mục dự án

Sau khi tải repository về máy, mở Terminal và di chuyển đến thư mục chứa tệp `.csproj`:

```bash
cd ASP-CORE/SourceCode/MvcMovie_Core/31241026521_NguyenDangAnhThu
```

Đây là thư mục làm việc chính để thực hiện các lệnh khôi phục package, cập nhật cơ sở dữ liệu và chạy ứng dụng.

### 6.3. Khôi phục các package NuGet

Trước khi chạy dự án, cần khôi phục các thư viện mà ứng dụng sử dụng. Thực hiện lệnh:

```bash
dotnet restore
```

Lệnh này đọc danh sách package được khai báo trong tệp `.csproj` và tải các thư viện cần thiết về máy tính.

Sau khi quá trình khôi phục hoàn tất, có thể kiểm tra và biên dịch dự án bằng lệnh:

```bash
dotnet build
```

Nếu quá trình biên dịch không có lỗi, có thể tiếp tục thực hiện các bước tiếp theo.

### 6.4. Cập nhật cơ sở dữ liệu

Sau khi đã cấu hình `appsettings.json` và bảo đảm SQL Server hoạt động, chạy lệnh:

```bash
dotnet ef database update
```

Lệnh này áp dụng các migration có sẵn để đồng bộ cấu trúc cơ sở dữ liệu với các Model được xây dựng trong dự án.

### 6.5. Khởi chạy ứng dụng

Để chạy website, sử dụng lệnh:

```bash
dotnet run
```

Sau khi ứng dụng khởi động thành công, Terminal sẽ hiển thị địa chỉ truy cập cục bộ. Sao chép địa chỉ HTTP hoặc HTTPS được hiển thị và mở bằng trình duyệt để truy cập website CINEMAX.

Nếu dự án đã cấu hình launch profile có tên `https`, có thể khởi chạy bằng lệnh:

```bash
dotnet run --launch-profile https
```

Khi muốn dừng ứng dụng, quay lại cửa sổ Terminal và nhấn `Ctrl + C`.

## 7. Một số lưu ý

- Cần tạo và cấu hình `appsettings.json` trước khi chạy ứng dụng trên máy tính mới.
- Không đưa mật khẩu, thông tin kết nối hoặc dữ liệu nhạy cảm lên GitHub.
- Tệp `appsettings.example.json` chỉ dùng để tham khảo cấu trúc cấu hình, cần cập nhật thông tin thực tế trước khi sử dụng.
- Khi triển khai website trên môi trường khác, cần bảo đảm các hình ảnh được sử dụng có mặt trong thư mục `wwwroot` tương ứng trên máy chủ.
- Khi thay đổi cấu trúc Model và cần cập nhật cơ sở dữ liệu, cần tạo migration mới rồi áp dụng migration đó để đồng bộ cấu trúc dữ liệu.

## 8. Thông tin dự án

- **Tên website:** CINEMAX
- **Loại ứng dụng:** Website ASP.NET Core MVC
- **Framework:** .NET 10
- **Ngôn ngữ lập trình:** C#
- **Hệ quản trị cơ sở dữ liệu:** SQL Server
- **Mã số sinh viên:** 31241026521
- **Người thực hiện:** Nguyễn Đặng Anh Thư

Dự án là kết quả vận dụng các kiến thức về ASP.NET Core MVC, lập trình C#, quản lý cơ sở dữ liệu và xây dựng các chức năng cơ bản của một website trong quá trình học tập.