# Kiểm thử trước khi phát hành (bản 2.4)

Làm trên máy Windows thật. Với mỗi mức DPI: Settings > System > Display > Scale, đăng xuất/đăng nhập lại rồi chạy app.
(Có thể giả lập nhanh bằng biến môi trường `HACHIHI_UI_SCALE=1.25` hoặc `1.5`, nhưng nên thử cả DPI thật.)

## A. Cửa sổ chính – DPI 100% / 125% / 150%
- [ ] Mở app: không chữ nào bị cắt, 3 khung bước 1-2-3 hiện đủ chữ (khung 2 và 3 có thể 3 dòng).
- [ ] Kéo giãn chiều ngang từ cỡ nhỏ nhất tới ~1400 px: 3 khung rộng đều nhau, nội dung dừng ở ~920 px và căn giữa.
- [ ] Kéo giãn chiều dọc, bấm phóng to: thẻ "Miễn phí" và dòng chân trang luôn bám đáy, không chồng lên ô cài đặt.
- [ ] Không thể kéo nhỏ hơn cỡ ban đầu (cửa sổ tự chặn).
- [ ] Rê chuột vào ô "Thư mục lưu": hiện đường dẫn đầy đủ. Rê vào "Chọn...", "Mở thư mục", PNG/JPG: có tooltip.
- [ ] Bấm "💬 Gửi phản hồi" (cả ở cửa sổ chính và cửa sổ hướng dẫn): trình duyệt mở Google Form.
- [ ] Cửa sổ "Phím tắt & hướng dẫn": kéo giãn thì chữ tự xuống dòng, nút ở đáy bám đáy; "www.hachihi.vn" bấm được.
- [ ] Kéo cửa sổ sang màn hình có DPI khác: bố cục tính lại, không bị lệch.

## B. Chụp – kéo giãn khung rồi vẽ tiếp (mỗi mức DPI)
- [ ] Chọn vùng, chọn Bút, vẽ 1 nét. Kéo 4 góc và 4 cạnh để phóng to / thu nhỏ khung: nét cũ còn nguyên, thanh công cụ hiện lại sau khi thả chuột.
- [ ] Sau khi kéo giãn: vẽ tiếp bằng Bút, Khung, Mũi tên, Tô sáng, Làm mờ, Đánh số, Chữ đều chạy; nét vẽ chỉ nằm trong khung mới.
- [ ] Kéo khung vượt qua cạnh đối diện (lật): không nhấp nháy, không co về 0.
- [ ] Đang gõ chữ dở rồi kéo khung: chữ được chốt, không mất.
- [ ] Ctrl+Z / Ctrl+Y sau khi kéo giãn: hoàn tác đúng nét vừa vẽ.
- [ ] Tay nắm ở góc/cạnh đủ to để bắt trúng ở 150%.

## C. Nhãn kích thước "W × H"
- [ ] Chữ Segoe UI, rõ nét ở 125% / 150%.
- [ ] Kéo vùng chọn sát mép PHẢI màn hình: nhãn bị kẹp, không tràn ra ngoài.
- [ ] Kéo vùng chọn sát mép TRÊN: nhãn chuyển vào trong vùng chọn.
- [ ] Di chuyển / kéo giãn nhanh: không để lại vệt nhãn cũ.
- [ ] Hai màn hình: nhãn kẹp theo màn hình đang chứa vùng chọn.

## D. Thông báo sau khi Sao chép / Lưu
- [ ] Cài đặt mới (chưa bật): ô "Hiện thông báo nhỏ..." KHÔNG check; Ctrl+C và Ctrl+S xong im lặng hoàn toàn.
- [ ] Check ô đó: Ctrl+C hiện thông báo nhỏ ở góc phải dưới sát màn hình ("Đã sao chép ảnh", "Ctrl+V để dán"), tự tắt.
- [ ] Ctrl+S: "Đã lưu ảnh" + tên file; bấm vào mở Explorer và chọn sẵn file.
- [ ] Bỏ check, mở lại app: trạng thái được nhớ.
- [ ] Chụp tiếp khi thông báo còn hiện: thông báo không lọt vào ảnh mới.
- [ ] Ở 125% / 150%: thông báo không bị cắt chữ, không tràn khỏi màn hình.

## E. Ngôn ngữ Việt / English
- [ ] Cài mới: giao diện là Tiếng Việt, nút VI đang sáng.
- [ ] Bấm EN: cửa sổ chính, chú giải (rê chuột), menu khay (chuột phải biểu tượng khay) đổi sang English ngay, không cần khởi động lại.
- [ ] Chụp màn hình khi đang ở English: dòng gợi ý trên cùng, tooltip thanh công cụ, nút Copy / Save, bảng cỡ nét (Thin / Medium...), menu chuột phải đều là English.
- [ ] Mở "Shortcuts & detailed guide": nội dung English, nút CLOSE / Send feedback.
- [ ] Thông báo sao chép / lưu (nếu bật) và các hộp thoại lỗi đúng ngôn ngữ.
- [ ] Thoát hẳn app, mở lại: vẫn giữ ngôn ngữ đã chọn.
- [ ] Ở 125% / 150% và khi cửa sổ ở cỡ nhỏ nhất: chữ English không bị cắt (đặc biệt tiêu đề phụ trên đầu trang và 3 khung bước).

