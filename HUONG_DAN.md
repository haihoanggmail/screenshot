# HACHIHI Screenshot 2.4 – Miễn phí vĩnh viễn

## Tạo file chạy (.exe)
1. Đặt các file trong cùng một thư mục, chạy `build.bat` (dùng trình biên dịch có sẵn của Windows, không cần cài Visual Studio).
2. Ra file `HachihiScreenshot.exe`. Muốn có biểu tượng riêng thì đặt `app.ico` cạnh `build.bat` trước khi build.
3. (Tùy chọn) Làm bộ cài: cài Inno Setup, mở `installer.iss`, bấm Compile.

## Cách dùng
- Mở app lần đầu sẽ hiện cửa sổ chính với hướng dẫn 3 bước. Bấm X chỉ ẩn xuống khay hệ thống, app vẫn chạy ngầm.
- **PrintScreen** (hoặc Ctrl+Shift+S) → kéo chuột chọn vùng → dùng thanh công cụ chú thích → **Sao chép** (Ctrl+C) hoặc **Lưu** (Ctrl+S).
- Nhấp đúp khi chưa chọn vùng: chụp cả màn hình. Giữ Shift khi vẽ: đường thẳng / hình vuông. Lăn chuột: đổi cỡ nét.
- **Chọn vùng như Paint**: bấm biểu tượng khung nét đứt (chữ nhật) hoặc vòng khoanh (tự do) đầu thanh công cụ → chọn vùng trong ảnh → **kéo** để di chuyển sang chỗ khác, **Delete** để xóa (chỗ trống được tô màu nền xung quanh). Esc: bỏ chọn · Ctrl+Z: hoàn tác.
- **Kéo các điểm ở viền vùng chọn** để chỉnh lại kích thước rồi vẽ tiếp (khung không thể co nhỏ hơn 8 px).
- Thông báo nhỏ ở góc phải dưới sau khi **Sao chép** / **Lưu** (bấm vào thông báo Lưu để mở thư mục): **mặc định tắt**, bật bằng ô "Hiện thông báo nhỏ..." trong phần Cài đặt.
- Ctrl+Alt+S: lưu thành... · Ctrl+Z / Ctrl+Y: hoàn tác / làm lại · Esc: thoát.

## Nút Chia sẻ (cạnh Sao chép, Lưu)
Bấm **Chia sẻ** trên thanh công cụ khi chụp, chọn nơi gửi: **Zalo, Messenger, Telegram, WhatsApp, Email, Gmail**, mở trong **trình duyệt**, **chọn ứng dụng khác** (hộp thoại "Mở bằng" của Windows), hoặc hiện file trong thư mục để kéo thả.
- Ảnh được **chép sẵn vào Clipboard** và ứng dụng đích tự mở. Bạn chọn người nhận trong ứng dụng đó rồi nhấn **Ctrl+V** là gửi ảnh. (Zalo, Messenger... không cho ứng dụng bên ngoài chọn sẵn người nhận.)
- Một thông báo nhỏ hiện ở góc phải dưới để nhắc bước dán; thông báo này luôn hiện khi chia sẻ, kể cả khi bạn đã tắt thông báo sao chép/lưu.
- **Gửi thẳng cho một người trong Zalo:** vào **Chia sẻ > Zalo – gửi cho người đã lưu > Thêm / sửa danh sách người nhận...**, lưu tên + số điện thoại Zalo của người hay gửi (hoặc link nhóm dạng `https://zalo.me/g/...`). Từ lần sau chọn tên là Zalo mở đúng cuộc trò chuyện với người đó, ảnh đã chép sẵn: nhấn **Ctrl+V**, kiểm tra đúng người rồi **Enter**. App **không tự bấm gửi** để tránh gửi nhầm.
  - Cách này mở liên kết `https://zalo.me/<số điện thoại>` của Zalo, nên **người nhận phải cho phép tìm bằng số điện thoại** trong cài đặt quyền riêng tư Zalo; nếu không, Zalo chỉ hiện trang tìm kiếm.
  - Chọn "Zalo (mở ứng dụng, tự chọn người)" nếu muốn tự tìm người trong Zalo.
- Ảnh tạm nằm ở `%TEMP%\HachihiShare` và tự dọn sau 2 ngày.

## Cập nhật phiên bản
Trong cửa sổ chính bấm **Kiểm tra cập nhật**: app tìm bản mới trên GitHub, hiện ghi chú và hỏi bạn có muốn cập nhật không. Đồng ý thì app tự tải, thay file cũ rồi mở lại. Cách đăng bản mới lên GitHub: xem `PHAT_HANH.md`.

## Cửa sổ chính
- **Chụp cả ứng dụng này:** ô "Chụp luôn cả cửa sổ của ứng dụng này" trong Cài đặt. Mặc định tắt (cửa sổ HACHIHI tự ẩn khi chụp). Bật khi muốn chụp chính giao diện app, ví dụ làm tài liệu hướng dẫn.
- **Ngôn ngữ:** bấm nút **VI** / **EN** ở góc phải trên để đổi giữa Tiếng Việt (mặc định) và English. Giao diện, menu khay, thông báo đều đổi ngay, không cần khởi động lại; lựa chọn được nhớ cho lần mở sau (HKCU\Software\HachihiScreenshot\Language).
- Kéo giãn / phóng to được: 3 khung "Cách dùng nhanh" và các ô cài đặt tự co giãn, nội dung luôn căn giữa.
- Di chuột vào ô "Thư mục lưu" để xem đường dẫn đầy đủ.
- Nút **💬 Gửi phản hồi** (góc phải đầu trang và trong cửa sổ "Phím tắt & hướng dẫn") mở Google Form góp ý. Đường dẫn chỉnh ở `Branding.FeedbackUrl`.

## Ghi chú
- Cài đặt (thư mục lưu, PNG/JPG, màu, cỡ nét) được nhớ ở `HKCU\Software\HachihiScreenshot`.
- Thông tin liên hệ chỉnh ở class `Branding` đầu file `HachihiScreenshot.cs`.
- Nếu PrintScreen bị phần mềm khác chiếm, cửa sổ chính sẽ báo và bạn dùng Ctrl+Shift+S.
