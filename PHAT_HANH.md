# Phát hành bản cập nhật qua GitHub Releases (Windows)

Người dùng bấm **Kiểm tra cập nhật** trong cửa sổ chính. App hỏi GitHub bản mới nhất; nếu có bản mới hơn thì hiện ghi chú và hỏi **Có / Không**. Đồng ý thì app tải file về, kiểm tra, ghi đè lên file cũ rồi tự mở lại.

## 1. Thiết lập một lần
1. Tạo kho GitHub **công khai** (public) để đăng file. Kho riêng tư thì app không đọc được.
2. Mở `HachihiScreenshot.cs`, tìm `UpdateRepo` trong lớp `Branding` và đổi thành kho thật, ví dụ:
   `public const string UpdateRepo = "hachihi/screenshot";`
3. Chạy `build.bat` (đã thêm `System.Web.Extensions.dll` để đọc dữ liệu GitHub). Nếu build bằng Visual Studio thì thêm tham chiếu **System.Web.Extensions**.
4. Phát hành bản đầu tiên (xem mục 2) rồi gửi cho khách. **Chỉ những bản có sẵn nút cập nhật mới tự cập nhật được**, nên bản cũ hơn phải cài tay một lần.

## 2. Mỗi lần ra bản mới (ví dụ 2.5)
1. **Tăng số phiên bản ở mọi nơi** (quan trọng, nếu quên app sẽ báo "có bản mới" mãi):
   - `Branding.Version = "2.5"`
   - `[assembly: AssemblyVersion("2.5.0.0")]` và `[assembly: AssemblyFileVersion("2.5.0.0")]`
   - `app.manifest`: `version="2.5.0.0"`
   - `installer.iss`: `#define AppVersion "2.5"`
2. Chạy `build.bat`, ký số file `.exe` (nếu có chứng chỉ).
3. Tính mã SHA-256 (khuyến nghị) rồi lưu vào file `.sha256`. PowerShell:
   ```
   (Get-FileHash .\HachihiScreenshot.exe -Algorithm SHA256).Hash.ToLower() + "  HachihiScreenshot.exe" | Out-File -Encoding ascii HachihiScreenshot.exe.sha256
   ```
4. Trên GitHub: **Releases > Draft a new release**
   - **Tag**: `v2.5` (phải **lớn hơn** phiên bản trong app; có hoặc không có chữ `v` đều được).
   - **Ghi chú**: viết ngắn gọn những gì mới, app sẽ hiện cho người dùng đọc trước khi cập nhật.
   - **Đính kèm file**: `HachihiScreenshot.exe` (đúng tên này) và `HachihiScreenshot.exe.sha256`.
   - Bấm **Publish release** (không chọn "pre-release", vì app chỉ thấy bản chính thức).
5. Tự thử: mở một bản cũ, bấm Kiểm tra cập nhật, đi hết luồng cập nhật.

## 3. Cách app tự bảo vệ
- Chỉ tải từ `github.com` / `githubusercontent.com` qua HTTPS (kể cả sau khi chuyển hướng).
- Kiểm tra đủ dung lượng, đúng mã SHA-256 (từ file `.sha256` hoặc mã GitHub tự cung cấp), và đúng là file chạy `.exe`. Sai một điều là hủy, không ghi đè gì.
- Luôn **hỏi người dùng trước** khi tải; không tự cập nhật ngầm.
- App cài trong `Program Files` thì Windows hiện hộp xin quyền quản trị (UAC) để ghi đè.
- Lưu ý: ai kiểm soát được kho GitHub của bạn thì phát hành được file cho khách. Hãy bật xác thực 2 lớp cho tài khoản GitHub, và ký số file `.exe`.

## 4. Gặp lỗi
| Hiện tượng | Nguyên nhân thường gặp |
|---|---|
| "Chưa cấu hình nơi phát hành" | Chưa đổi `UpdateRepo` |
| "Không kiểm tra được bản mới" (404) | Kho chưa công khai, tên kho sai, hoặc chưa có Release nào |
| "chưa có file ứng dụng (.exe) đính kèm" | Quên đính kèm `HachihiScreenshot.exe` |
| Báo có bản mới mãi sau khi cập nhật | Quên tăng `Branding.Version` trước khi build |
| "không khớp mã kiểm tra" | File `.sha256` ghi sai, hoặc file tải bị hỏng (thử lại) |
| Windows máy cũ không kiểm tra được | Cần .NET Framework 4.5 trở lên (GitHub yêu cầu TLS 1.2) |