## F. Tiêu đề không bị cắt + tuỳ chọn chụp cả ứng dụng
- [ ] Ở 100% / 125% / 150%: chữ "Cách dùng nhanh" và "Cài đặt" hiện đủ, không bị cắt dấu ở đáy (cả tiếng Việt lẫn English).
- [ ] Cài mới: ô "Chụp luôn cả cửa sổ của ứng dụng này" KHÔNG check. Bấm PrintScreen: cửa sổ HACHIHI tự ẩn, ảnh không có nó; chụp xong cửa sổ hiện lại.
- [ ] Check ô đó, mở cửa sổ chính rồi bấm PrintScreen: cửa sổ HACHIHI nằm trong ảnh chụp, không bị ẩn. Thông báo nhỏ (nếu đang hiện) cũng nằm trong ảnh.
- [ ] Thoát và mở lại app: trạng thái ô được nhớ.

## G. Nút Chia sẻ
- [ ] Thanh công cụ có nút **Chia sẻ** bên phải nút Lưu; chữ không bị cắt ở 100% / 125% / 150% (cả Việt và English).
- [ ] Bấm Chia sẻ: hiện danh sách (Zalo, Messenger, Telegram, WhatsApp, Email, Gmail, trình duyệt, ứng dụng khác, thư mục).
- [ ] Chọn **Zalo** (máy đã cài Zalo): Zalo mở lên, nhấn Ctrl+V trong khung chat ra đúng ảnh vừa chụp. Máy chưa cài Zalo: mở chat.zalo.me.
- [ ] Chọn Messenger / Telegram / WhatsApp / Gmail: mở đúng ứng dụng hoặc trang web; Ctrl+V dán được ảnh.
- [ ] **Mở trong trình duyệt**: mở ảnh bằng trình duyệt mặc định (thử Edge, Chrome, Firefox).
- [ ] **Chọn ứng dụng khác...**: hiện hộp thoại "Mở bằng" của Windows.
- [ ] Sau khi chọn: lớp phủ chụp đóng lại; thông báo nhắc dán ảnh hiện ở góc phải dưới (kể cả khi ô thông báo đang tắt).

## H. Gửi thẳng cho một người trong Zalo
- [ ] Chia sẻ > "Zalo – gửi cho người đã lưu" > "Thêm / sửa danh sách người nhận...": hộp thoại hiện trên lớp phủ chụp, thêm / xóa được; nhập số sai thì báo lỗi.
- [ ] Thêm số của chính bạn hoặc một người đã cho phép tìm bằng số điện thoại, rồi chọn tên đó ở menu Chia sẻ: Zalo mở đúng cuộc trò chuyện (thử cả khi Zalo đang tắt và đang mở sẵn).
- [ ] Nhấn Ctrl+V: ảnh vừa chụp hiện trong khung soạn tin, chưa tự gửi.
- [ ] Người nhận ẩn tìm kiếm bằng số điện thoại: ghi nhận Zalo hiển thị gì (để chỉnh lại hướng dẫn).
- [ ] Thêm link nhóm `https://zalo.me/g/...`: mở được nhóm (khi bạn là thành viên).
- [ ] Thoát và mở lại app: danh sách người nhận vẫn còn.

## I. Cập nhật tự động (GitHub Releases)
Chuẩn bị: một kho thử công khai, đổi `UpdateRepo` rồi build bản "2.4"; tạo Release thử `v2.5` đính kèm một `HachihiScreenshot.exe` build bản 2.5.
- [ ] Chưa đổi `UpdateRepo`: bấm nút hiện thông báo "Chưa cấu hình...".
- [ ] Kho chưa có Release / mất mạng: báo lỗi dễ hiểu, nút trở lại bình thường (không treo giao diện).
- [ ] Có v2.5: hộp thoại hiện ghi chú và hỏi Có / Không. Chọn Không: không tải gì.
- [ ] Chọn Có: thanh tiến độ chạy; bấm Hủy giữa chừng thì dừng, không để lại file dở.
- [ ] Hoàn tất: app tự thoát, mở lại, "Phiên bản" hiện 2.5; ngôn ngữ và cài đặt cũ vẫn giữ.
- [ ] Bản 2.5 bấm kiểm tra lại: báo "đang dùng bản mới nhất".
- [ ] App cài trong Program Files: hiện UAC; từ chối UAC thì báo rõ và không mất app.
- [ ] Thử Release có `.sha256` sai: app hủy với thông báo "không khớp mã kiểm tra", file cũ nguyên vẹn.
- [ ] Mở app đang chạy ngầm ở khay rồi bấm cập nhật từ cửa sổ chính: vẫn hoạt động.

## J. Màn hình thấp / DPI cao: phần thân cuộn được
- [ ] Máy 1366x768 (hoặc cửa sổ kéo thấp) ở 100%, 125%, 150%: cửa sổ mở ra không cao hơn màn hình, không có phần nào nằm ngoài tầm nhìn.
- [ ] Khi thiếu chỗ, bên phải phần thân có **thanh cuộn**; cuộn xuống thấy đủ: ô tự khởi động, ô thông báo, ô "Chụp luôn cả cửa sổ của ứng dụng này", dòng "Phiên bản" + nút **Kiểm tra cập nhật**, thẻ miễn phí, hai liên kết cuối trang.
- [ ] Lăn chuột cuộn được phần thân (kể cả khi chuột đang ở trên các khung xanh).
- [ ] Đầu trang (tên, VI/EN, Gửi phản hồi) luôn đứng yên ở trên.
- [ ] Kéo cửa sổ cao dần: thanh cuộn biến mất khi đủ chỗ, nội dung căn giữa như cũ.
- [ ] Kéo cửa sổ nhỏ nhất: rộng 620, cao tối thiểu 440 (logic).
