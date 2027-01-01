using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Net;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Chụp màn hình by hachihi.vn")]
[assembly: AssemblyDescription("Ứng dụng chụp và chú thích màn hình")]
[assembly: AssemblyCompany("Công Ty TNHH Công Nghệ Hoàng Mai")]
[assembly: AssemblyProduct("HACHIHI Screenshot")]
[assembly: AssemblyCopyright("Copyright © 2026 phòng kỹ thuật hachihi.vn")]
[assembly: AssemblyTrademark("Support by Hải Hoàng: 09-1800-1944")]
[assembly: ComVisible(false)]
[assembly: AssemblyVersion("2.4.0.0")]
[assembly: AssemblyFileVersion("2.4.0.0")]

// Biên dịch (C# 5, .NET Framework 4.x):
// Dùng build.bat đi kèm (csc có sẵn trong Windows, không cần cài Visual Studio).

namespace HachihiScreenshot
{
    // ============================================================
    // Cài đặt người dùng (lưu ở HKCU\Software\HachihiScreenshot)
    // ============================================================
    // ============================================================
    // Đa ngôn ngữ: Tiếng Việt (mặc định) / English. Dùng Loc.T("khoá") ở mọi chỗ có chữ hiển thị.
    // Thêm / sửa chữ: chỉnh các dòng A("khoá", "Tiếng Việt", "English") bên dưới. Chữ có tham số dùng {0}, {1}.
    // ============================================================
    public static class Loc
    {
        private static readonly Dictionary<string, string[]> S = new Dictionary<string, string[]>();
        private static void A(string key, string vi, string en) { S[key] = new string[] { vi, en }; }
        public static bool IsEn { get { return AppSettings.Language == "en"; } }

        public static string T(string key, params object[] args)
        {
            string[] e;
            if (!S.TryGetValue(key, out e)) return key;
            string t = IsEn ? e[1] : e[0];
            return (args != null && args.Length > 0) ? string.Format(t, args) : t;
        }

        static Loc()
        {
            // ---- thanh công cụ khi chụp
            A("tool.selrect", "Chọn vùng chữ nhật  (kéo để chọn, kéo vùng chọn để di chuyển, Delete để xóa)", "Rectangle select  (drag to select, drag the selection to move it, Delete to erase)");
            A("tool.selfree", "Chọn vùng tự do  (khoanh quanh vật cần chọn, kéo để di chuyển, Delete để xóa)", "Free-form select  (draw around the object, drag to move it, Delete to erase)");
            A("tool.pen", "Bút vẽ tự do  (lăn chuột để đổi cỡ nét)", "Freehand pen  (scroll the mouse wheel to change size)");
            A("tool.rect", "Vẽ khung chữ nhật  (giữ Shift: hình vuông)", "Draw a rectangle  (hold Shift: square)");
            A("tool.line", "Vẽ đường thẳng  (giữ Shift: góc 45°)", "Draw a line  (hold Shift: 45° angle)");
            A("tool.arrow", "Vẽ mũi tên chỉ dẫn  (giữ Shift: góc 45°)", "Draw an arrow  (hold Shift: 45° angle)");
            A("tool.hl", "Tô sáng vùng quan trọng", "Highlight an important area");
            A("tool.blur", "Làm mờ thông tin nhạy cảm (mật khẩu, email, số điện thoại)", "Blur sensitive info (passwords, emails, phone numbers)");
            A("tool.step", "Đánh số bước 1, 2, 3...  (bấm vào ảnh)", "Number the steps 1, 2, 3...  (click on the image)");
            A("tool.text", "Chèn chữ  (bấm vào ảnh rồi gõ, Enter để xong)", "Add text  (click the image, type, press Enter)");
            A("tool.color", "Chọn màu và cỡ nét", "Color and stroke size");
            A("tool.undo", "Hoàn tác  (Ctrl+Z)", "Undo  (Ctrl+Z)");
            A("tool.redo", "Làm lại  (Ctrl+Y)", "Redo  (Ctrl+Y)");
            A("tool.copy", "Sao chép ảnh vào Clipboard  (Ctrl+C) - rồi dán vào Zalo, Email...", "Copy the image to the clipboard  (Ctrl+C) - then paste into chat, email...");
            A("tool.save", "Lưu nhanh vào thư mục mặc định  (Ctrl+S).  Chuột phải: Lưu thành...", "Quick-save to the default folder  (Ctrl+S).  Right-click: Save as...");
            A("tool.close", "Hủy, không chụp  (Esc)", "Cancel  (Esc)");
            A("tb.copy", "Sao chép", "Copy");
            A("tb.save", "Lưu", "Save");
            A("tb.share", "Chia sẻ", "Share");
            A("tool.share", "Chia sẻ nhanh qua Zalo, Messenger, Email, trình duyệt...  (ảnh được chép sẵn, chỉ cần chọn người nhận rồi dán)", "Quick share via Zalo, Messenger, email, browser...  (the image is copied for you, just pick a recipient and paste)");
            A("upd.version", "Phiên bản {0}", "Version {0}");
            A("upd.btn", "Kiểm tra cập nhật", "Check for updates");
            A("upd.btn.tip", "Tìm bản mới trên GitHub. Có bản mới thì hỏi bạn trước khi tải về và cập nhật.", "Look for a new version on GitHub. If one is found, you are asked before it is downloaded and installed.");
            A("upd.title", "Cập nhật", "Update");
            A("upd.checking", "Đang kiểm tra...", "Checking...");
            A("upd.nocfg", "Chưa cấu hình nơi phát hành bản cập nhật (Branding.UpdateRepo trong mã nguồn).", "The update source is not configured (Branding.UpdateRepo in the source code).");
            A("upd.latest", "Bạn đang dùng bản mới nhất ({0}).", "You are using the latest version ({0}).");
            A("upd.failcheck", "Không kiểm tra được bản mới: {0}\n\nHãy kiểm tra kết nối Internet rồi thử lại.", "Could not check for updates: {0}\n\nPlease check your Internet connection and try again.");
            A("upd.noasset", "Bản {0} chưa có file ứng dụng (.exe) đính kèm trong trang phát hành.", "Version {0} has no application file (.exe) attached to its release page.");
            A("upd.ask", "Có bản mới {0} (bạn đang dùng {1}).\n\n{2}\n\nTải về và cập nhật ngay? Ứng dụng sẽ tự khởi động lại.", "A new version {0} is available (you have {1}).\n\n{2}\n\nDownload and update now? The app will restart automatically.");
            A("upd.notes.none", "(Không có ghi chú)", "(No release notes)");
            A("upd.downloading", "Đang tải bản {0}...", "Downloading version {0}...");
            A("upd.cancel", "Hủy", "Cancel");
            A("upd.failed", "Cập nhật không thành công: {0}", "Update failed: {0}");
            A("upd.hash", "File tải về không khớp mã kiểm tra, đã hủy để đảm bảo an toàn.", "The downloaded file does not match its checksum; cancelled for safety.");
            A("upd.notexe", "File tải về không phải ứng dụng hợp lệ.", "The downloaded file is not a valid application.");
            A("upd.size", "File tải về bị thiếu dữ liệu (sai dung lượng).", "The downloaded file is incomplete (wrong size).");
            A("upd.badurl", "Địa chỉ tải về không đáng tin cậy.", "The download address is not trusted.");
            A("upd.uac", "Cần quyền quản trị để ghi đè lên thư mục cài đặt, nhưng bạn đã từ chối.", "Administrator permission is needed to replace the installed app, but you declined.");
            A("upd.apply.fail", "Không ghi đè được file ứng dụng (có thể đang bị khóa). Hãy đóng hẳn ứng dụng rồi thử cập nhật lại.", "Could not overwrite the application file (it may be locked). Close the app completely and try updating again.");
            A("share.head", "Chia sẻ ảnh qua:", "Share the image via:");
            A("share.email", "Email (ứng dụng mặc định)", "Email (default app)");
            A("share.browser", "Mở trong trình duyệt", "Open in browser");
            A("share.other", "Chọn ứng dụng khác...", "Choose another app...");
            A("share.folder", "Hiện file trong thư mục (để kéo thả)", "Show file in folder (to drag & drop)");
            A("share.zalo", "Zalo (mở ứng dụng, tự chọn người)", "Zalo (open the app, pick the person)");
            A("share.zalo.to", "Zalo – gửi cho người đã lưu", "Zalo – send to a saved recipient");
            A("share.zalo.manage", "Thêm / sửa danh sách người nhận...", "Add / edit recipients...");
            A("share.toast.d2", "Nhấn Ctrl+V trong khung chat, kiểm tra đúng người rồi nhấn Enter", "Press Ctrl+V in the chat box, check it is the right person, then press Enter");
            A("ct.title", "Người nhận Zalo", "Zalo recipients");
            A("ct.help", "Lưu những người hay gửi ảnh. Nhập số điện thoại Zalo của họ (hoặc link nhóm dạng https://zalo.me/g/...). Người nhận cần cho phép tìm bằng số điện thoại thì Zalo mới mở được cuộc trò chuyện.", "Save the people you often send images to. Enter their Zalo phone number (or a group link like https://zalo.me/g/...). The person must allow being found by phone number for Zalo to open the chat.");
            A("ct.name", "Tên gợi nhớ:", "Display name:");
            A("ct.value", "Số điện thoại Zalo hoặc link nhóm:", "Zalo phone number or group link:");
            A("ct.add", "Thêm", "Add");
            A("ct.del", "Xóa", "Delete");
            A("ct.bad", "Số điện thoại hoặc link không hợp lệ.", "Invalid phone number or link.");
            A("share.toast.t", "Ảnh đã sẵn sàng cho {0}", "Image ready for {0}");
            A("share.toast.d", "Chọn người nhận rồi nhấn Ctrl+V để dán ảnh", "Pick a recipient, then press Ctrl+V to paste");
            A("err.share", "Không mở được mục chia sẻ: {0}", "Could not open the share target: {0}");
            A("pal.more", "Khác...", "More...");
            A("pal.size", "Cỡ nét:", "Size:");
            A("pal.thin", "Mảnh", "Thin");
            A("pal.med", "Vừa", "Medium");
            A("pal.thick", "Dày", "Thick");
            A("pal.xthick", "Rất dày", "X-thick");
            // ---- dòng gợi ý trên đầu màn hình
            A("hint.none", "Kéo chuột để chọn vùng cần chụp   •   Nhấp đúp: chụp cả màn hình   •   Esc: thoát", "Drag to select an area   •   Double-click: whole screen   •   Esc: exit");
            A("hint.selrect", "Kéo chuột để chọn vùng chữ nhật   •   Kéo vùng đã chọn để di chuyển   •   Delete: xóa   •   Esc: bỏ chọn", "Drag to select a rectangle   •   Drag the selection to move it   •   Delete: erase   •   Esc: deselect");
            A("hint.selfree", "Khoanh tự do quanh vật cần chọn   •   Kéo vùng đã chọn để di chuyển   •   Delete: xóa   •   Esc: bỏ chọn", "Draw freely around the object   •   Drag the selection to move it   •   Delete: erase   •   Esc: deselect");
            A("hint.pen", "Kéo chuột để vẽ   •   Lăn chuột để đổi cỡ nét", "Drag to draw   •   Scroll to change size");
            A("hint.shape", "Kéo chuột để vẽ   •   Giữ Shift để thẳng / vuông", "Drag to draw   •   Hold Shift for straight / square");
            A("hint.hl", "Kéo chuột để tô sáng vùng quan trọng", "Drag to highlight an important area");
            A("hint.blur", "Kéo chuột để làm mờ thông tin nhạy cảm (mật khẩu, email, số điện thoại)", "Drag to blur sensitive info (passwords, emails, phone numbers)");
            A("hint.step", "Bấm vào ảnh để đặt số 1, 2, 3...   •   Lăn chuột để đổi cỡ", "Click the image to place 1, 2, 3...   •   Scroll to change size");
            A("hint.text", "Bấm vào ảnh để gõ chữ   •   Enter: xong   •   Kéo chữ để di chuyển", "Click the image to type   •   Enter: done   •   Drag text to move it");
            A("hint.default", "Chọn công cụ bên dưới để chú thích   •   Ctrl+C: sao chép   •   Ctrl+S: lưu   •   Kéo vùng chọn để di chuyển", "Pick a tool below to annotate   •   Ctrl+C: copy   •   Ctrl+S: save   •   Drag the selection to move it");
            // ---- menu chuột phải, lỗi, thông báo
            A("menu.print", "In (Ctrl+P)", "Print (Ctrl+P)");
            A("menu.copy", "Sao chép (Ctrl+C)", "Copy (Ctrl+C)");
            A("menu.quick", "Lưu nhanh (Ctrl+S)", "Quick save (Ctrl+S)");
            A("menu.saveas", "Lưu thành... (Ctrl+Alt+S)", "Save as... (Ctrl+Alt+S)");
            A("menu.cancel", "Hủy (Esc)", "Cancel (Esc)");
            A("err.title", "Lỗi", "Error");
            A("err.app", "Lỗi ứng dụng", "Application error");
            A("err.unexpected", "Đã xảy ra lỗi: {0}", "An error occurred: {0}");
            A("err.fatal", "Lỗi nghiêm trọng: {0}", "Fatal error: {0}");
            A("err.unknown", "Không xác định", "Unknown");
            A("err.folder", "Không mở được thư mục: {0}", "Could not open the folder: {0}");
            A("err.capture", "Không thể chụp màn hình: {0}", "Could not capture the screen: {0}");
            A("err.print", "Lỗi in: {0}", "Print error: {0}");
            A("err.copy", "Lỗi sao chép: {0}", "Copy error: {0}");
            A("err.save", "Lỗi lưu file: {0}", "Could not save the file: {0}");
            A("err.clip", "Clipboard đang bị ứng dụng khác sử dụng. Hãy thử lại sau giây lát.", "The clipboard is in use by another application. Please try again in a moment.");
            A("err.browser", "Không mở được trình duyệt. Đường dẫn đã được chép vào Clipboard, bạn hãy dán vào trình duyệt:\n\n{0}", "Could not open the browser. The link was copied to the clipboard, please paste it into your browser:\n\n{0}");
            A("err.startup", "Không thể thay đổi cài đặt khởi động cùng Windows (có thể bị phần mềm bảo mật chặn).", "Could not change the start-with-Windows setting (it may be blocked by security software).");
            A("toast.copied", "Đã sao chép ảnh", "Copied to clipboard");
            A("toast.copied.d", "Ctrl+V để dán", "Press Ctrl+V to paste");
            A("toast.saved", "Đã lưu ảnh", "Screenshot saved");
            // ---- khay hệ thống
            A("tray.capture", "📸 Chụp màn hình   (PrintScreen)", "📸 Take a screenshot   (PrintScreen)");
            A("tray.open", "🏠 Mở cửa sổ chính / Cài đặt", "🏠 Open main window / Settings");
            A("tray.folder", "📁 Mở thư mục ảnh đã lưu", "📁 Open saved screenshots folder");
            A("tray.exit", "❌ Thoát", "❌ Exit");
            A("tray.tip", "{0} - nhấn PrintScreen để chụp", "{0} - press PrintScreen to capture");
            A("tray.hint", "Ứng dụng vẫn chạy ngầm ở khay hệ thống. Nhấn PrintScreen để chụp, chuột phải vào biểu tượng để thoát.", "The app keeps running in the system tray. Press PrintScreen to capture, right-click the icon to exit.");
            A("warn.both", "Cả PrintScreen và Ctrl+Shift+S đều đang bị ứng dụng khác chiếm. Hãy bấm nút CHỤP ở trên hoặc biểu tượng ở khay hệ thống.", "Both PrintScreen and Ctrl+Shift+S are taken by another application. Use the capture button above or the tray icon.");
            A("warn.print", "Phím PrintScreen đang bị ứng dụng khác chiếm. Hãy dùng Ctrl + Shift + S.", "PrintScreen is taken by another application. Use Ctrl + Shift + S instead.");
            A("warn.fallback", "Ctrl + Shift + S đang bị ứng dụng khác chiếm. Bạn vẫn dùng được PrintScreen.", "Ctrl + Shift + S is taken by another application. You can still use PrintScreen.");
            // ---- cửa sổ chính
            A("hdr.sub", "Chụp, chú thích và chia sẻ ảnh màn hình chỉ trong vài giây", "Capture, annotate and share screenshots in seconds");
            A("hdr.feedback", "💬  Gửi phản hồi", "💬  Send feedback");
            A("hdr.feedback.tip", "Mở biểu mẫu góp ý / báo lỗi (Google Forms)", "Open the feedback / bug report form (Google Forms)");
            A("btn.capture", "📸  CHỤP MÀN HÌNH NGAY", "📸  TAKE A SCREENSHOT");
            A("btn.capture.tip", "Bắt đầu chụp (hoặc nhấn PrintScreen / Ctrl + Shift + S ở bất kỳ đâu)", "Start capturing (or press PrintScreen / Ctrl + Shift + S anywhere)");
            A("hint.after", "hoặc nhấn phím  PrintScreen  /  Ctrl + Shift + S  ở bất kỳ đâu", "or press  PrintScreen  /  Ctrl + Shift + S  anywhere");
            A("steps.title", "Cách dùng nhanh", "Quick start");
            A("step1.t", "Chọn vùng", "Select");
            A("step1.d", "Nhấn PrintScreen rồi kéo chuột quanh vùng cần chụp.", "Press PrintScreen, then drag around the area you want.");
            A("step2.t", "Chú thích", "Annotate");
            A("step2.d", "Dùng thanh công cụ: vẽ khung, mũi tên, làm mờ, đánh số, chèn chữ.", "Use the toolbar: rectangles, arrows, blur, step numbers, text.");
            A("step3.t", "Sao chép / Lưu", "Copy / Save");
            A("step3.d", "Bấm Sao chép (Ctrl+C) để dán vào Zalo, Email... hoặc Lưu (Ctrl+S).", "Click Copy (Ctrl+C) to paste into chat, email... or Save (Ctrl+S).");
            A("set.title", "Cài đặt", "Settings");
            A("lbl.folder", "Thư mục lưu:", "Save folder:");
            A("btn.choose", "Chọn...", "Browse...");
            A("btn.choose.tip", "Đổi thư mục lưu nhanh (dùng cho Ctrl+S)", "Change the quick-save folder (used by Ctrl+S)");
            A("btn.open", "Mở thư mục", "Open folder");
            A("btn.open.tip", "Mở thư mục ảnh đã lưu trong Explorer", "Open the saved screenshots folder in Explorer");
            A("lbl.format", "Định dạng:", "Format:");
            A("rb.png", "PNG – sắc nét (khuyên dùng)", "PNG – sharp (recommended)");
            A("rb.jpg", "JPG – dung lượng nhẹ", "JPG – smaller files");
            A("rb.png.tip", "PNG: giữ chữ và đường nét sắc nhất, hợp với ảnh chụp màn hình", "PNG: keeps text and lines sharpest, ideal for screenshots");
            A("rb.jpg.tip", "JPG: dung lượng nhỏ hơn, hợp để gửi qua mạng chậm", "JPG: smaller size, good for slow connections");
            A("chk.startup", "Tự khởi động cùng Windows (chạy ngầm ở khay hệ thống, luôn sẵn sàng bấm PrintScreen)", "Start with Windows (runs in the system tray, always ready for PrintScreen)");
            A("chk.toast", "Hiện thông báo nhỏ ở góc phải dưới sau khi sao chép / lưu ảnh", "Show a small notification at the bottom right after copying / saving");
            A("chk.self", "Chụp luôn cả cửa sổ của ứng dụng này (mặc định: tự ẩn khi chụp)", "Include this app's own window in screenshots (default: hidden while capturing)");
            A("chk.self.tip", "Tắt (mặc định): cửa sổ HACHIHI tự ẩn trước khi chụp để không lọt vào ảnh. Bật khi bạn muốn chụp chính giao diện của ứng dụng (ví dụ làm tài liệu hướng dẫn).", "Off (default): the HACHIHI window hides itself before capturing so it does not appear in the image. Turn on to capture the app's own interface (for example, to write documentation).");
            A("chk.toast.tip", "Tắt (mặc định): sao chép / lưu xong là im lặng, không có thông báo nào.", "Off (default): copying / saving is silent, no notification.");
            A("free.t", "💚  Miễn phí, dùng vĩnh viễn", "💚  Free, forever");
            A("free.d", "Đầy đủ tính năng, không quảng cáo, không giới hạn. Ảnh chỉ lưu trên máy của bạn.", "Full features, no ads, no limits. Your screenshots stay on your computer.");
            A("link.guide", "Phím tắt & hướng dẫn chi tiết", "Shortcuts & detailed guide");
            A("link.support", "Hỗ trợ: {0}  •  {1}", "Support: {0}  •  {1}");
            A("folder.tip", "Thư mục lưu nhanh (Ctrl+S):\n{0}\n\nBấm \"Chọn...\" để đổi.", "Quick-save folder (Ctrl+S):\n{0}\n\nClick \"Browse...\" to change.");
            A("dlg.folder", "Chọn thư mục lưu nhanh ảnh chụp (Ctrl+S)", "Choose the quick-save folder (Ctrl+S)");
            // ---- phím tắt & hướng dẫn
            A("about.title", "Phím tắt & hướng dẫn", "Shortcuts & guide");
            A("about.ver", "Phiên bản {0}   |   Miễn phí vĩnh viễn", "Version {0}   |   Free forever");
            A("about.close", "ĐÓNG", "CLOSE");
            A("about.keys", "PHÍM TẮT", "SHORTCUTS");
            A("about.tips", "MẸO SỬ DỤNG", "TIPS");
            A("about.contact", "LIÊN HỆ HỖ TRỢ", "SUPPORT");
            A("k.start.k", "PrintScreen hoặc Ctrl + Shift + S", "PrintScreen or Ctrl + Shift + S");
            A("k.start.d", " – bắt đầu chụp", " – start capturing");
            A("k.copy.k", "Ctrl + C hoặc Enter", "Ctrl + C or Enter");
            A("k.copy.d", " – sao chép ảnh", " – copy the image");
            A("k.save.d", " – lưu nhanh vào thư mục mặc định", " – quick-save to the default folder");
            A("k.saveas.d", " – lưu thành... (chọn nơi lưu)", " – save as... (choose where)");
            A("k.share.k", "Nút Chia sẻ", "Share button");
            A("k.share.d", " – gửi nhanh qua Zalo, Messenger, Email, trình duyệt...", " – send quickly via Zalo, Messenger, email, browser...");
            A("k.undo.k", "Ctrl + Z / Ctrl + Y", "Ctrl + Z / Ctrl + Y");
            A("k.undo.d", " – hoàn tác / làm lại", " – undo / redo");
            A("k.print.d", " – in ảnh", " – print");
            A("k.esc.d", " – thoát chế độ chụp", " – leave capture mode");
            A("t.wheel.k", "Lăn chuột", "Scroll wheel");
            A("t.wheel.d", " để đổi cỡ nét vẽ và cỡ chữ.", " to change stroke and text size.");
            A("t.shift.k", "Giữ Shift", "Hold Shift");
            A("t.shift.d", " khi vẽ để được đường thẳng, hình vuông.", " while drawing for straight lines and squares.");
            A("t.handles.k", "Kéo các điểm ở viền", "Drag the edge handles");
            A("t.handles.d", " vùng chọn để chỉnh lại kích thước, rồi vẽ tiếp.", " of the selection to resize it, then keep drawing.");
            A("t.dbl.k", "Nhấp đúp chuột", "Double-click");
            A("t.dbl.d", " (khi chưa chọn vùng) để chụp cả màn hình.", " (before selecting) to capture the whole screen.");
            A("t.blur.k", "Làm mờ", "Blur");
            A("t.blur.d", " để che mật khẩu, email, số điện thoại trước khi gửi ảnh.", " to hide passwords, emails, phone numbers before sharing.");
            A("t.step.k", "Đánh số bước", "Step numbers");
            A("t.step.d", " 1, 2, 3 để hướng dẫn khách làm theo.", " 1, 2, 3 to guide people through a process.");
            A("t.right.k", "Chuột phải", "Right-click");
            A("t.right.d", " vào vùng chọn để In, Sao chép, Lưu.", " the selection to Print, Copy or Save.");
            A("about.feedback", "Góp ý, báo lỗi: bấm nút \"Gửi phản hồi\" bên dưới.", "Feedback and bug reports: click \"Send feedback\" below.");
        }
    }

    public static class AppSettings
    {
        private const string KEY = @"Software\HachihiScreenshot";

        public static string SaveFolder;
        public static bool UseJpg = false;
        public static int JpgQuality = 90;
        public static int PenColorArgb = Color.Red.ToArgb();
        public static float PenWidth = 3f;
        public static bool FirstRunDone = false;
        public static bool TrayHintShown = false;
        public static bool ShowToast = false; // thông báo nhỏ sau khi sao chép/lưu: mặc định không hiện
        public static string Language = "vi"; // "vi" (mặc định) hoặc "en"
        public static List<string> ZaloContacts = new List<string>(); // mỗi phần tử: "tên|số điện thoại hoặc link nhóm"
        public static bool IncludeSelf = false; // true: ảnh chụp có cả cửa sổ của chính ứng dụng này (mặc định: ẩn đi)

        static AppSettings()
        {
            SaveFolder = DefaultFolder();
            Load();
        }

        public static string DefaultFolder()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "HachihiScreenshot");
        }

        public static void Load()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(KEY, false))
                {
                    if (k == null) return;
                    string folder = k.GetValue("SaveFolder") as string;
                    if (!string.IsNullOrEmpty(folder)) SaveFolder = folder;
                    object o = k.GetValue("JpgQuality");
                    if (o != null) JpgQuality = Math.Max(10, Math.Min(100, Convert.ToInt32(o)));
                    o = k.GetValue("PenColor");
                    if (o != null) PenColorArgb = Convert.ToInt32(o);
                    string w = k.GetValue("PenWidth") as string;
                    float pw;
                    if (w != null && float.TryParse(w, NumberStyles.Float, CultureInfo.InvariantCulture, out pw))
                        PenWidth = Math.Max(1f, Math.Min(35f, pw));
                    string fmt = k.GetValue("Format") as string;
                    if (fmt != null) UseJpg = (fmt == "jpg");
                    o = k.GetValue("FirstRunDone"); FirstRunDone = (o != null && Convert.ToInt32(o) == 1);
                    o = k.GetValue("TrayHintShown"); TrayHintShown = (o != null && Convert.ToInt32(o) == 1);
                    o = k.GetValue("ShowToast"); ShowToast = (o != null && Convert.ToInt32(o) == 1);
                    o = k.GetValue("IncludeSelf"); IncludeSelf = (o != null && Convert.ToInt32(o) == 1);
                    string zc = k.GetValue("ZaloContacts") as string;
                    ZaloContacts.Clear();
                    if (!string.IsNullOrEmpty(zc))
                        foreach (string line in zc.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries))
                            if (line.IndexOf('|') > 0) ZaloContacts.Add(line.Trim());
                    string lg = k.GetValue("Language") as string;
                    if (lg == "vi" || lg == "en") Language = lg;
                }
            }
            catch { }
        }

        public static void Save()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(KEY))
                {
                    if (k == null) return;
                    k.SetValue("SaveFolder", SaveFolder);
                    k.SetValue("JpgQuality", JpgQuality, RegistryValueKind.DWord);
                    k.SetValue("PenColor", PenColorArgb, RegistryValueKind.DWord);
                    k.SetValue("PenWidth", PenWidth.ToString(CultureInfo.InvariantCulture));
                    k.SetValue("Format", UseJpg ? "jpg" : "png");
                    k.SetValue("FirstRunDone", FirstRunDone ? 1 : 0, RegistryValueKind.DWord);
                    k.SetValue("TrayHintShown", TrayHintShown ? 1 : 0, RegistryValueKind.DWord);
                    k.SetValue("ShowToast", ShowToast ? 1 : 0, RegistryValueKind.DWord);
                    k.SetValue("IncludeSelf", IncludeSelf ? 1 : 0, RegistryValueKind.DWord);
                    k.SetValue("ZaloContacts", string.Join("\n", ZaloContacts.ToArray()), RegistryValueKind.String);
                    k.SetValue("Language", Language, RegistryValueKind.String);
                }
            }
            catch { }
        }
    }

    // ============================================================
    // Tiện ích ảnh: lưu file (có chất lượng JPG), clipboard có retry
    // ============================================================
    // ============================================================
    // Cập nhật tự động từ GitHub Releases: tìm bản mới, hỏi người dùng, tải về, kiểm tra, ghi đè và mở lại.
    // Cách phát hành: tạo Release trên GitHub (tag dạng v2.5), đính kèm file HachihiScreenshot.exe
    // (và tuỳ chọn HachihiScreenshot.exe.sha256 chứa mã SHA-256 để app kiểm tra file tải về).
    // ============================================================
    public static class Updater
    {
        public sealed class ReleaseInfo
        {
            public string Tag = "", Notes = "", PageUrl = "", AssetName = "", AssetUrl = "", Sha256 = "";
            public long Size;
        }

        public static bool IsConfigured
        {
            get { string r = Branding.UpdateRepo; return r.IndexOf('/') > 0 && !r.StartsWith("TEN_", StringComparison.OrdinalIgnoreCase); }
        }

        // Chỉ chấp nhận tải từ github.com / githubusercontent.com qua HTTPS
        private static bool Trusted(Uri u)
        {
            if (u == null || u.Scheme != Uri.UriSchemeHttps) return false;
            string h = u.Host.ToLowerInvariant();
            return h == "github.com" || h.EndsWith(".github.com") || h.EndsWith(".githubusercontent.com");
        }

        private static HttpWebRequest NewRequest(string url, string accept)
        {
            try { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | (SecurityProtocolType)768 | SecurityProtocolType.Tls; } catch { } // GitHub bắt buộc TLS 1.2
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.UserAgent = "HachihiScreenshot/" + Branding.Version;
            req.Accept = accept;
            req.Timeout = 20000;
            req.ReadWriteTimeout = 30000;
            return req;
        }

        private static string GetText(string url, string accept)
        {
            using (WebResponse resp = NewRequest(url, accept).GetResponse())
            using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                return sr.ReadToEnd();
        }

        private static string S(Dictionary<string, object> d, string key)
        {
            object v;
            return (d.TryGetValue(key, out v) && v != null) ? Convert.ToString(v) : "";
        }

        private static bool IsHex64(string t)
        {
            if (t == null || t.Length != 64) return false;
            foreach (char c in t) if (!Uri.IsHexDigit(c)) return false;
            return true;
        }

        // Hỏi GitHub bản phát hành mới nhất. Ném lỗi nếu không có mạng / dữ liệu sai.
        public static ReleaseInfo CheckLatest()
        {
            string json = GetText("https://api.github.com/repos/" + Branding.UpdateRepo + "/releases/latest", "application/vnd.github+json");
            JavaScriptSerializer js = new JavaScriptSerializer();
            js.MaxJsonLength = int.MaxValue;
            Dictionary<string, object> root = js.DeserializeObject(json) as Dictionary<string, object>;
            if (root == null) throw new InvalidDataException("Invalid response");

            ReleaseInfo r = new ReleaseInfo();
            r.Tag = S(root, "tag_name"); r.Notes = S(root, "body"); r.PageUrl = S(root, "html_url");

            object ao;
            System.Collections.IEnumerable assets = root.TryGetValue("assets", out ao) ? ao as System.Collections.IEnumerable : null;
            List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
            if (assets != null)
                foreach (object o in assets) { Dictionary<string, object> a = o as Dictionary<string, object>; if (a != null) list.Add(a); }

            Dictionary<string, object> pick = null;
            foreach (Dictionary<string, object> a in list)
                if (string.Equals(S(a, "name"), Branding.UpdateAssetName, StringComparison.OrdinalIgnoreCase)) { pick = a; break; }
            if (pick == null)   // không đúng tên: lấy file .exe đầu tiên (bỏ qua file cài đặt Setup)
                foreach (Dictionary<string, object> a in list)
                {
                    string n = S(a, "name").ToLowerInvariant();
                    if (n.EndsWith(".exe") && n.IndexOf("setup") < 0) { pick = a; break; }
                }
            if (pick == null) return r;   // AssetUrl rỗng: bản phát hành chưa đính kèm file

            r.AssetName = S(pick, "name"); r.AssetUrl = S(pick, "browser_download_url");
            long size; long.TryParse(S(pick, "size"), out size); r.Size = size;

            string digest = S(pick, "digest");   // GitHub: "sha256:<64 ký tự hex>"
            if (digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) && IsHex64(digest.Substring(7))) r.Sha256 = digest.Substring(7).ToLowerInvariant();
            if (r.Sha256.Length == 0)
                foreach (Dictionary<string, object> a in list)
                    if (string.Equals(S(a, "name"), r.AssetName + ".sha256", StringComparison.OrdinalIgnoreCase))
                    {
                        string url = S(a, "browser_download_url");
                        if (Trusted(new Uri(url)))
                        {
                            string txt = GetText(url, "*/*").Trim();
                            int sp = txt.IndexOfAny(new char[] { ' ', '\t', '\r', '\n', '*' });
                            string h = (sp > 0 ? txt.Substring(0, sp) : txt).ToLowerInvariant();
                            if (IsHex64(h)) r.Sha256 = h;
                        }
                        break;
                    }
            return r;
        }

        private static Version ParseVer(string s)
        {
            if (string.IsNullOrEmpty(s)) return null;
            s = s.Trim().TrimStart('v', 'V');
            int i = 0;
            while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.')) i++;
            s = s.Substring(0, i).Trim('.');
            if (s.Length == 0) return null;
            if (s.IndexOf('.') < 0) s += ".0";
            Version v;
            return Version.TryParse(s, out v) ? v : null;
        }

        public static bool IsNewer(string tag, string current)
        {
            Version a = ParseVer(tag), b = ParseVer(current);
            return a != null && b != null && a > b;
        }

        // Tải file về (có tiến độ, hủy được) và kiểm tra: địa chỉ tin cậy, đủ dung lượng, mã SHA-256 (nếu có), đúng là file .exe
        public static void Download(ReleaseInfo r, string dest, Action<long, long> progress, Func<bool> cancelled)
        {
            if (!Trusted(new Uri(r.AssetUrl))) throw new InvalidOperationException(Loc.T("upd.badurl"));
            string part = dest + ".part";
            string got = "";
            HttpWebRequest req = NewRequest(r.AssetUrl, "application/octet-stream");
            req.Timeout = 30000;
            try
            {
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    if (!Trusted(resp.ResponseUri)) throw new InvalidOperationException(Loc.T("upd.badurl"));   // địa chỉ sau chuyển hướng cũng phải tin cậy
                    long total = resp.ContentLength > 0 ? resp.ContentLength : r.Size;
                    using (Stream src = resp.GetResponseStream())
                    using (FileStream dst = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None))
                    using (SHA256 sha = SHA256.Create())
                    {
                        byte[] buf = new byte[81920];
                        long done = 0;
                        int n;
                        while ((n = src.Read(buf, 0, buf.Length)) > 0)
                        {
                            if (cancelled()) throw new OperationCanceledException();
                            dst.Write(buf, 0, n);
                            sha.TransformBlock(buf, 0, n, null, 0);
                            done += n;
                            progress(done, total);
                        }
                        sha.TransformFinalBlock(new byte[0], 0, 0);
                        got = BitConverter.ToString(sha.Hash).Replace("-", "").ToLowerInvariant();
                    }
                }

                FileInfo fi = new FileInfo(part);
                if (r.Size > 0 && fi.Length != r.Size) throw new InvalidDataException(Loc.T("upd.size"));
                if (r.Sha256.Length > 0 && got != r.Sha256) throw new InvalidDataException(Loc.T("upd.hash"));
                byte[] head = new byte[2];
                using (FileStream f = File.OpenRead(part)) { if (f.Read(head, 0, 2) != 2 || head[0] != (byte)'M' || head[1] != (byte)'Z') throw new InvalidDataException(Loc.T("upd.notexe")); }

                if (File.Exists(dest)) File.Delete(dest);
                File.Move(part, dest);
            }
            catch
            {
                try { if (File.Exists(part)) File.Delete(part); } catch { }
                throw;
            }
        }

        private static bool CanWriteTo(string dir)
        {
            try
            {
                string f = Path.Combine(dir, ".hachihi_w_" + Guid.NewGuid().ToString("N"));
                File.WriteAllText(f, "x"); File.Delete(f);
                return true;
            }
            catch { return false; }
        }

        // Chạy file mới ở chế độ áp dụng cập nhật. Cài trong Program Files thì xin quyền quản trị (UAC).
        // Trả về false nếu người dùng từ chối UAC; sau khi trả về true, bản đang chạy phải thoát ngay.
        public static bool LaunchApply(string newExe)
        {
            string target = Application.ExecutablePath;
            ProcessStartInfo psi = new ProcessStartInfo(newExe, "--apply-update \"" + target + "\" " + Process.GetCurrentProcess().Id);
            psi.UseShellExecute = true;
            if (!CanWriteTo(Path.GetDirectoryName(target))) psi.Verb = "runas";
            try { Process.Start(psi); return true; }
            catch (System.ComponentModel.Win32Exception) { return false; }
        }

        // Chạy trong FILE MỚI: đợi bản cũ thoát, ghi đè lên file cũ, rồi mở lại (qua explorer để không chạy với quyền quản trị)
        public static void ApplyAndRelaunch(string target, string pidText)
        {
            int pid;
            if (int.TryParse(pidText, out pid))
            {
                try { using (Process p = Process.GetProcessById(pid)) p.WaitForExit(30000); } catch { }
            }
            string self = Application.ExecutablePath;
            bool ok = string.Equals(Path.GetFullPath(self), Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase);
            for (int i = 0; i < 40 && !ok; i++)
            {
                try { File.Copy(self, target, true); ok = true; }
                catch { System.Threading.Thread.Sleep(500); }   // file cũ có thể còn bị khoá vài giây (diệt virus quét...)
            }
            if (!ok) MessageBox.Show(Loc.T("upd.apply.fail"), Loc.T("upd.title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            try { Process.Start("explorer.exe", "\"" + target + "\""); } catch { }
        }

        public static void CleanTemp()
        {
            try
            {
                string dir = Path.Combine(Path.GetTempPath(), "HachihiUpdate");
                if (!Directory.Exists(dir)) return;
                foreach (string f in Directory.GetFiles(dir))
                    if ((DateTime.Now - File.GetCreationTime(f)).TotalHours > 6) { try { File.Delete(f); } catch { } }
            }
            catch { }
        }
    }

    public class UpdateProgressForm : Form
    {
        private readonly Updater.ReleaseInfo info;
        private readonly float sc;
        private Label lbl;
        private ProgressBar bar;
        private Button btnCancel;
        private volatile bool cancel = false;
        private bool ok = false, wasCancelled = false, finished = false;
        private System.Threading.Thread worker;
        public string NewExePath = "", ErrorText = "";
        private int U(double v) { return (int)Math.Round(v * sc); }

        public UpdateProgressForm(Updater.ReleaseInfo info)
        {
            this.info = info;
            AutoScaleMode = AutoScaleMode.None;
            sc = UiHelper.FormScale(this);
            Text = Loc.T("upd.title");
            if (TrayApplicationContext.AppIcon != null) Icon = TrayApplicationContext.AppIcon;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5F);
            ClientSize = new Size(U(420), U(132));
            lbl = new Label { Text = Loc.T("upd.downloading", info.Tag), AutoSize = false, Location = new Point(U(20), U(16)), Size = new Size(U(380), U(24)) };
            bar = new ProgressBar { Minimum = 0, Maximum = 1000, Location = new Point(U(20), U(48)), Size = new Size(U(380), U(22)) };
            btnCancel = new RoundButton { Text = Loc.T("upd.cancel"), ForeColor = Color.FromArgb(40, 50, 60), Font = new Font("Segoe UI", 9.5F), Location = new Point(U(300), U(86)), Size = new Size(U(100), U(34)) };
            btnCancel.Click += delegate { cancel = true; btnCancel.Enabled = false; };
            CancelButton = btnCancel;
            Controls.AddRange(new Control[] { lbl, bar, btnCancel });
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            string dir = Path.Combine(Path.GetTempPath(), "HachihiUpdate");
            Directory.CreateDirectory(dir);
            StringBuilder safe = new StringBuilder();
            foreach (char c in info.Tag) if (char.IsLetterOrDigit(c) || c == '.') safe.Append(c);
            string dest = Path.Combine(dir, "HachihiScreenshot_" + safe + ".exe");
            worker = new System.Threading.Thread(delegate()
            {
                try
                {
                    Updater.Download(info, dest,
                        delegate(long done, long total) { try { BeginInvoke(new MethodInvoker(delegate { SetProgress(done, total); })); } catch { } },
                        delegate { return cancel; });
                    NewExePath = dest; ok = true;
                }
                catch (OperationCanceledException) { wasCancelled = true; }
                catch (Exception ex) { ErrorText = ex.Message; }
                try { BeginInvoke(new MethodInvoker(Finish)); } catch { }
            });
            worker.IsBackground = true;
            worker.Start();
        }

        private void SetProgress(long done, long total)
        {
            if (total > 0) bar.Value = (int)Math.Min(1000L, done * 1000L / total);
            lbl.Text = Loc.T("upd.downloading", info.Tag) + (total > 0 ? "  " + (done * 100L / total) + "%" : "");
        }

        private void Finish()
        {
            finished = true;
            DialogResult = ok ? DialogResult.OK : (wasCancelled ? DialogResult.Cancel : DialogResult.Abort);
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!finished && worker != null && worker.IsAlive) { cancel = true; e.Cancel = true; return; }   // bấm X khi đang tải: hủy tải rồi mới đóng
            base.OnFormClosing(e);
        }
    }

    // ============================================================
    // Chia sẻ nhanh: chép ảnh vào Clipboard rồi mở ứng dụng / trang web đích. Người dùng chọn người nhận
    // ngay trong ứng dụng đó rồi nhấn Ctrl+V (không ứng dụng nhắn tin nào cho phép chọn sẵn người nhận từ bên ngoài).
    // ============================================================
    public static class ShareHelper
    {
        public static bool TryStart(string fileOrUrl, string args)
        {
            try
            {
                if (args == null) Process.Start(fileOrUrl); else Process.Start(fileOrUrl, args);
                return true;
            }
            catch { return false; }   // giao thức chưa đăng ký / không mở được
        }

        public static bool OpenZalo()
        {
            string[] exes = {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\Zalo\Zalo.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Zalo\Zalo.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Zalo\Zalo.exe")
            };
            foreach (string exe in exes) if (File.Exists(exe) && TryStart(exe, null)) return true;
            return TryStart("zalo://", null) || TryStart("https://chat.zalo.me/", null);
        }

        // Số điện thoại (0912..., +84912...) -> https://zalo.me/84912...; nếu người dùng nhập link (nhóm) thì dùng nguyên link
        public static string ZaloUrl(string value)
        {
            value = (value ?? "").Trim();
            if (value.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || value.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return value.IndexOf("zalo.me", StringComparison.OrdinalIgnoreCase) >= 0 ? value : null;
            StringBuilder sb = new StringBuilder();
            foreach (char c in value) if (c >= '0' && c <= '9') sb.Append(c);
            string d = sb.ToString();
            if (d.Length < 8) return null;
            if (d.StartsWith("0")) d = "84" + d.Substring(1);
            else if (!d.StartsWith("84")) d = "84" + d;
            return "https://zalo.me/" + d;
        }

        public static bool OpenZaloChat(string value)
        {
            string url = ZaloUrl(value);
            return url != null && TryStart(url, null);
        }

        public static void SplitContact(string entry, out string name, out string value)
        {
            int i = entry.IndexOf('|');
            name = i > 0 ? entry.Substring(0, i) : entry;
            value = i > 0 ? entry.Substring(i + 1) : entry;
        }

        public static bool OpenMessenger() { return TryStart("https://www.messenger.com/", null); }
        public static bool OpenTelegram() { return TryStart("tg://", null) || TryStart("https://web.telegram.org/", null); }
        public static bool OpenWhatsApp() { return TryStart("whatsapp://", null) || TryStart("https://web.whatsapp.com/", null); }
        public static bool OpenEmail() { return TryStart("mailto:?subject=" + Uri.EscapeDataString("Screenshot"), null) || OpenGmail(); }
        public static bool OpenGmail() { return TryStart("https://mail.google.com/mail/?view=cm&fs=1&su=Screenshot", null); }

        // Hộp thoại "Mở bằng..." của Windows: chọn bất kỳ ứng dụng nào (trình duyệt, Paint, ...)
        public static bool OpenWithDialog(string path)
        {
            return TryStart("rundll32.exe", "shell32.dll,OpenAs_RunDLL \"" + path + "\"");
        }

        public static bool ShowInFolder(string path)
        {
            return TryStart("explorer.exe", "/select,\"" + path + "\"");
        }

        // Đường dẫn trình duyệt mặc định (Edge, Chrome, Firefox...); null nếu không tìm được
        public static string DefaultBrowserExe()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\Shell\Associations\UrlAssociations\https\UserChoice"))
                {
                    string prog = (k == null) ? null : k.GetValue("ProgId") as string;
                    if (prog == null) return null;
                    using (RegistryKey c = Registry.ClassesRoot.OpenSubKey(prog + @"\shell\open\command"))
                    {
                        string cmd = (c == null) ? null : c.GetValue("") as string;
                        if (string.IsNullOrEmpty(cmd)) return null;
                        cmd = cmd.Trim();
                        if (cmd.StartsWith("\""))
                        {
                            int q = cmd.IndexOf('"', 1);
                            if (q > 1) return cmd.Substring(1, q - 1);
                            return null;
                        }
                        int sp = cmd.IndexOf(' ');
                        return sp > 0 ? cmd.Substring(0, sp) : cmd;
                    }
                }
            }
            catch { return null; }
        }

        public static bool OpenInBrowser(string path)
        {
            string exe = DefaultBrowserExe();
            if (exe != null && File.Exists(exe) && TryStart(exe, "\"" + new Uri(path).AbsoluteUri + "\"")) return true;
            return OpenWithDialog(path);   // không tìm được trình duyệt mặc định: cho người dùng tự chọn
        }

        // Dọn các ảnh chia sẻ tạm cũ hơn 2 ngày
        public static void CleanOld(string dir)
        {
            try
            {
                foreach (string f in Directory.GetFiles(dir))
                    if ((DateTime.Now - File.GetCreationTime(f)).TotalDays > 2) { try { File.Delete(f); } catch { } }
            }
            catch { }
        }
    }

    public static class ImageUtil
    {
        public static void SaveBitmapToFile(Bitmap bmp, string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext == ".jpg" || ext == ".jpeg")
            {
                ImageCodecInfo codec = null;
                foreach (ImageCodecInfo c in ImageCodecInfo.GetImageEncoders())
                    if (c.MimeType == "image/jpeg") { codec = c; break; }
                if (codec != null)
                {
                    using (EncoderParameters ep = new EncoderParameters(1))
                    {
                        ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, (long)AppSettings.JpgQuality);
                        bmp.Save(path, codec, ep);
                        return;
                    }
                }
                bmp.Save(path, ImageFormat.Jpeg);
            }
            else bmp.Save(path, ImageFormat.Png);
        }

        // Clipboard hay bị ứng dụng khác khóa tạm thời -> thử lại vài lần
        public static bool TrySetClipboardImage(Bitmap bmp)
        {
            for (int i = 0; i < 6; i++)
            {
                try { Clipboard.SetImage(bmp); return true; }
                catch (ExternalException) { System.Threading.Thread.Sleep(120); }
            }
            return false;
        }

        public static Color IdealTextColor(Color bg)
        {
            double lum = 0.299 * bg.R + 0.587 * bg.G + 0.114 * bg.B;
            return lum > 150 ? Color.Black : Color.White;
        }
    }

    // ============================================================
    // Thông tin thương hiệu - sửa tại đây để đổi tên/liên hệ (white-label)
    // ============================================================
    public static class Branding
    {
        public const string ProductName = "HACHIHI Screenshot";
        public const string Version = "2.4";
        public const string Company = "Công Ty TNHH Công Nghệ Hoàng Mai";
        public const string Website = "hachihi.vn";
        public const string Phone = "09-1800-1944";
        public const string SupportLine = "Support by Hải Hoàng: 09-1800-1944";
        public const string FeedbackUrl = "https://forms.gle/bmgVbDDJubbDvtBJ7"; // Google Form nhận phản hồi
        // Cập nhật tự động từ GitHub Releases: ĐỔI "TEN_GITHUB/TEN_REPO" thành kho thật của bạn (vd "hachihi/screenshot").
        public const string UpdateRepo = "TEN_GITHUB/TEN_REPO";
        public const string UpdateAssetName = "HachihiScreenshot.exe"; // tên file .exe đính kèm trong mỗi bản phát hành
    }

    // ============================================================
    // Class quản lý việc chạy ngầm dưới System Tray và bắt phím Hotkey
    // ============================================================
    public class TrayApplicationContext : ApplicationContext
    {
        private NotifyIcon trayIcon;
        private ContextMenu trayMenu;
        private MenuItem miCapture, miOpen, miFolder, miExit;
        private MainForm activeCaptureForm;
        private SettingsForm settingsForm;
        private bool settingsWasVisible = false, capturePending = false;
        private static TrayApplicationContext instance;
        private static bool startHidden = false;

        public static Icon AppIcon;
        public static string HotkeyWarningKey = null; // khoá dịch của cảnh báo (để đổi ngôn ngữ vẫn đúng)
        public static string HotkeyWarning { get { return HotkeyWarningKey == null ? null : Loc.T(HotkeyWarningKey); } }

        private const string RUN_KEY_PATH = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RUN_VALUE_NAME = "HachihiScreenshot";
        private const string SHOW_EVENT_NAME = @"Local\HACHIHI_Screenshot_Show";

        [DllImport("user32.dll")] private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")] private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("user32.dll")] private static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] private static extern bool SetProcessDpiAwarenessContext(IntPtr value);
        [DllImport("user32.dll")] private static extern bool DestroyIcon(IntPtr handle);

        private IntPtr customIconHandle = IntPtr.Zero;
        private Form dummyForm;
        private HotkeyFilter hotkeyFilter;

        private const int HOTKEY_PRINTSCREEN = 9000;
        private const int HOTKEY_FALLBACK = 9001;
        private const uint VK_PRINTSCREEN = 0x2C;
        private const uint VK_S = 0x53;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint MOD_NOREPEAT = 0x4000;

        // Thông báo bong bóng từ bất kỳ đâu trong ứng dụng
        // Đổi ngôn ngữ: cập nhật chữ trên menu khay
        public static void ExitApplication() { if (instance != null) instance.OnExit(null, EventArgs.Empty); else Application.Exit(); }
        public static void ApplyLanguage() { if (instance != null) instance.ApplyLanguageInternal(); }
        private void ApplyLanguageInternal()
        {
            miCapture.Text = Loc.T("tray.capture");
            miOpen.Text = Loc.T("tray.open");
            miFolder.Text = Loc.T("tray.folder");
            miExit.Text = Loc.T("tray.exit");
            trayIcon.Text = Loc.T("tray.tip", Branding.ProductName);
        }

        public static void Notify(string text)
        {
            try
            {
                if (instance != null && instance.trayIcon != null)
                    instance.trayIcon.ShowBalloonTip(3500, Branding.ProductName, text, ToolTipIcon.Info);
            }
            catch { }
        }

        // Thông báo ngay trong ứng dụng (hiện giữa dưới màn hình, tự tắt); lỗi thì lùi về bong bóng khay
        public static void Toast(string title, string detail, string filePath)
        {
            if (!AppSettings.ShowToast) return; // người dùng không bật thông báo
            ToastAlways(title, detail, filePath);
        }

        // Luôn hiện, không phụ thuộc cài đặt: dùng cho hướng dẫn cần thiết (vd: chia sẻ xong phải bấm Ctrl+V để dán)
        public static void ToastAlways(string title, string detail, string filePath)
        {
            try { ToastForm.ShowToast(title, detail, filePath); }
            catch { Notify(string.IsNullOrEmpty(detail) ? title : title + ": " + detail); }
        }

        private Icon CreateTrayIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);
                    using (Brush bg = new SolidBrush(Color.FromArgb(255, 35, 35, 35))) g.FillEllipse(bg, 0, 0, 32, 32);
                    using (Pen p = new Pen(Color.FromArgb(0, 200, 255), 3.2f))
                    {
                        p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                        const int m = 8; const int len = 7;
                        g.DrawLine(p, m, m, m + len, m); g.DrawLine(p, m, m, m, m + len);
                        g.DrawLine(p, 32 - m, m, 32 - m - len, m); g.DrawLine(p, 32 - m, m, 32 - m, m + len);
                        g.DrawLine(p, m, 32 - m, m + len, 32 - m); g.DrawLine(p, m, 32 - m, m, 32 - m - len);
                        g.DrawLine(p, 32 - m, 32 - m, 32 - m - len, 32 - m); g.DrawLine(p, 32 - m, 32 - m, 32 - m, 32 - m - len);
                    }
                }
                customIconHandle = bmp.GetHicon(); return Icon.FromHandle(customIconHandle);
            }
        }

        private static System.Threading.Mutex appMutex;
        private static System.Threading.EventWaitHandle showEvent;

        // Per-Monitor DPI v2 (Win10 1703+), lùi về System DPI nếu hệ điều hành cũ.
        // (app.manifest đã khai báo sẵn; đây là lớp dự phòng khi build không có manifest)
        private static void EnableDpiAwareness()
        {
            try { if (SetProcessDpiAwarenessContext(new IntPtr(-4))) return; } catch { }
            try { SetProcessDPIAware(); } catch { }
        }

        [STAThread]
        public static void Main(string[] args)
        {
            // Chế độ "áp dụng cập nhật": file mới tải về tự ghi đè file cũ rồi mở lại ứng dụng (xem Updater.ApplyAndRelaunch)
            if (args.Length >= 3 && string.Equals(args[0], "--apply-update", StringComparison.OrdinalIgnoreCase))
            {
                Updater.ApplyAndRelaunch(args[1], args[2]);
                return;
            }
            EnableDpiAwareness();
            foreach (string a in args)
                if (string.Equals(a, "--tray", StringComparison.OrdinalIgnoreCase)) startHidden = true;

            bool createdNew;
            showEvent = new System.Threading.EventWaitHandle(false, System.Threading.EventResetMode.AutoReset, SHOW_EVENT_NAME);
            appMutex = new System.Threading.Mutex(true, @"Local\HACHIHI_Screenshot_SingleInstance", out createdNew);

            if (!createdNew)
            {
                // Đã có bản đang chạy ngầm: bảo nó mở cửa sổ chính rồi thoát (không hiện hộp thoại gây khó hiểu)
                if (!startHidden) { try { showEvent.Set(); } catch { } }
                return;
            }

            Updater.CleanTemp();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += delegate(object s, System.Threading.ThreadExceptionEventArgs e)
            {
                MessageBox.Show(Loc.T("err.unexpected", e.Exception.Message), Loc.T("err.app"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs e)
            {
                Exception ex = e.ExceptionObject as Exception;
                MessageBox.Show(Loc.T("err.fatal", ex != null ? ex.Message : Loc.T("err.unknown")), Loc.T("err.app"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            Application.Run(new TrayApplicationContext());

            GC.KeepAlive(appMutex);
            GC.KeepAlive(showEvent);
        }

        public TrayApplicationContext()
        {
            instance = this;
            AppIcon = CreateTrayIcon();

            trayMenu = new ContextMenu();
            miCapture = new MenuItem("", new EventHandler(OnCaptureRequest));
            miCapture.DefaultItem = true;
            trayMenu.MenuItems.Add(miCapture);
            miOpen = new MenuItem("", new EventHandler(OnOpenSettings));
            trayMenu.MenuItems.Add(miOpen);
            miFolder = new MenuItem("", new EventHandler(OnOpenFolder));
            trayMenu.MenuItems.Add(miFolder);
            trayMenu.MenuItems.Add("-");
            miExit = new MenuItem("", new EventHandler(OnExit));
            trayMenu.MenuItems.Add(miExit);

            trayIcon = new NotifyIcon { Text = "", Icon = AppIcon, ContextMenu = trayMenu, Visible = true };
            ApplyLanguageInternal();
            trayIcon.MouseClick += new MouseEventHandler(TrayIcon_MouseClick);

            dummyForm = new Form { Width = 0, Height = 0, Visible = false, ShowInTaskbar = false };
            IntPtr forceHandle = dummyForm.Handle;

            hotkeyFilter = new HotkeyFilter();
            hotkeyFilter.Register(HOTKEY_PRINTSCREEN, new EventHandler(OnCaptureRequest));
            hotkeyFilter.Register(HOTKEY_FALLBACK, new EventHandler(OnCaptureRequest));
            Application.AddMessageFilter(hotkeyFilter);

            // Kiểm tra kết quả đăng ký phím tắt và báo cho người dùng nếu bị xung đột
            bool okPrint = TryRegisterHotKey(HOTKEY_PRINTSCREEN, MOD_NOREPEAT, VK_PRINTSCREEN);
            bool okFallback = TryRegisterHotKey(HOTKEY_FALLBACK, MOD_CONTROL | MOD_SHIFT | MOD_NOREPEAT, VK_S);
            if (!okPrint && !okFallback)
                HotkeyWarningKey = "warn.both";
            else if (!okPrint)
                HotkeyWarningKey = "warn.print";
            else if (!okFallback)
                HotkeyWarningKey = "warn.fallback";
            if (HotkeyWarning != null) Notify(HotkeyWarning);

            // Khi bấm mở lại ứng dụng lần nữa: hiện cửa sổ chính của bản đang chạy
            if (showEvent != null)
                System.Threading.ThreadPool.RegisterWaitForSingleObject(showEvent,
                    new System.Threading.WaitOrTimerCallback(OnShowSignal), null, -1, false);

            // Lần chạy đầu tiên hoặc mở bằng tay: hiện cửa sổ chính. Tự chạy cùng Windows (--tray): chỉ chạy ngầm.
            bool first = !AppSettings.FirstRunDone;
            if (first) { AppSettings.FirstRunDone = true; AppSettings.Save(); }
            if (!startHidden || first)
            {
                // Hẹn giờ ngắn: cửa sổ hiện sau khi vòng lặp thông điệp đã chạy
                Timer showTimer = new Timer { Interval = 150 };
                showTimer.Tick += delegate { showTimer.Stop(); showTimer.Dispose(); ShowSettings(); };
                showTimer.Start();
            }
        }

        private bool TryRegisterHotKey(int id, uint mods, uint vk)
        {
            try { return RegisterHotKey(dummyForm.Handle, id, mods, vk); } catch { return false; }
        }

        private void OnShowSignal(object state, bool timedOut)
        {
            try { dummyForm.BeginInvoke(new MethodInvoker(ShowSettings)); } catch { }
        }

        // ---------- Khởi động cùng Windows ----------
        public static bool IsStartupEnabled()
        {
            try { using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RUN_KEY_PATH, false)) return key != null && key.GetValue(RUN_VALUE_NAME) != null; } catch { return false; }
        }
        public static bool SetStartupEnabled(bool enable)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RUN_KEY_PATH, true))
                {
                    if (key == null) return false;
                    if (enable) key.SetValue(RUN_VALUE_NAME, "\"" + Application.ExecutablePath + "\" --tray");
                    else key.DeleteValue(RUN_VALUE_NAME, false);
                    return true;
                }
            }
            catch { return false; }
        }

        private void TrayIcon_MouseClick(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left) OnCaptureRequest(sender, e); }

        // ---------- Cửa sổ chính ----------
        private void ShowSettings()
        {
            if (settingsForm == null || settingsForm.IsDisposed)
            {
                settingsForm = new SettingsForm();
                settingsForm.CaptureRequested += new EventHandler(OnCaptureRequest);
            }
            settingsForm.RefreshAll();
            if (!settingsForm.Visible) settingsForm.Show();
            if (settingsForm.WindowState == FormWindowState.Minimized) settingsForm.WindowState = FormWindowState.Normal;
            settingsForm.Activate();
            settingsForm.BringToFront();
        }
        private void OnOpenSettings(object sender, EventArgs e) { ShowSettings(); }

        // ---------- Chụp ----------
        private void OnCaptureRequest(object sender, EventArgs e)
        {
            if (capturePending) return;
            if (activeCaptureForm != null && !activeCaptureForm.IsDisposed) return;

            // Giấu cửa sổ chính trước khi chụp để nó không lọt vào ảnh, chụp xong thì hiện lại
            // Tuỳ chọn "chụp cả ứng dụng này": bật thì KHÔNG ẩn cửa sổ chính và không tắt thông báo, để chúng nằm trong ảnh
            bool include = AppSettings.IncludeSelf;
            bool toastHid = !include && ToastForm.DismissNow(); // thông báo cũ còn trên màn hình thì tắt đi, kẻo lọt vào ảnh
            bool hide = !include && settingsForm != null && !settingsForm.IsDisposed && settingsForm.Visible;
            settingsWasVisible = hide;
            if (hide || toastHid)
            {
                if (hide) settingsForm.Hide();
                capturePending = true;
                Timer t = new Timer { Interval = 250 };
                t.Tick += delegate { t.Stop(); t.Dispose(); capturePending = false; StartCapture(); };
                t.Start();
            }
            else StartCapture();
        }

        private void StartCapture()
        {
            activeCaptureForm = new MainForm();
            activeCaptureForm.FormClosed += delegate
            {
                activeCaptureForm = null;
                if (settingsWasVisible) ShowSettings();
                settingsWasVisible = false;
            };
            activeCaptureForm.Show();
        }

        private void OnOpenFolder(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(AppSettings.SaveFolder);
                Process.Start("explorer.exe", "\"" + AppSettings.SaveFolder + "\"");
            }
            catch (Exception ex) { MessageBox.Show(Loc.T("err.folder", ex.Message), Loc.T("err.title")); }
        }

        private void OnExit(object sender, EventArgs e)
        {
            try { UnregisterHotKey(dummyForm.Handle, HOTKEY_PRINTSCREEN); UnregisterHotKey(dummyForm.Handle, HOTKEY_FALLBACK); } catch { }
            Application.RemoveMessageFilter(hotkeyFilter);
            trayIcon.Visible = false; trayIcon.Dispose();
            if (settingsForm != null && !settingsForm.IsDisposed) { settingsForm.ForceClose = true; settingsForm.Close(); }
            if (customIconHandle != IntPtr.Zero) DestroyIcon(customIconHandle);
            dummyForm.Dispose();
            Application.Exit();
        }
    }

    public class HotkeyFilter : IMessageFilter
    {
        private const int WM_HOTKEY = 0x0312;
        private readonly Dictionary<int, EventHandler> handlers = new Dictionary<int, EventHandler>();
        public void Register(int hotkeyId, EventHandler callback) { handlers[hotkeyId] = callback; }
        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == WM_HOTKEY)
            {
                EventHandler cb;
                if (handlers.TryGetValue(m.WParam.ToInt32(), out cb)) { cb(this, EventArgs.Empty); return true; }
            }
            return false;
        }
    }

    // ============================================================
    // Thông báo ngay trong ứng dụng sau khi Sao chép / Lưu (không cướp focus, tự tắt sau ~2,5 giây)
    // ============================================================
    public class ToastForm : Form
    {
        private static ToastForm current;
        private const int LW = 300, LH = 50;
        private readonly string title, detail, path;
        private readonly Timer timer = new Timer { Interval = 15 };
        private readonly Font titleFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        private readonly Font detailFont = new Font("Segoe UI", 8.5F);
        private int phase = 0;        // 0: hiện dần, 1: giữ, 2: mờ dần
        private int holdLeft = 2200;
        private bool hovering = false;
        private readonly float s;

        // Trả về true nếu có thông báo đang hiện và vừa được tắt
        public static bool DismissNow()
        {
            ToastForm t = current;
            current = null;
            if (t == null || t.IsDisposed) return false;
            t.Close();
            return true;
        }

        public static void ShowToast(string title, string detail, string filePath)
        {
            DismissNow();
            ToastForm t = new ToastForm(title, detail, filePath);
            current = t;
            t.Show();
        }

        private ToastForm(string title, string detail, string path)
        {
            this.title = title; this.detail = detail; this.path = path;
            s = UiHelper.Scale;
            AutoScaleMode = AutoScaleMode.None;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(30, 41, 59);
            Size = new Size((int)Math.Round(LW * s), (int)Math.Round(LH * s));
            Rectangle wa = Screen.FromPoint(Cursor.Position).WorkingArea;
            int edge = (int)Math.Round(10 * s);
            Location = new Point(wa.Right - Width - edge, wa.Bottom - Height - edge); // góc phải dưới, sát màn hình
            using (GraphicsPath gp = UiHelper.RoundedRect(new Rectangle(0, 0, Width, Height), (int)Math.Round(10 * s)))
                Region = new Region(gp);
            Cursor = (path != null) ? Cursors.Hand : Cursors.Default;
            Opacity = 0;
            timer.Tick += new EventHandler(OnTick);
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000080 | 0x08000000; // WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE
                return cp;
            }
        }

        protected override void OnShown(EventArgs e) { base.OnShown(e); timer.Start(); }

        private void OnTick(object sender, EventArgs e)
        {
            if (phase == 0) { Opacity = Math.Min(0.96, Opacity + 0.12); if (Opacity >= 0.96) phase = 1; }
            else if (phase == 1) { if (!hovering) holdLeft -= timer.Interval; if (holdLeft <= 0) phase = 2; }
            else { Opacity = Math.Max(0, Opacity - 0.06); if (Opacity <= 0.05) Close(); }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hovering = true;
            if (phase == 2) { phase = 1; Opacity = 0.96; holdLeft = 1500; }
            base.OnMouseEnter(e);
        }
        protected override void OnMouseLeave(EventArgs e) { hovering = false; base.OnMouseLeave(e); }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button == MouseButtons.Left && path != null)
            {
                try { Process.Start("explorer.exe", "/select,\"" + path + "\""); } catch { }
            }
            Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            int pad = (int)Math.Round(10 * s), d = (int)Math.Round(26 * s);
            Rectangle circle = new Rectangle(pad, (Height - d) / 2, d, d);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(46, 160, 90))) g.FillEllipse(b, circle);
            using (Pen p = new Pen(Color.White, 2.6f * s))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
                g.DrawLines(p, new PointF[] {
                    new PointF(circle.Left + d * 0.27f, circle.Top + d * 0.53f),
                    new PointF(circle.Left + d * 0.44f, circle.Top + d * 0.70f),
                    new PointF(circle.Left + d * 0.74f, circle.Top + d * 0.34f) });
            }
            int tx = circle.Right + (int)Math.Round(9 * s), tw = Width - tx - pad;
            int h1 = titleFont.Height, h2 = detailFont.Height, y0 = (Height - (h1 + h2 + 2)) / 2;
            TextFormatFlags fl = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            TextRenderer.DrawText(g, title, titleFont, new Rectangle(tx, y0, tw, h1), Color.White, fl);
            if (!string.IsNullOrEmpty(detail))
                TextRenderer.DrawText(g, detail, detailFont, new Rectangle(tx, y0 + h1 + 2, tw, h2), Color.FromArgb(170, 190, 210), fl);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            timer.Stop(); timer.Dispose();
            titleFont.Dispose(); detailFont.Dispose();
            if (current == this) current = null;
        }
    }

    // Nút hình viên thuốc, nền trong suốt: dùng trên đầu trang có nền chuyển màu
    public class PillButton : Control
    {
        private bool hover = false, down = false;
        private bool active = false;
        public bool Active { get { return active; } set { active = value; Invalidate(); } }   // đang chọn (nút ngôn ngữ)

        public PillButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            BackColor = Color.Transparent; Cursor = Cursors.Hand;
        }
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Width < 4 || Height < 4) return;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = UiHelper.RoundedRect(r, (Height - 1) / 2))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(active ? 235 : (down ? 96 : (hover ? 74 : 46)), 255, 255, 255))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(hover ? 170 : 95, 255, 255, 255))) g.DrawPath(pen, p);
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, active ? Color.FromArgb(11, 79, 108) : Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }
    }

    // Panel vẽ đệm kép: kéo giãn cửa sổ không bị nhấp nháy
    public class BufferedPanel : Panel
    {
        public BufferedPanel() { DoubleBuffered = true; SetStyle(ControlStyles.ResizeRedraw, true); }
    }

    public enum ToolAction { SelectRect, SelectFree, Pen, Rectangle, Line, Arrow, Highlight, Blur, Step, Text, Color, Undo, Redo, Copy, Save, Share, Close }

    // ============================================================
    // Hỗ trợ màn hình độ phân giải cao (125%, 150%...)
    // ============================================================
    public static class UiHelper
    {
        private static float scale = 0f;
        private static bool hasOverride = false;
        private static PropertyInfo dpiProp; private static bool dpiPropLooked = false;
        public static float Scale
        {
            get
            {
                if (scale <= 0f)
                {
                    try { using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) scale = g.DpiX / 96f; }
                    catch { scale = 1f; }
                    float ov; // ghi đè khi kiểm thử giao diện: HACHIHI_UI_SCALE=1.5
                    if (float.TryParse(Environment.GetEnvironmentVariable("HACHIHI_UI_SCALE"), NumberStyles.Float, CultureInfo.InvariantCulture, out ov) && ov >= 1f && ov <= 4f) { scale = ov; hasOverride = true; }
                    if (scale < 1f) scale = 1f;
                }
                return scale;
            }
        }

        // Hệ số DPI của đúng cửa sổ đang hiển thị (Per-Monitor); lùi về hệ số hệ thống nếu hệ điều hành cũ
        public static float FormScale(Control c)
        {
            float s = Scale; // đọc trước để biết có đang ghi đè khi kiểm thử không
            if (hasOverride) return s;
            try
            {
                if (!dpiPropLooked) { dpiProp = typeof(Control).GetProperty("DeviceDpi"); dpiPropLooked = true; } // có từ .NET 4.6.2
                if (dpiProp != null && c != null)
                {
                    int d = Convert.ToInt32(dpiProp.GetValue(c, null));
                    if (d >= 96) return d / 96f;
                }
            }
            catch { }
            return s;
        }

        // Mở liên kết bằng trình duyệt mặc định; nếu không được thì chép liên kết vào Clipboard và báo cho người dùng
        public static void OpenUrl(string url, IWin32Window owner)
        {
            try { Process.Start(url); }
            catch
            {
                try { Clipboard.SetText(url); } catch { }
                MessageBox.Show(owner, Loc.T("err.browser", url),
                    Branding.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Dùng cho cửa sổ có bố cục tọa độ cố định: tự co giãn theo DPI
        public static void ApplyDpi(Form f)
        {
            f.AutoScaleDimensions = new SizeF(96F, 96F);
            f.AutoScaleMode = AutoScaleMode.Dpi;
        }

        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = Math.Max(1, radius * 2);
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    // ============================================================
    // Thành phần giao diện bo tròn dùng ở cửa sổ chính
    // ============================================================
    public class RoundPanel : Panel
    {
        public Color Fill = Color.FromArgb(240, 246, 250);
        public Color Border = Color.Empty;
        public int Radius = 10;

        public RoundPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        }
        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            RoundPanel rp = Parent as RoundPanel;
            g.Clear(rp != null ? rp.Fill : (Parent != null ? Parent.BackColor : Color.White)); // góc bo lấy màu nền của thẻ cha
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = UiHelper.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), (int)Math.Round(Radius * UiHelper.Scale)))
            {
                using (SolidBrush b = new SolidBrush(Fill)) g.FillPath(b, p);
                if (Border != Color.Empty) using (Pen pen = new Pen(Border)) g.DrawPath(pen, p);
            }
        }
    }

    public class RoundButton : Button
    {
        public bool Primary;
        public int Radius = 8;
        private bool hover = false, down = false;

        public RoundButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0; Cursor = Cursors.Hand;
        }
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = UiHelper.RoundedRect(r, (int)Math.Round(Radius * UiHelper.Scale)))
            {
                if (Primary)
                {
                    Color top = down ? Color.FromArgb(0, 140, 185) : (hover ? Color.FromArgb(46, 200, 245) : Color.FromArgb(24, 190, 236));
                    Color bot = down ? Color.FromArgb(0, 120, 165) : (hover ? Color.FromArgb(0, 168, 220) : Color.FromArgb(0, 156, 208));
                    using (LinearGradientBrush br = new LinearGradientBrush(r, top, bot, 90f)) g.FillPath(br, p);
                }
                else
                {
                    Color fill = down ? Color.FromArgb(220, 228, 236) : (hover ? Color.FromArgb(234, 240, 246) : Color.FromArgb(246, 248, 250));
                    using (SolidBrush br = new SolidBrush(fill)) g.FillPath(br, p);
                    using (Pen pen = new Pen(Color.FromArgb(205, 212, 220))) g.DrawPath(pen, p);
                }
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    // ============================================================
    // Nút trên thanh công cụ (vẽ vector, co giãn theo DPI)
    // ============================================================
    public class IconButton : Button
    {
        public ToolAction Action; public Color AccentColor = Color.White; public bool IsActive;
        public bool Primary;        // nút nhấn mạnh (Sao chép / Lưu)
        public bool Dimmed;         // làm mờ khi không dùng được (Hoàn tác / Làm lại khi chưa có gì)
        public string Caption;      // chữ hiện bên cạnh biểu tượng
        public float UiScale = 1f;
        private bool isHovering = false;

        public IconButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0; BackColor = Color.FromArgb(34, 38, 46); TabStop = false;
        }
        public void SetLogicalSize(int w, int h) { Size = new Size((int)Math.Round(w * UiScale), (int)Math.Round(h * UiScale)); }
        protected override void OnMouseEnter(EventArgs e) { isHovering = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { isHovering = false; Invalidate(); base.OnMouseLeave(e); }

        // Mũi tên cong "↶": cung tròn 245° có đầu mũi tên ở đầu cung. Làm lại = đúng hình này lật gương.
        private static void DrawCurvedArrow(Graphics g, Color color)
        {
            const float cx = 17f, cy = 16f, R = 6.2f, a0 = 215f;
            using (Pen p = new Pen(color, 2.2f))
            using (SolidBrush b = new SolidBrush(color))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawArc(p, cx - R, cy - R, 2 * R, 2 * R, a0, 245f);
                double t = a0 * Math.PI / 180.0;
                PointF p0 = new PointF(cx + R * (float)Math.Cos(t), cy + R * (float)Math.Sin(t));
                PointF d = new PointF((float)Math.Sin(t), -(float)Math.Cos(t));   // hướng đi tiếp của mũi tên
                PointF n = new PointF(-d.Y, d.X);
                PointF tip = new PointF(p0.X + d.X * 3.4f, p0.Y + d.Y * 3.4f);
                PointF b1 = new PointF(p0.X - d.X * 2.6f + n.X * 4.4f, p0.Y - d.Y * 2.6f + n.Y * 4.4f);
                PointF b2 = new PointF(p0.X - d.X * 2.6f - n.X * 4.4f, p0.Y - d.Y * 2.6f - n.Y * 4.4f);
                g.FillPolygon(b, new PointF[] { tip, b1, b2 });
            }
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Color.FromArgb(34, 38, 46));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.ScaleTransform(UiScale, UiScale); // vẽ theo đơn vị logic 96 DPI rồi phóng to

            int lw = (int)Math.Round(Width / UiScale), lh = (int)Math.Round(Height / UiScale);
            bool hot = isHovering && !Dimmed;
            Color? fill = null;
            if (Primary) fill = hot ? Color.FromArgb(0, 150, 195) : Color.FromArgb(0, 168, 214);
            else if (IsActive) fill = Color.FromArgb(0, 150, 205);
            else if (hot) fill = Color.FromArgb(66, 72, 88);
            Color lineColor = (Primary || IsActive) ? Color.White : (Dimmed ? Color.FromArgb(105, 112, 126) : Color.FromArgb(228, 232, 238));

            if (fill.HasValue)
                using (GraphicsPath path = UiHelper.RoundedRect(new Rectangle(0, 0, lw - 1, lh - 1), 6))
                using (SolidBrush sb = new SolidBrush(fill.Value)) g.FillPath(sb, path);
            Color bg = fill.HasValue ? fill.Value : Parent != null ? Parent.BackColor : Color.FromArgb(34, 38, 46);

            Rectangle r = new Rectangle(0, 0, 34, lh); r.Inflate(-8, -7);
            using (Pen icon = new Pen(lineColor, 2f))
            using (SolidBrush lineBrush = new SolidBrush(lineColor))
            {
                icon.StartCap = LineCap.Round; icon.EndCap = LineCap.Round; icon.LineJoin = LineJoin.Round;
                switch (Action)
                {
                    case ToolAction.SelectRect:
                        using (Pen dp = new Pen(lineColor, 1.8f) { DashStyle = DashStyle.Dash })
                            g.DrawRectangle(dp, r.Left, r.Top + 1, r.Width, r.Height - 2);
                        break;
                    case ToolAction.SelectFree:
                        using (Pen dp = new Pen(lineColor, 1.8f) { DashStyle = DashStyle.Dash })
                            g.DrawClosedCurve(dp, new PointF[] { new PointF(r.Left + 2, r.Top + 4), new PointF(r.Left + 9, r.Top), new PointF(r.Right, r.Top + 4), new PointF(r.Right - 3, r.Bottom - 1), new PointF(r.Left + 6, r.Bottom - 2) });
                        break;
                    case ToolAction.Pen:
                        g.DrawLine(icon, r.Left + 1, r.Bottom - 1, r.Right - 2, r.Top + 2);
                        g.FillEllipse(lineBrush, r.Right - 4, r.Top - 1, 5, 5);
                        break;
                    case ToolAction.Rectangle:
                        using (GraphicsPath rp = UiHelper.RoundedRect(new Rectangle(r.Left, r.Top + 1, r.Width, r.Height - 2), 2)) g.DrawPath(icon, rp);
                        break;
                    case ToolAction.Line: g.DrawLine(icon, r.Left + 1, r.Bottom - 1, r.Right - 1, r.Top + 1); break;
                    case ToolAction.Arrow:
                        g.DrawLine(icon, r.Left + 1, r.Bottom - 1, r.Right - 3, r.Top + 3);
                        g.FillPolygon(lineBrush, new PointF[] { new PointF(r.Right, r.Top), new PointF(r.Right - 9, r.Top + 1.5f), new PointF(r.Right - 1.5f, r.Top + 9) });
                        break;
                    case ToolAction.Highlight:
                        using (SolidBrush hb = new SolidBrush(Color.FromArgb(IsActive ? 255 : 225, 255, 224, 0)))
                        using (GraphicsPath hp = UiHelper.RoundedRect(new Rectangle(r.Left, r.Top + 2, r.Width, r.Height - 4), 2))
                            g.FillPath(hb, hp);
                        using (Pen ul = new Pen(lineColor, 1.6f)) g.DrawLine(ul, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1);
                        break;
                    case ToolAction.Blur:
                        {
                            int cw = Math.Max(3, r.Width / 3), ch = Math.Max(3, r.Height / 3);
                            for (int iy = 0; iy < 3; iy++)
                                for (int ix = 0; ix < 3; ix++)
                                    if (((ix + iy) & 1) == 0) g.FillRectangle(lineBrush, r.Left + ix * cw, r.Top + iy * ch, cw, ch);
                        }
                        break;
                    case ToolAction.Step:
                        {
                            Rectangle cr = new Rectangle(r.Left + 1, r.Top, 16, 16);
                            g.FillEllipse(lineBrush, cr);
                            using (Font f = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel))
                            using (SolidBrush tb = new SolidBrush(bg))
                            {
                                SizeF sz = g.MeasureString("1", f);
                                g.DrawString("1", f, tb, cr.Left + (cr.Width - sz.Width) / 2f + 1, cr.Top + (cr.Height - sz.Height) / 2f);
                            }
                        }
                        break;
                    case ToolAction.Text:
                        using (Font f = new Font("Georgia", 16F, FontStyle.Bold, GraphicsUnit.Pixel))
                        {
                            SizeF sz = g.MeasureString("T", f);
                            g.DrawString("T", f, lineBrush, r.Left + (r.Width - sz.Width) / 2f + 1, r.Top + (r.Height - sz.Height) / 2f);
                        }
                        break;
                    case ToolAction.Color:
                        using (Brush swatch = new SolidBrush(AccentColor)) g.FillEllipse(swatch, r.Left + 1, r.Top, 16, 16);
                        using (Pen ring = new Pen(Color.FromArgb(235, 238, 242), 1.8f)) g.DrawEllipse(ring, r.Left + 1, r.Top, 16, 16);
                        break;
                    case ToolAction.Undo: DrawCurvedArrow(g, lineColor); break;
                    case ToolAction.Redo:
                        {
                            GraphicsState st = g.Save();
                            g.TranslateTransform(34, 0); g.ScaleTransform(-1, 1); // lật gương quanh giữa nút
                            DrawCurvedArrow(g, lineColor);
                            g.Restore(st);
                        }
                        break;
                    case ToolAction.Copy:
                        using (GraphicsPath back = UiHelper.RoundedRect(new Rectangle(r.Left, r.Top + 4, r.Width - 5, r.Height - 4), 2)) g.DrawPath(icon, back);
                        using (Brush fillBg = new SolidBrush(bg)) g.FillRectangle(fillBg, new Rectangle(r.Left + 4, r.Top, r.Width - 4, r.Height - 4));
                        using (GraphicsPath front = UiHelper.RoundedRect(new Rectangle(r.Left + 4, r.Top, r.Width - 5, r.Height - 4), 2)) g.DrawPath(icon, front);
                        break;
                    case ToolAction.Save:
                        using (GraphicsPath sp = UiHelper.RoundedRect(new Rectangle(r.Left, r.Top, r.Width, r.Height), 2)) g.DrawPath(icon, sp);
                        g.DrawLine(icon, r.Left + 4, r.Top + 1, r.Left + 4, r.Top + 5);
                        g.DrawLine(icon, r.Left + 4, r.Top + 5, r.Right - 4, r.Top + 5);
                        g.DrawLine(icon, r.Right - 4, r.Top + 5, r.Right - 4, r.Top + 1);
                        g.DrawLine(icon, r.Left + 4, r.Bottom - 2, r.Right - 4, r.Bottom - 2);
                        break;
                    case ToolAction.Share:
                        {
                            PointF pa = new PointF(r.Left + 3f, r.Top + r.Height / 2f), pb = new PointF(r.Right - 3f, r.Top + 2.5f), pc = new PointF(r.Right - 3f, r.Bottom - 2.5f);
                            g.DrawLine(icon, pa, pb); g.DrawLine(icon, pa, pc);
                            foreach (PointF dot in new PointF[] { pa, pb, pc }) g.FillEllipse(lineBrush, dot.X - 2.8f, dot.Y - 2.8f, 5.6f, 5.6f);
                        }
                        break;
                    case ToolAction.Close:
                        g.DrawLine(icon, r.Left + 2, r.Top + 1, r.Right - 2, r.Bottom - 1); g.DrawLine(icon, r.Right - 2, r.Top + 1, r.Left + 2, r.Bottom - 1);
                        break;
                }
                if (!string.IsNullOrEmpty(Caption))
                    using (Font cf = new Font("Segoe UI", 12.5F, FontStyle.Bold, GraphicsUnit.Pixel))
                    {
                        SizeF sz = g.MeasureString(Caption, cf);
                        g.DrawString(Caption, cf, lineBrush, 30, (lh - sz.Height) / 2f);
                    }
            }
        }
    }

    public class TextItem
    {
        public string Text; public Point Location; public Font ItemFont; public Color ItemColor; public Rectangle Bounds;
        public TextItem(string text, Point loc, Font font, Color color, Graphics g)
        {
            Text = text; Location = loc; ItemFont = font; ItemColor = color; UpdateBounds(g);
        }
        public void UpdateBounds(Graphics g)
        {
            SizeF sz = g.MeasureString(string.IsNullOrEmpty(Text) ? " " : Text, ItemFont);
            Bounds = new Rectangle(Location.X, Location.Y, (int)sz.Width + 4, (int)sz.Height + 4);
        }
    }

    public class ToolItem { public ToolAction Action; public string Tip; public ToolItem(ToolAction a, string t) { Action = a; Tip = t; } }

    // Một bước Undo/Redo: ảnh chụp lại vùng canvas + trạng thái chữ và số bước
    public class UndoAction
    {
        public Rectangle Region;
        public Bitmap Snapshot;
        public List<TextItem> Texts;    // danh sách chữ tại thời điểm chụp
        public int Step;                // bộ đếm số bước tại thời điểm chụp
    }

    // ============================================================
    // Giao diện chính khi chụp màn hình
    // ============================================================
    public partial class MainForm : Form
    {
        private Bitmap screenShot, dimmed, canvas; private Graphics canvasGraphics;
        private Point startPos, currentPos, lastDrawPoint;
        private bool isSelecting = false; private Rectangle selectRect = new Rectangle();
        private Pen drawPen = new Pen(Color.FromArgb(AppSettings.PenColorArgb), AppSettings.PenWidth);
        private readonly List<UndoAction> undoStack = new List<UndoAction>();
        private readonly List<UndoAction> redoStack = new List<UndoAction>();
        private const int MAX_UNDO = 30;
        private int stepCounter = 1;

        private enum DrawingTool { None, SelectRect, SelectFree, Pen, Rectangle, Line, Arrow, Highlight, Blur, Step, Text }
        private DrawingTool currentTool = DrawingTool.None;

        private static readonly Color HighlightColor = Color.FromArgb(120, 255, 230, 0);

        private enum ResizeHandle { None, TopLeft, Top, TopRight, Right, BottomRight, Bottom, BottomLeft, Left }
        private int HandleTolerance { get { return (int)Math.Round(7 * ui); } }   // theo DPI: ở 150% tay nắm to hơn, dễ bắt hơn
        private int HandleVisualSize { get { return (int)Math.Round(6 * ui); } }
        private const int MinSelectSize = 8;                                      // vùng chọn nhỏ nhất khi kéo giãn
        private bool isResizing = false; private ResizeHandle activeHandle = ResizeHandle.None;
        private int resizeFixedLeft, resizeFixedRight, resizeFixedTop, resizeFixedBottom;

        private bool isMovingSelection = false; private Point moveStartMouse; private Rectangle moveStartRect;
        private bool isDrawing = false;
        private Rectangle lastPreviewRect = Rectangle.Empty;

        private List<TextItem> textList = new List<TextItem>();
        private TextItem activeMovingText = null; private Point textMoveOffset;
        private TextBox inlineTextBox;

        // Công cụ chọn vùng (như Paint): chữ nhật hoặc tự do, kéo để di chuyển, Delete để xóa
        private bool selDefining = false, selMoving = false, selActive = false, selFloating = false;
        private Point selStart, selGrab, selGrabOffset, selOffset;
        private List<Point> selPoints = new List<Point>();
        private GraphicsPath selPath;
        private Rectangle selBounds, selLastDirty = Rectangle.Empty;
        private Bitmap floatBmp;

        private bool showSizePreview = false;
        private Timer previewTimer;

        private readonly Dictionary<float, Font> fontCache = new Dictionary<float, Font>();
        private Rectangle lastInvalidRect = Rectangle.Empty;

        private Panel toolbarPanel; private IconButton colorButton; private ToolTip toolTips = new ToolTip();
        private Panel palettePanel;
        private IconButton undoButton, redoButton;
        private List<int> sepX = new List<int>();
        private float ui = UiHelper.Scale;
        private Font sizeFont;                                   // Segoe UI cho nhãn W × H
        private Rectangle lastLabelRect = Rectangle.Empty;

        public MainForm()
        {
            AutoScaleMode = AutoScaleMode.None; // tránh WinForms tự co giãn khi DPI thay đổi
            FormBorderStyle = FormBorderStyle.None; StartPosition = FormStartPosition.Manual; TopMost = true; ShowInTaskbar = false; KeyPreview = true;
            Bounds = SystemInformation.VirtualScreen;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);

            this.MouseWheel += new MouseEventHandler(MainForm_MouseWheel);

            previewTimer = new Timer { Interval = 800 };
            previewTimer.Tick += delegate { showSizePreview = false; InvalidateSelectionArea(); previewTimer.Stop(); };

            drawPen.StartCap = LineCap.Round;
            drawPen.EndCap = LineCap.Round;
            drawPen.LineJoin = LineJoin.Round;

            toolTips.InitialDelay = 250; toolTips.ReshowDelay = 100;
            sizeFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            InitToolbar();
            InitPalette();
            InitInlineTextBox();
        }

        private void InitInlineTextBox()
        {
            inlineTextBox = new TextBox();
            inlineTextBox.BorderStyle = BorderStyle.None;
            inlineTextBox.Multiline = true;
            inlineTextBox.WordWrap = false;
            inlineTextBox.Visible = false;
            inlineTextBox.BackColor = Color.Black;
            inlineTextBox.ForeColor = Color.Red;
            inlineTextBox.Leave += new EventHandler(InlineTextBox_Commit);
            inlineTextBox.KeyDown += new KeyEventHandler(InlineTextBox_KeyDown);
            inlineTextBox.TextChanged += delegate { ResizeInlineTextBox(); };
            this.Controls.Add(inlineTextBox);
        }

        // Ô gõ chữ tự giãn theo nội dung (nhiều dòng không bị cắt)
        private void ResizeInlineTextBox()
        {
            Size sz = TextRenderer.MeasureText(inlineTextBox.Text + "W", inlineTextBox.Font);
            inlineTextBox.Size = new Size(Math.Max(250, sz.Width + 12), Math.Max(inlineTextBox.Font.Height + 10, sz.Height + 10));
        }

        private Point P(int x, int y) { return new Point((int)Math.Round(x * ui), (int)Math.Round(y * ui)); }
        private Size Sz(int w, int h) { return new Size((int)Math.Round(w * ui), (int)Math.Round(h * ui)); }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Activate(); Focus(); // nhận phím Esc / Ctrl+C ngay, không cần bấm thêm
        }

        // ---------------- Thanh công cụ ----------------
        // Nhóm: [Chọn chữ nhật, Chọn tự do] [Bút Khung Đường Mũi tên] [Tô sáng Làm mờ Số Chữ] [Màu] [Hoàn tác Làm lại] [Sao chép Lưu Chia sẻ] [Hủy]
        private void InitToolbar()
        {
            ToolItem[] tools = new ToolItem[] {
                new ToolItem(ToolAction.SelectRect, Loc.T("tool.selrect")),
                new ToolItem(ToolAction.SelectFree, Loc.T("tool.selfree")),
                new ToolItem(ToolAction.Pen, Loc.T("tool.pen")),
                new ToolItem(ToolAction.Rectangle, Loc.T("tool.rect")),
                new ToolItem(ToolAction.Line, Loc.T("tool.line")),
                new ToolItem(ToolAction.Arrow, Loc.T("tool.arrow")),
                new ToolItem(ToolAction.Highlight, Loc.T("tool.hl")),
                new ToolItem(ToolAction.Blur, Loc.T("tool.blur")),
                new ToolItem(ToolAction.Step, Loc.T("tool.step")),
                new ToolItem(ToolAction.Text, Loc.T("tool.text")),
                new ToolItem(ToolAction.Color, Loc.T("tool.color")),
                new ToolItem(ToolAction.Undo, Loc.T("tool.undo")),
                new ToolItem(ToolAction.Redo, Loc.T("tool.redo")),
                new ToolItem(ToolAction.Copy, Loc.T("tool.copy")),
                new ToolItem(ToolAction.Save, Loc.T("tool.save")),
                new ToolItem(ToolAction.Share, Loc.T("tool.share")),
                new ToolItem(ToolAction.Close, Loc.T("tool.close"))
            };

            toolbarPanel = new Panel { BackColor = Color.FromArgb(34, 38, 46), Visible = false };
            int x = 6;
            for (int i = 0; i < tools.Length; i++)
            {
                ToolAction a = tools[i].Action;
                if (a == ToolAction.Pen || a == ToolAction.Highlight || a == ToolAction.Color || a == ToolAction.Undo || a == ToolAction.Copy || a == ToolAction.Close) { x += 3; sepX.Add(x); x += 5; } // vạch ngăn giữa các nhóm
                int w = (a == ToolAction.Copy) ? 92 : (a == ToolAction.Save ? 62 : (a == ToolAction.Share ? 84 : 34));
                IconButton btn = new IconButton { Action = a, UiScale = ui };
                btn.SetLogicalSize(w, 30);
                btn.Location = P(x, 4);
                if (a == ToolAction.Copy) { btn.Caption = Loc.T("tb.copy"); btn.Primary = true; }
                if (a == ToolAction.Save) { btn.Caption = Loc.T("tb.save"); btn.Primary = true; }
                if (a == ToolAction.Share) { btn.Caption = Loc.T("tb.share"); btn.Primary = true; }
                btn.Click += new EventHandler(OnToolButtonClick);
                toolbarPanel.Controls.Add(btn);
                toolTips.SetToolTip(btn, tools[i].Tip);
                if (a == ToolAction.Color) { colorButton = btn; colorButton.AccentColor = drawPen.Color; }
                if (a == ToolAction.Undo) { undoButton = btn; btn.Dimmed = true; }
                if (a == ToolAction.Redo) { redoButton = btn; btn.Dimmed = true; }
                x += w + 2;
            }
            toolbarPanel.Size = Sz(x + 4, 38);
            using (GraphicsPath path = UiHelper.RoundedRect(new Rectangle(0, 0, toolbarPanel.Width, toolbarPanel.Height), (int)(8 * ui)))
                toolbarPanel.Region = new Region(path); // đặt một lần, không đặt lại mỗi lần vẽ
            toolbarPanel.Paint += new PaintEventHandler(ToolbarPanel_Paint);
            Controls.Add(toolbarPanel);
        }

        private void ToolbarPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = UiHelper.RoundedRect(new Rectangle(0, 0, toolbarPanel.Width - 1, toolbarPanel.Height - 1), (int)(8 * ui)))
            using (Pen p = new Pen(Color.FromArgb(78, 84, 98))) g.DrawPath(p, path);
            using (Pen sp = new Pen(Color.FromArgb(70, 76, 90)))
                foreach (int sx in sepX) g.DrawLine(sp, (int)(sx * ui), (int)(10 * ui), (int)(sx * ui), (int)(28 * ui));
        }

        // ---------------- Bảng chọn màu và cỡ nét ----------------
        private static readonly Color[] PaletteColors = new Color[] {
            Color.FromArgb(229, 57, 53), Color.FromArgb(251, 140, 0), Color.FromArgb(253, 216, 53), Color.FromArgb(67, 160, 71),
            Color.FromArgb(30, 136, 229), Color.FromArgb(142, 36, 170), Color.Black, Color.White
        };

        private void InitPalette()
        {
            palettePanel = new Panel { BackColor = Color.FromArgb(34, 38, 46), Visible = false, Size = Sz(344, 86) };
            palettePanel.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(Color.FromArgb(78, 84, 98))) e.Graphics.DrawRectangle(p, 0, 0, palettePanel.Width - 1, palettePanel.Height - 1);
            };
            for (int i = 0; i < PaletteColors.Length; i++)
            {
                Button b = new Button { FlatStyle = FlatStyle.Flat, BackColor = PaletteColors[i], Size = Sz(26, 26), Location = P(10 + i * 32, 10), TabStop = false, Cursor = Cursors.Hand, Tag = PaletteColors[i], UseVisualStyleBackColor = false };
                b.FlatAppearance.BorderColor = Color.FromArgb(210, 210, 210); b.FlatAppearance.BorderSize = 1;
                b.Click += new EventHandler(OnPaletteColor);
                palettePanel.Controls.Add(b);
            }
            Button more = new Button { Text = Loc.T("pal.more"), Font = new Font("Segoe UI", 9F), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(75, 75, 75), ForeColor = Color.White, Size = Sz(66, 26), Location = P(10 + 8 * 32, 10), TabStop = false, Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            more.FlatAppearance.BorderSize = 0;
            more.Click += delegate { PickCustomColor(); };
            palettePanel.Controls.Add(more);

            palettePanel.Controls.Add(new Label { Text = Loc.T("pal.size"), Font = new Font("Segoe UI", 9F), ForeColor = Color.Silver, BackColor = Color.Transparent, Location = P(10, 49), Size = Sz(52, 26), TextAlign = ContentAlignment.MiddleLeft });
            int[] widths = { 2, 4, 8, 14 };
            string[] names = { Loc.T("pal.thin"), Loc.T("pal.med"), Loc.T("pal.thick"), Loc.T("pal.xthick") };
            for (int i = 0; i < widths.Length; i++)
            {
                Button sb = new Button { Text = names[i], Font = new Font("Segoe UI", 9F), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(75, 75, 75), ForeColor = Color.White, Size = Sz(62, 26), Location = P(64 + i * 66, 49), TabStop = false, Cursor = Cursors.Hand, Tag = widths[i], UseVisualStyleBackColor = false };
                sb.FlatAppearance.BorderSize = 0;
                sb.Click += new EventHandler(OnPaletteSize);
                palettePanel.Controls.Add(sb);
            }
            Controls.Add(palettePanel);
        }

        private void TogglePalette()
        {
            if (palettePanel.Visible) { palettePanel.Visible = false; return; }
            int x = toolbarPanel.Left + colorButton.Left + colorButton.Width / 2 - palettePanel.Width / 2;
            x = Math.Max(0, Math.Min(x, Width - palettePanel.Width));
            int gap = (int)(6 * ui);
            int y = toolbarPanel.Top - palettePanel.Height - gap;
            if (y < 0) y = toolbarPanel.Bottom + gap;
            palettePanel.Location = new Point(x, y);
            palettePanel.Visible = true; palettePanel.BringToFront();
        }

        private void SetPenColor(Color c)
        {
            drawPen.Color = c; colorButton.AccentColor = c; colorButton.Invalidate();
            AppSettings.PenColorArgb = c.ToArgb();
            if (inlineTextBox.Visible) inlineTextBox.ForeColor = c;
        }

        private void OnPaletteColor(object sender, EventArgs e)
        {
            SetPenColor((Color)((Button)sender).Tag);
            palettePanel.Visible = false;
        }

        private void OnPaletteSize(object sender, EventArgs e)
        {
            drawPen.Width = (int)((Button)sender).Tag;
            AppSettings.PenWidth = drawPen.Width;
            palettePanel.Visible = false;
            showSizePreview = true; InvalidateSelectionArea();
            previewTimer.Stop(); previewTimer.Start();
        }

        private void PickCustomColor()
        {
            palettePanel.Visible = false;
            TopMost = false;
            using (ColorDialog cd = new ColorDialog { Color = drawPen.Color, FullOpen = true })
                if (cd.ShowDialog(this) == DialogResult.OK) SetPenColor(cd.Color);
            TopMost = true;
        }

        // ---------------- Dòng gợi ý trên đầu màn hình ----------------
        private Rectangle GetHintRect()
        {
            Rectangle pb = Screen.PrimaryScreen.Bounds; pb.Offset(-Bounds.Left, -Bounds.Top);
            int w = (int)(1000 * ui), h = (int)(52 * ui);
            return new Rectangle(pb.Left + (pb.Width - w) / 2, pb.Top + (int)(14 * ui), w, h);
        }

        private string GetHintText()
        {
            if (selectRect.Width <= 0 || selectRect.Height <= 0)
                return Loc.T("hint.none");
            switch (currentTool)
            {
                case DrawingTool.SelectRect: return Loc.T("hint.selrect");
                case DrawingTool.SelectFree: return Loc.T("hint.selfree");
                case DrawingTool.Pen: return Loc.T("hint.pen");
                case DrawingTool.Rectangle:
                case DrawingTool.Line:
                case DrawingTool.Arrow: return Loc.T("hint.shape");
                case DrawingTool.Highlight: return Loc.T("hint.hl");
                case DrawingTool.Blur: return Loc.T("hint.blur");
                case DrawingTool.Step: return Loc.T("hint.step");
                case DrawingTool.Text: return Loc.T("hint.text");
                default: return Loc.T("hint.default");
            }
        }

        private void InvalidateHint() { Invalidate(GetHintRect()); }

        private void DrawHint(Graphics g, Rectangle clip)
        {
            if (isSelecting || isResizing || isMovingSelection || isDrawing || screenShot == null) return;
            Rectangle hr = GetHintRect();
            if (!hr.IntersectsWith(clip)) return;
            if (selectRect.Width > 0 && Rectangle.Inflate(selectRect, 24, 24).IntersectsWith(hr)) return; // không che vùng đang chọn
            string text = GetHintText();
            using (Font f = new Font("Segoe UI", 11F))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                SizeF sz = g.MeasureString(text, f);
                float w = sz.Width + 44 * ui, h = sz.Height + 16 * ui;
                RectangleF box = new RectangleF(hr.Left + (hr.Width - w) / 2f, hr.Top + (hr.Height - h) / 2f, w, h);
                using (GraphicsPath path = UiHelper.RoundedRect(Rectangle.Round(box), (int)(h / 2)))
                using (SolidBrush bgb = new SolidBrush(Color.FromArgb(230, 30, 41, 59))) g.FillPath(bgb, path);
                g.DrawString(text, f, Brushes.White, box, sf);
            }
        }

        private void MainForm_MouseWheel(object sender, MouseEventArgs e)
        {
            if (selectRect.Width <= 0 || selectRect.Height <= 0) return;

            float newSize = drawPen.Width;
            if (e.Delta > 0) newSize += 1f;
            else newSize -= 1f;

            if (newSize < 1f) newSize = 1f;
            if (newSize > 35f) newSize = 35f;

            drawPen.Width = newSize;

            if (inlineTextBox.Visible)
            {
                inlineTextBox.Font = GetCurrentFont();
                ResizeInlineTextBox();
            }

            showSizePreview = true;
            currentPos = e.Location;
            InvalidateSelectionArea();

            previewTimer.Stop();
            previewTimer.Start();
        }

        private static bool IsDrawingToolAction(ToolAction a)
        {
            return a == ToolAction.SelectRect || a == ToolAction.SelectFree || a == ToolAction.Pen || a == ToolAction.Rectangle || a == ToolAction.Line || a == ToolAction.Arrow ||
                   a == ToolAction.Highlight || a == ToolAction.Blur || a == ToolAction.Step || a == ToolAction.Text;
        }

        private void OnToolButtonClick(object sender, EventArgs e)
        {
            IconButton clicked = (IconButton)sender;
            if (inlineTextBox.Visible) InlineTextBox_Commit(null, null);
            if (clicked.Action != ToolAction.Color) palettePanel.Visible = false;
            if (clicked.Action != ToolAction.Color && clicked.Action != ToolAction.Undo && clicked.Action != ToolAction.Redo) CommitSelection();

            if (IsDrawingToolAction(clicked.Action))
            {
                foreach (Control c in toolbarPanel.Controls) { IconButton b = c as IconButton; if (b != null) b.IsActive = false; }
            }
            switch (clicked.Action)
            {
                case ToolAction.SelectRect: currentTool = DrawingTool.SelectRect; clicked.IsActive = true; break;
                case ToolAction.SelectFree: currentTool = DrawingTool.SelectFree; clicked.IsActive = true; break;
                case ToolAction.Pen: currentTool = DrawingTool.Pen; clicked.IsActive = true; break;
                case ToolAction.Rectangle: currentTool = DrawingTool.Rectangle; clicked.IsActive = true; break;
                case ToolAction.Line: currentTool = DrawingTool.Line; clicked.IsActive = true; break;
                case ToolAction.Arrow: currentTool = DrawingTool.Arrow; clicked.IsActive = true; break;
                case ToolAction.Highlight: currentTool = DrawingTool.Highlight; clicked.IsActive = true; break;
                case ToolAction.Blur: currentTool = DrawingTool.Blur; clicked.IsActive = true; break;
                case ToolAction.Step: currentTool = DrawingTool.Step; clicked.IsActive = true; break;
                case ToolAction.Text: currentTool = DrawingTool.Text; clicked.IsActive = true; break;
                case ToolAction.Color: TogglePalette(); break;
                case ToolAction.Undo: UndoLastStroke(); break;
                case ToolAction.Redo: RedoLastStroke(); break;
                case ToolAction.Copy: CopySelectionToClipboard(); break;
                case ToolAction.Save: QuickSaveSelection(); break;
                case ToolAction.Share: ShowShareMenu(clicked); break;
                case ToolAction.Close: CloseForm(); break;
            }
            if (!IsDisposed)
            {
                foreach (Control c in toolbarPanel.Controls) c.Invalidate();
                InvalidateHint();
            }
        }

        private Font GetCurrentFont()
        {
            float fSize = 15f;
            if (drawPen.Width <= 2.1f) fSize = 12f;
            else if (drawPen.Width <= 4.1f) fSize = 15f;
            else if (drawPen.Width <= 7.1f) fSize = 20f;
            else if (drawPen.Width <= 10.1f) fSize = 26f;
            else fSize = 34f;

            Font cached;
            if (!fontCache.TryGetValue(fSize, out cached))
            {
                cached = new Font("Segoe UI", fSize, FontStyle.Bold);
                fontCache[fSize] = cached;
            }
            return cached;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                screenShot = new Bitmap(Width, Height, PixelFormat.Format32bppPArgb);
                using (Graphics g = Graphics.FromImage(screenShot)) g.CopyFromScreen(Bounds.Left, Bounds.Top, 0, 0, Size);

                // Tạo sẵn ảnh nền đã tối đi 1 lần, các lần vẽ lại chỉ việc chép ảnh này
                dimmed = new Bitmap(screenShot);
                using (Graphics gd = Graphics.FromImage(dimmed))
                using (Brush dimBrush = new SolidBrush(Color.FromArgb(140, Color.Black)))
                    gd.FillRectangle(dimBrush, 0, 0, dimmed.Width, dimmed.Height);

                canvas = new Bitmap(Width, Height, PixelFormat.Format32bppPArgb);
                canvasGraphics = Graphics.FromImage(canvas); canvasGraphics.SmoothingMode = SmoothingMode.AntiAlias;
                Cursor = Cursors.Cross;
            }
            catch (Exception ex)
            {
                TrayApplicationContext.Notify(Loc.T("err.capture", ex.Message));
                BeginInvoke((MethodInvoker)delegate { Close(); });
            }
        }

        private void InlineTextBox_Commit(object sender, EventArgs e)
        {
            if (!inlineTextBox.Visible) return;
            inlineTextBox.Visible = false;
            if (!string.IsNullOrEmpty(inlineTextBox.Text.Trim()))
            {
                PushUndoSnapshot();
                TextItem newItem = new TextItem(inlineTextBox.Text, inlineTextBox.Location, inlineTextBox.Font, inlineTextBox.ForeColor, canvasGraphics);
                textList.Add(newItem);
            }
            InvalidateSelectionArea();
        }

        private void InlineTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift) { e.SuppressKeyPress = true; this.Focus(); }
            else if (e.KeyCode == Keys.Escape) { inlineTextBox.Text = ""; e.SuppressKeyPress = true; this.Focus(); }
        }

        // Đầu mũi tên tính theo pixel (trước đây nhân với độ dày nên nét to làm đầu mũi tên quá lớn)
        private void DrawArrow(Graphics g, Pen basePen, Point start, Point end)
        {
            using (Pen arrowPen = (Pen)basePen.Clone())
            {
                float capSize = Math.Max(3.5f, 12f / basePen.Width);
                using (AdjustableArrowCap cap = new AdjustableArrowCap(capSize, capSize, true))
                {
                    arrowPen.CustomEndCap = cap;
                    g.DrawLine(arrowPen, start, end);
                }
            }
        }

        private static Rectangle NormRect(Point a, Point b)
        {
            return Rectangle.FromLTRB(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y));
        }

        // Giữ Shift: hình vuông (khung/tô sáng/làm mờ) hoặc khóa góc 45° (đường thẳng/mũi tên)
        private Point ConstrainPoint(Point from, Point to)
        {
            if ((Control.ModifierKeys & Keys.Shift) == 0) return to;
            int dx = to.X - from.X, dy = to.Y - from.Y;
            if (currentTool == DrawingTool.Line || currentTool == DrawingTool.Arrow)
            {
                double ang = Math.Atan2(dy, dx), step = Math.PI / 4;
                double snapped = Math.Round(ang / step) * step;
                double len = Math.Sqrt((double)dx * dx + (double)dy * dy);
                return new Point(from.X + (int)Math.Round(len * Math.Cos(snapped)), from.Y + (int)Math.Round(len * Math.Sin(snapped)));
            }
            if (currentTool == DrawingTool.Rectangle || currentTool == DrawingTool.Highlight || currentTool == DrawingTool.Blur)
            {
                int m = Math.Max(Math.Abs(dx), Math.Abs(dy));
                return new Point(from.X + Math.Sign(dx) * m, from.Y + Math.Sign(dy) * m);
            }
            return to;
        }

        // Vẽ hình (dùng chung cho xem trước và vẽ thật). Blur chỉ xem trước ở đây.
        private void DrawShape(Graphics g, Point a, Point b, bool preview)
        {
            Rectangle rc = NormRect(a, b);
            switch (currentTool)
            {
                case DrawingTool.Rectangle: g.DrawRectangle(drawPen, rc.X, rc.Y, rc.Width, rc.Height); break;
                case DrawingTool.Line: g.DrawLine(drawPen, a, b); break;
                case DrawingTool.Arrow: DrawArrow(g, drawPen, a, b); break;
                case DrawingTool.Highlight:
                    using (SolidBrush hb = new SolidBrush(HighlightColor)) g.FillRectangle(hb, rc);
                    break;
                case DrawingTool.Blur:
                    if (preview)
                    {
                        using (SolidBrush pb = new SolidBrush(Color.FromArgb(60, Color.White))) g.FillRectangle(pb, rc);
                        using (Pen dp = new Pen(Color.White, 1) { DashStyle = DashStyle.Dash }) g.DrawRectangle(dp, rc.X, rc.Y, rc.Width, rc.Height);
                    }
                    break;
            }
        }

        // Pixel hóa vùng ảnh gốc rồi ghi đè lên canvas (che mật khẩu, email, số điện thoại...)
        private void ApplyPixelate(Rectangle r)
        {
            r = Rectangle.Intersect(r, selectRect);
            r = Rectangle.Intersect(r, new Rectangle(0, 0, screenShot.Width, screenShot.Height));
            if (r.Width < 2 || r.Height < 2) return;
            int block = Math.Max(8, (int)(drawPen.Width * 3f));
            int sw = Math.Max(1, r.Width / block), sh = Math.Max(1, r.Height / block);
            using (Bitmap small = new Bitmap(sw, sh))
            {
                using (Graphics gs = Graphics.FromImage(small))
                {
                    gs.InterpolationMode = InterpolationMode.HighQualityBilinear;
                    gs.PixelOffsetMode = PixelOffsetMode.Half;
                    gs.DrawImage(screenShot, new Rectangle(0, 0, sw, sh), r, GraphicsUnit.Pixel);
                }
                CompositingMode oldC = canvasGraphics.CompositingMode;
                InterpolationMode oldI = canvasGraphics.InterpolationMode;
                PixelOffsetMode oldP = canvasGraphics.PixelOffsetMode;
                canvasGraphics.CompositingMode = CompositingMode.SourceCopy;
                canvasGraphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                canvasGraphics.PixelOffsetMode = PixelOffsetMode.Half;
                canvasGraphics.DrawImage(small, r, 0, 0, sw, sh, GraphicsUnit.Pixel);
                canvasGraphics.CompositingMode = oldC;
                canvasGraphics.InterpolationMode = oldI;
                canvasGraphics.PixelOffsetMode = oldP;
            }
        }

        // Huy hiệu đánh số bước tự tăng 1, 2, 3...
        private void DrawStepBadge(Point center)
        {
            int radius = (int)(9 + drawPen.Width * 1.2f);
            Rectangle rc = new Rectangle(center.X - radius, center.Y - radius, radius * 2, radius * 2);
            string label = stepCounter.ToString();
            TextRenderingHint oldHint = canvasGraphics.TextRenderingHint;
            canvasGraphics.TextRenderingHint = TextRenderingHint.AntiAlias;
            using (SolidBrush fill = new SolidBrush(drawPen.Color)) canvasGraphics.FillEllipse(fill, rc);
            using (Pen ring = new Pen(Color.White, 1.5f)) canvasGraphics.DrawEllipse(ring, rc);
            float em = radius * (label.Length > 1 ? 0.85f : 1.1f);
            using (Font f = new Font("Segoe UI", em, FontStyle.Bold, GraphicsUnit.Pixel))
            using (StringFormat sf = new StringFormat())
            using (Brush tb = new SolidBrush(ImageUtil.IdealTextColor(drawPen.Color)))
            {
                sf.Alignment = StringAlignment.Center; sf.LineAlignment = StringAlignment.Center;
                canvasGraphics.DrawString(label, f, tb, new RectangleF(rc.X, rc.Y + 1, rc.Width, rc.Height), sf);
            }
            canvasGraphics.TextRenderingHint = oldHint;
            stepCounter++;
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            if (screenShot == null || dimmed == null) return;
            Rectangle clip = Rectangle.Intersect(pe.ClipRectangle, ClientRectangle);
            if (clip.Width <= 0 || clip.Height <= 0) clip = ClientRectangle; // dự phòng: một số môi trường báo vùng vẽ rỗng

            // Nền tối: chỉ chép đúng vùng cần vẽ lại, không dựng lại lớp tối mỗi lần
            g.CompositingQuality = CompositingQuality.HighSpeed;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.DrawImage(dimmed, clip, clip, GraphicsUnit.Pixel);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (selectRect.Width > 0 && selectRect.Height > 0)
            {
                Rectangle visible = Rectangle.Intersect(selectRect, clip);
                if (visible.Width > 0 && visible.Height > 0)
                {
                    g.DrawImage(screenShot, visible, visible, GraphicsUnit.Pixel);
                    g.DrawImage(canvas, visible, visible, GraphicsUnit.Pixel);
                }

                GraphicsState gs = g.Save();
                g.SetClip(selectRect);
                foreach (TextItem item in textList)
                {
                    using (Brush b = new SolidBrush(item.ItemColor)) g.DrawString(item.Text, item.ItemFont, b, item.Location);
                    if (currentTool == DrawingTool.Text)
                    {
                        using (Pen pText = new Pen(Color.FromArgb(80, Color.LightGray), 1)) { pText.DashStyle = DashStyle.Dot; g.DrawRectangle(pText, item.Bounds); }
                    }
                }
                if (isDrawing && currentPos != lastDrawPoint && currentTool != DrawingTool.Pen && currentTool != DrawingTool.Step)
                    DrawShape(g, lastDrawPoint, ConstrainPoint(lastDrawPoint, currentPos), true);
                if (selFloating && floatBmp != null)
                    g.DrawImage(floatBmp, new Rectangle(selBounds.X + selOffset.X, selBounds.Y + selOffset.Y, floatBmp.Width, floatBmp.Height));
                DrawSelectionOutline(g);
                g.Restore(gs);

                using (Pen borderPen = new Pen(Color.FromArgb(0, 174, 219), 1) { DashStyle = DashStyle.Dash })
                using (GraphicsPath path = new GraphicsPath())
                {
                    int radius = 4; Rectangle r = selectRect;
                    path.AddArc(r.Left, r.Top, radius, radius, 180, 90); path.AddArc(r.Right - radius, r.Top, radius, radius, 270, 90); path.AddArc(r.Right - radius, r.Bottom - radius, radius, radius, 0, 90); path.AddArc(r.Left, r.Bottom - radius, radius, radius, 90, 90); path.CloseFigure();
                    g.DrawPath(borderPen, path);

                }
                if (!isDrawing) DrawResizeHandles(g);
                DrawSizeLabel(g, clip);

                if (showSizePreview && currentTool != DrawingTool.None)
                {
                    float radius = drawPen.Width / 2f + 2f;
                    if (radius < 4f) radius = 4f;

                    using (Pen shadowPen = new Pen(Color.FromArgb(150, Color.Black), 2.5f)) g.DrawEllipse(shadowPen, currentPos.X - radius, currentPos.Y - radius, radius * 2, radius * 2);
                    using (Pen indicatorPen = new Pen(Color.White, 1.5f)) g.DrawEllipse(indicatorPen, currentPos.X - radius, currentPos.Y - radius, radius * 2, radius * 2);
                }
            }

            DrawHint(g, clip);
        }

        // Nhãn "W × H": font Segoe UI, kẹp trong màn hình chứa vùng chọn (không bị tràn mép phải / mép trên)
        private string SizeLabelText() { return selectRect.Width + " × " + selectRect.Height; }

        private Rectangle SizeLabelRect()
        {
            if (selectRect.Width <= 0 || selectRect.Height <= 0 || sizeFont == null) return Rectangle.Empty;
            Size ts = TextRenderer.MeasureText(SizeLabelText(), sizeFont, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            int padX = (int)Math.Round(7 * ui), padY = (int)Math.Round(3 * ui), gap = (int)Math.Round(10 * ui);
            int w = ts.Width + padX * 2, h = ts.Height + padY * 2;

            Rectangle sr = selectRect; sr.Offset(Bounds.Left, Bounds.Top);   // tọa độ màn hình
            Rectangle mon = Screen.FromRectangle(sr).Bounds; mon.Offset(-Bounds.Left, -Bounds.Top);

            int x = Math.Min(selectRect.Left, mon.Right - w);                 // kẹp mép phải
            x = Math.Max(mon.Left, x);
            int y = selectRect.Top - h - gap;
            if (y < mon.Top) y = selectRect.Top + gap;                        // sát mép trên: đưa vào trong vùng chọn
            return new Rectangle(x, y, w, h);
        }

        private void DrawSizeLabel(Graphics g, Rectangle clip)
        {
            Rectangle lr = SizeLabelRect();
            if (lr.IsEmpty || !lr.IntersectsWith(clip)) return;
            using (GraphicsPath lp = UiHelper.RoundedRect(lr, (int)Math.Round(4 * ui)))
            using (SolidBrush lb = new SolidBrush(Color.FromArgb(235, 30, 41, 59))) g.FillPath(lb, lp);
            TextRenderer.DrawText(g, SizeLabelText(), sizeFont, lr, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }

        private void DrawResizeHandles(Graphics g)
        {
            int hs = HandleVisualSize;
            Point[] handlePoints = new Point[] {
                new Point(selectRect.Left, selectRect.Top), new Point(selectRect.Left + selectRect.Width / 2, selectRect.Top), new Point(selectRect.Right, selectRect.Top),
                new Point(selectRect.Left, selectRect.Top + selectRect.Height / 2), new Point(selectRect.Right, selectRect.Top + selectRect.Height / 2),
                new Point(selectRect.Left, selectRect.Bottom), new Point(selectRect.Left + selectRect.Width / 2, selectRect.Bottom), new Point(selectRect.Right, selectRect.Bottom)
            };
            using (Brush fill = new SolidBrush(Color.White)) using (Pen border = new Pen(Color.FromArgb(0, 174, 219), 1))
            {
                for (int i = 0; i < handlePoints.Length; i++) { Rectangle hr = new Rectangle(handlePoints[i].X - hs, handlePoints[i].Y - hs, hs * 2, hs * 2); g.FillRectangle(fill, hr); g.DrawRectangle(border, hr); }
            }
        }

        private ResizeHandle GetHandleAtPoint(Point p)
        {
            Rectangle r = selectRect;
            bool nearLeft = Math.Abs(p.X - r.Left) <= HandleTolerance, nearRight = Math.Abs(p.X - r.Right) <= HandleTolerance,
                 nearTop = Math.Abs(p.Y - r.Top) <= HandleTolerance, nearBottom = Math.Abs(p.Y - r.Bottom) <= HandleTolerance,
                 withinX = p.X >= r.Left - HandleTolerance && p.X <= r.Right + HandleTolerance,
                 withinY = p.Y >= r.Top - HandleTolerance && p.Y <= r.Bottom + HandleTolerance;
            if (nearLeft && nearTop) return ResizeHandle.TopLeft;
            if (nearRight && nearTop) return ResizeHandle.TopRight;
            if (nearLeft && nearBottom) return ResizeHandle.BottomLeft;
            if (nearRight && nearBottom) return ResizeHandle.BottomRight;
            if (nearTop && withinX) return ResizeHandle.Top;
            if (nearBottom && withinX) return ResizeHandle.Bottom;
            if (nearLeft && withinY) return ResizeHandle.Left;
            if (nearRight && withinY) return ResizeHandle.Right;
            return ResizeHandle.None;
        }

        private void UpdateHoverCursor(Point p)
        {
            if (selectRect.Width <= 0 || selectRect.Height <= 0) { Cursor = Cursors.Cross; return; }
            ResizeHandle handle = GetHandleAtPoint(p);
            if (handle == ResizeHandle.TopLeft || handle == ResizeHandle.BottomRight) { Cursor = Cursors.SizeNWSE; return; }
            if (handle == ResizeHandle.TopRight || handle == ResizeHandle.BottomLeft) { Cursor = Cursors.SizeNESW; return; }
            if (handle == ResizeHandle.Left || handle == ResizeHandle.Right) { Cursor = Cursors.SizeWE; return; }
            if (handle == ResizeHandle.Top || handle == ResizeHandle.Bottom) { Cursor = Cursors.SizeNS; return; }

            if (IsSelectTool() && selectRect.Contains(p)) { Cursor = (selActive && SelHit(p)) ? Cursors.SizeAll : Cursors.Cross; return; }
            if (selectRect.Contains(p))
            {
                if (currentTool == DrawingTool.Text)
                {
                    TextItem hoverText = GetTextAtPoint(p); Cursor = (hoverText != null) ? Cursors.Hand : Cursors.IBeam;
                }
                else Cursor = (currentTool == DrawingTool.None ? Cursors.SizeAll : Cursors.Cross);
            }
            else Cursor = Cursors.Cross;
        }

        private TextItem GetTextAtPoint(Point p)
        {
            for (int i = textList.Count - 1; i >= 0; i--) if (textList[i].Bounds.Contains(p)) return textList[i];
            return null;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (screenShot == null) return;
            palettePanel.Visible = false;
            InvalidateHint();
            if (e.Button == MouseButtons.Left)
            {
                bool hasSelection = selectRect.Width > 0 && selectRect.Height > 0;
                ResizeHandle handle = hasSelection ? GetHandleAtPoint(e.Location) : ResizeHandle.None;

                if (handle != ResizeHandle.None) { if (inlineTextBox.Visible) InlineTextBox_Commit(null, null); CommitSelection(); isResizing = true; activeHandle = handle; resizeFixedLeft = selectRect.Left; resizeFixedRight = selectRect.Right; resizeFixedTop = selectRect.Top; resizeFixedBottom = selectRect.Bottom; return; }

                if (hasSelection && selectRect.Contains(e.Location) && IsSelectTool())
                {
                    if (inlineTextBox.Visible) InlineTextBox_Commit(null, null);
                    if (selActive && SelHit(e.Location))
                    {
                        if (!selFloating) LiftSelection();
                        selMoving = true; selGrab = e.Location; selGrabOffset = selOffset;
                    }
                    else BeginSelectDefine(e.Location);
                    return;
                }

                if (hasSelection && selectRect.Contains(e.Location) && currentTool != DrawingTool.None)
                {
                    if (currentTool == DrawingTool.Text)
                    {
                        TextItem clickedText = GetTextAtPoint(e.Location);
                        if (clickedText != null)
                        {
                            if (inlineTextBox.Visible) InlineTextBox_Commit(null, null);
                            activeMovingText = clickedText; textMoveOffset = new Point(e.X - clickedText.Location.X, e.Y - clickedText.Location.Y);
                        }
                        else
                        {
                            if (inlineTextBox.Visible) InlineTextBox_Commit(null, null);

                            Font currentFont = GetCurrentFont();
                            inlineTextBox.Font = currentFont; inlineTextBox.ForeColor = drawPen.Color; inlineTextBox.Size = new Size(250, currentFont.Height + 10); inlineTextBox.Location = e.Location; inlineTextBox.Text = ""; inlineTextBox.Visible = true; inlineTextBox.Focus();

                            using (Bitmap currentBmp = GetFinalSelectionBitmap())
                            {
                                if (currentBmp != null && selectRect.Contains(e.Location))
                                {
                                    int localX = Math.Max(0, Math.Min(e.X - selectRect.X, currentBmp.Width - 1)), localY = Math.Max(0, Math.Min(e.Y - selectRect.Y, currentBmp.Height - 1));
                                    inlineTextBox.BackColor = currentBmp.GetPixel(localX, localY);
                                }
                            }
                        }
                    }
                    else if (currentTool == DrawingTool.Step)
                    {
                        PushUndoSnapshot(); DrawStepBadge(e.Location); InvalidateSelectionArea();
                    }
                    else
                    {
                        PushUndoSnapshot(); isDrawing = true; lastDrawPoint = e.Location; currentPos = e.Location; lastPreviewRect = Rectangle.Empty;
                        showSizePreview = false; previewTimer.Stop(); InvalidateSelectionArea();
                    }
                }
                else if (hasSelection && selectRect.Contains(e.Location)) { isMovingSelection = true; moveStartMouse = e.Location; moveStartRect = selectRect; }
                else if (!toolbarPanel.Bounds.Contains(e.Location)) { if (inlineTextBox.Visible) InlineTextBox_Commit(null, null); isSelecting = true; startPos = e.Location; currentTool = DrawingTool.None; foreach (Control c in toolbarPanel.Controls) { IconButton b = c as IconButton; if (b != null) b.IsActive = false; } toolbarPanel.Visible = false; ClearCanvasAndUndoHistory(); }
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (inlineTextBox.Visible) { inlineTextBox.Text = ""; InlineTextBox_Commit(null, null); }
                else if (selectRect.Width > 0 && selectRect.Height > 0) ShowSelectionContextMenu(e.Location);
                else CloseForm();
            }
        }

        // Nhấp đúp khi chưa có vùng chọn: chụp nguyên màn hình đang trỏ chuột
        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.Button != MouseButtons.Left || screenShot == null) return;
            if (selectRect.Width > 0 && selectRect.Contains(e.Location)) return;
            Rectangle mon = Screen.FromPoint(PointToScreen(e.Location)).Bounds;
            mon.Offset(-Bounds.Left, -Bounds.Top);
            isSelecting = false;
            selectRect = Rectangle.Intersect(mon, new Rectangle(Point.Empty, Size));
            UpdateToolbarPosition(); InvalidateSelectionArea(); Invalidate();
        }

        private void UpdateUndoButtons()
        {
            if (undoButton == null || redoButton == null) return;
            bool u = undoStack.Count == 0, r = redoStack.Count == 0;
            if (undoButton.Dimmed != u) { undoButton.Dimmed = u; undoButton.Invalidate(); }
            if (redoButton.Dimmed != r) { redoButton.Dimmed = r; redoButton.Invalidate(); }
        }

        private void InvalidateSelectionArea()
        {
            UpdateUndoButtons();
            Rectangle r = selectRect;
            r.Inflate((int)Math.Round(40 * ui), (int)Math.Round(50 * ui));
            Rectangle lr = SizeLabelRect();                      // nhãn có thể nằm ngoài vùng chọn (bị kẹp mép) nên phải gộp vào
            if (!lr.IsEmpty) { lr.Inflate(2, 2); r = Rectangle.Union(r, lr); }
            Rectangle union = lastInvalidRect.IsEmpty ? r : Rectangle.Union(lastInvalidRect, r);
            Invalidate(union);
            lastInvalidRect = r;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            currentPos = e.Location;
            if (isSelecting) { int x = Math.Min(startPos.X, currentPos.X), y = Math.Min(startPos.Y, currentPos.Y), width = Math.Abs(startPos.X - currentPos.X), height = Math.Abs(startPos.Y - currentPos.Y); selectRect = new Rectangle(x, y, width, height); InvalidateSelectionArea(); }
            else if (isResizing)
            {
                int mx = Math.Max(0, Math.Min(e.X, Width)), my = Math.Max(0, Math.Min(e.Y, Height));
                int fl = resizeFixedLeft, fr = resizeFixedRight, ft = resizeFixedTop, fb = resizeFixedBottom;
                if (activeHandle == ResizeHandle.TopLeft || activeHandle == ResizeHandle.Left || activeHandle == ResizeHandle.BottomLeft) fl = mx;
                if (activeHandle == ResizeHandle.TopRight || activeHandle == ResizeHandle.Right || activeHandle == ResizeHandle.BottomRight) fr = mx;
                if (activeHandle == ResizeHandle.TopLeft || activeHandle == ResizeHandle.Top || activeHandle == ResizeHandle.TopRight) ft = my;
                if (activeHandle == ResizeHandle.BottomLeft || activeHandle == ResizeHandle.Bottom || activeHandle == ResizeHandle.BottomRight) fb = my;

                Rectangle cand = Rectangle.FromLTRB(Math.Min(fl, fr), Math.Min(ft, fb), Math.Max(fl, fr), Math.Max(ft, fb));
                // Không cho khung co về 0 / quá nhỏ (khung quá nhỏ thì thanh công cụ không hiện và không vẽ tiếp được)
                if ((cand.Width >= MinSelectSize || cand.Width >= selectRect.Width) && (cand.Height >= MinSelectSize || cand.Height >= selectRect.Height))
                {
                    resizeFixedLeft = fl; resizeFixedRight = fr; resizeFixedTop = ft; resizeFixedBottom = fb;
                    selectRect = cand;
                    toolbarPanel.Visible = false; InvalidateSelectionArea();
                }
            }
            else if (isMovingSelection)
            {
                int dx = e.X - moveStartMouse.X, dy = e.Y - moveStartMouse.Y,
                    newX = Math.Max(0, Math.Min(moveStartRect.X + dx, Width - moveStartRect.Width)),
                    newY = Math.Max(0, Math.Min(moveStartRect.Y + dy, Height - moveStartRect.Height));
                selectRect = new Rectangle(newX, newY, moveStartRect.Width, moveStartRect.Height); toolbarPanel.Visible = false; InvalidateSelectionArea();
            }
            else if (activeMovingText != null) { activeMovingText.Location = new Point(e.X - textMoveOffset.X, e.Y - textMoveOffset.Y); activeMovingText.UpdateBounds(canvasGraphics); InvalidateSelectionArea(); }
            else if (selDefining) { SelectDefineMove(e.Location); }
            else if (selMoving) { SelectMoveTo(e.Location); }
            else if (isDrawing)
            {
                // Chỉ vẽ lại vùng nhỏ quanh nét vẽ thay vì cả vùng chọn
                int pad = (int)(drawPen.Width * 4f) + 16;
                if (currentTool == DrawingTool.Pen)
                {
                    if (selectRect.Contains(e.Location) && selectRect.Contains(lastDrawPoint))
                    {
                        canvasGraphics.DrawLine(drawPen, lastDrawPoint, currentPos);
                        Rectangle seg = NormRect(lastDrawPoint, currentPos); seg.Inflate(pad, pad); Invalidate(seg);
                        lastDrawPoint = currentPos;
                    }
                }
                else
                {
                    Rectangle nr = NormRect(lastDrawPoint, ConstrainPoint(lastDrawPoint, currentPos)); nr.Inflate(pad, pad);
                    Invalidate(lastPreviewRect.IsEmpty ? nr : Rectangle.Union(lastPreviewRect, nr));
                    lastPreviewRect = nr;
                }
            }
            else { if (showSizePreview) InvalidateSelectionArea(); else UpdateHoverCursor(e.Location); }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            InvalidateHint();
            if (isSelecting) { isSelecting = false; UpdateToolbarPosition(); }
            else if (isResizing) { isResizing = false; activeHandle = ResizeHandle.None; UpdateToolbarPosition(); }
            else if (isMovingSelection) { isMovingSelection = false; UpdateToolbarPosition(); }
            else if (activeMovingText != null) { activeMovingText = null; }
            else if (selDefining) { EndSelectDefine(); }
            else if (selMoving) { selMoving = false; }
            else if (isDrawing)
            {
                isDrawing = false;
                if (currentTool != DrawingTool.Pen)
                {
                    Point end = ConstrainPoint(lastDrawPoint, e.Location);
                    if (Math.Abs(end.X - lastDrawPoint.X) < 2 && Math.Abs(end.Y - lastDrawPoint.Y) < 2)
                        DiscardLastUndo(); // chỉ nhấp chuột, không kéo: bỏ bước Undo rỗng
                    else if (currentTool == DrawingTool.Blur) ApplyPixelate(NormRect(lastDrawPoint, end));
                    else DrawShape(canvasGraphics, lastDrawPoint, end, false);
                }
                InvalidateSelectionArea();
            }
        }

        // ---------------- Undo / Redo ----------------

        private Bitmap CaptureCanvasRegion(Rectangle region)
        {
            Bitmap snap = new Bitmap(region.Width, region.Height, canvas.PixelFormat);
            using (Graphics g = Graphics.FromImage(snap))
            {
                g.CompositingMode = CompositingMode.SourceCopy;
                g.DrawImage(canvas, new Rectangle(0, 0, region.Width, region.Height), region, GraphicsUnit.Pixel);
            }
            return snap;
        }

        private void RestoreCanvasRegion(UndoAction a)
        {
            canvasGraphics.ResetClip();
            CompositingMode oldMode = canvasGraphics.CompositingMode;
            canvasGraphics.CompositingMode = CompositingMode.SourceCopy;
            canvasGraphics.DrawImage(a.Snapshot, new Rectangle(a.Region.Location, a.Region.Size), 0, 0, a.Snapshot.Width, a.Snapshot.Height, GraphicsUnit.Pixel);
            canvasGraphics.CompositingMode = oldMode;
        }

        private void ClearRedoStack()
        {
            foreach (UndoAction a in redoStack) if (a.Snapshot != null) a.Snapshot.Dispose();
            redoStack.Clear();
        }

        private void PushUndoSnapshot()
        {
            if (selectRect.Width <= 0 || selectRect.Height <= 0 || canvas == null) return;
            Rectangle safeRegion = Rectangle.Intersect(selectRect, new Rectangle(Point.Empty, canvas.Size));
            if (safeRegion.Width <= 0 || safeRegion.Height <= 0) return;

            ClearRedoStack();
            if (undoStack.Count >= MAX_UNDO)
            {
                if (undoStack[0].Snapshot != null) undoStack[0].Snapshot.Dispose();
                undoStack.RemoveAt(0);
            }

            undoStack.Add(new UndoAction { Region = safeRegion, Snapshot = CaptureCanvasRegion(safeRegion), Texts = new List<TextItem>(textList), Step = stepCounter });

            // Mọi nét vẽ tiếp theo bị cắt trong vùng chọn -> Undo luôn khôi phục được đầy đủ
            canvasGraphics.SetClip(safeRegion);
        }

        private void DiscardLastUndo()
        {
            if (undoStack.Count == 0) return;
            UndoAction a = undoStack[undoStack.Count - 1];
            undoStack.RemoveAt(undoStack.Count - 1);
            if (a.Snapshot != null) a.Snapshot.Dispose();
        }

        private void ClearCanvasAndUndoHistory()
        {
            if (canvasGraphics != null) { canvasGraphics.ResetClip(); canvasGraphics.Clear(Color.Transparent); }
            foreach (UndoAction a in undoStack) if (a.Snapshot != null) a.Snapshot.Dispose();
            undoStack.Clear();
            ClearRedoStack();
            textList.Clear();
            stepCounter = 1;
            ClearSelectionState();
        }

        private void UndoLastStroke()
        {
            if (canvas == null) return;
            if (selActive && !selFloating) { ClearSelectionState(); return; } // chỉ bỏ chọn
            if (selActive) ClearSelectionState();                              // đang kéo: bỏ vùng nổi, hoàn tác bước nhấc lên
            if (undoStack.Count == 0) return;
            UndoAction action = undoStack[undoStack.Count - 1];
            undoStack.RemoveAt(undoStack.Count - 1);

            // Lưu trạng thái hiện tại để Redo
            redoStack.Add(new UndoAction { Region = action.Region, Snapshot = CaptureCanvasRegion(action.Region), Texts = new List<TextItem>(textList), Step = stepCounter });

            RestoreCanvasRegion(action);
            textList.Clear(); textList.AddRange(action.Texts);
            stepCounter = action.Step;
            action.Snapshot.Dispose();
            InvalidateSelectionArea();
        }

        private void RedoLastStroke()
        {
            if (canvas == null) return;
            if (selActive) CommitSelection();
            if (redoStack.Count == 0) return;
            UndoAction redo = redoStack[redoStack.Count - 1];
            redoStack.RemoveAt(redoStack.Count - 1);

            // Đưa trạng thái hiện tại trở lại ngăn Undo (không xóa ngăn Redo)
            undoStack.Add(new UndoAction { Region = redo.Region, Snapshot = CaptureCanvasRegion(redo.Region), Texts = new List<TextItem>(textList), Step = stepCounter });

            RestoreCanvasRegion(redo);
            textList.Clear(); textList.AddRange(redo.Texts);
            stepCounter = redo.Step;
            redo.Snapshot.Dispose();
            InvalidateSelectionArea();
        }

        // ---------------- Chọn vùng (như Paint) ----------------
        private bool IsSelectTool() { return currentTool == DrawingTool.SelectRect || currentTool == DrawingTool.SelectFree; }

        private bool SelHit(Point p)
        {
            if (!selActive || selPath == null) return false;
            return selPath.IsVisible(p.X - selOffset.X, p.Y - selOffset.Y);
        }

        private Rectangle SelCurrentBounds()
        {
            Rectangle r = selBounds; r.Offset(selOffset); return r;
        }

        private void InvalidateSelDirty(Rectangle now)
        {
            now.Inflate(6, 6);
            Invalidate(selLastDirty.IsEmpty ? now : Rectangle.Union(selLastDirty, now));
            selLastDirty = now;
        }

        private Point ClampToSelect(Point p)
        {
            return new Point(Math.Max(selectRect.Left, Math.Min(p.X, selectRect.Right - 1)), Math.Max(selectRect.Top, Math.Min(p.Y, selectRect.Bottom - 1)));
        }

        private void BeginSelectDefine(Point p)
        {
            CommitSelection();
            selDefining = true; selStart = ClampToSelect(p); currentPos = selStart;
            selPoints.Clear(); selPoints.Add(selStart);
            InvalidateSelDirty(new Rectangle(selStart, new Size(1, 1)));
        }

        private void SelectDefineMove(Point p)
        {
            p = ClampToSelect(p); currentPos = p;
            if (currentTool == DrawingTool.SelectFree)
            {
                Point last = selPoints[selPoints.Count - 1];
                if (Math.Abs(p.X - last.X) + Math.Abs(p.Y - last.Y) >= 2) selPoints.Add(p);
            }
            InvalidateSelDirty(DefineRect());
        }

        private Rectangle DefineRect()
        {
            if (currentTool == DrawingTool.SelectFree)
            {
                int x1 = int.MaxValue, y1 = int.MaxValue, x2 = int.MinValue, y2 = int.MinValue;
                foreach (Point q in selPoints) { x1 = Math.Min(x1, q.X); y1 = Math.Min(y1, q.Y); x2 = Math.Max(x2, q.X); y2 = Math.Max(y2, q.Y); }
                x1 = Math.Min(x1, currentPos.X); y1 = Math.Min(y1, currentPos.Y); x2 = Math.Max(x2, currentPos.X); y2 = Math.Max(y2, currentPos.Y);
                return Rectangle.FromLTRB(x1, y1, x2 + 1, y2 + 1);
            }
            Rectangle r = NormRect(selStart, currentPos); r.Width += 1; r.Height += 1; return r;
        }

        private void EndSelectDefine()
        {
            selDefining = false;
            GraphicsPath path = new GraphicsPath();
            Rectangle bounds;
            if (currentTool == DrawingTool.SelectFree)
            {
                if (selPoints.Count < 3) { path.Dispose(); InvalidateSelDirty(Rectangle.Empty); ClearSelectionState(); return; }
                path.AddPolygon(selPoints.ToArray());
                bounds = Rectangle.Intersect(Rectangle.Ceiling(path.GetBounds()), selectRect);
            }
            else
            {
                bounds = Rectangle.Intersect(DefineRect(), selectRect);
                path.AddRectangle(bounds);
            }
            if (bounds.Width < 3 || bounds.Height < 3) { path.Dispose(); ClearSelectionState(); return; }
            selPath = path; selBounds = bounds; selOffset = Point.Empty; selActive = true; selFloating = false;
            selPoints.Clear();
            InvalidateSelDirty(bounds);
        }

        private void SelectMoveTo(Point p)
        {
            selOffset = new Point(selGrabOffset.X + p.X - selGrab.X, selGrabOffset.Y + p.Y - selGrab.Y);
            InvalidateSelDirty(SelCurrentBounds());
        }

        // Nhấc vùng chọn ra khỏi ảnh: chép phần ảnh vào "vùng nổi", chỗ trống tô màu nền xung quanh
        private void LiftSelection()
        {
            if (!selActive || selFloating || canvas == null) return;
            PushUndoSnapshot();
            Rectangle region = Rectangle.Intersect(selectRect, new Rectangle(Point.Empty, canvas.Size));
            canvasGraphics.SetClip(region);

            // Chữ gộp vào ảnh để di chuyển cùng vùng chọn (Undo vẫn khôi phục lại chữ)
            if (textList.Count > 0)
            {
                foreach (TextItem item in textList) { using (Brush b = new SolidBrush(item.ItemColor)) canvasGraphics.DrawString(item.Text, item.ItemFont, b, item.Location); }
                textList.Clear();
            }

            floatBmp = new Bitmap(selBounds.Width, selBounds.Height);
            using (Graphics g = Graphics.FromImage(floatBmp))
            {
                g.Clear(Color.Transparent);
                g.TranslateTransform(-selBounds.X, -selBounds.Y);
                g.SetClip(selPath);
                g.DrawImage(screenShot, selBounds, selBounds, GraphicsUnit.Pixel);
                g.DrawImage(canvas, selBounds, selBounds, GraphicsUnit.Pixel);
            }

            Color fillColor = SampleSurround(region);
            SmoothingMode oldSm = canvasGraphics.SmoothingMode;
            canvasGraphics.SmoothingMode = SmoothingMode.None;
            using (SolidBrush fb = new SolidBrush(fillColor)) canvasGraphics.FillPath(fb, selPath);
            using (Pen fp = new Pen(fillColor, 1f)) canvasGraphics.DrawPath(fp, selPath);
            canvasGraphics.SmoothingMode = oldSm;
            selFloating = true;
            InvalidateSelDirty(SelCurrentBounds());
        }

        // Màu nền hay gặp nhất quanh vùng chọn (mặc định trắng như Paint)
        private Color SampleSurround(Rectangle region)
        {
            Rectangle ring = Rectangle.Intersect(Rectangle.Inflate(selBounds, 3, 3), region);
            if (ring.Width <= 0 || ring.Height <= 0) return Color.White;
            Dictionary<int, int> counts = new Dictionary<int, int>();
            using (Bitmap comp = new Bitmap(ring.Width, ring.Height))
            {
                using (Graphics g = Graphics.FromImage(comp))
                {
                    g.DrawImage(screenShot, new Rectangle(0, 0, ring.Width, ring.Height), ring, GraphicsUnit.Pixel);
                    g.DrawImage(canvas, new Rectangle(0, 0, ring.Width, ring.Height), ring, GraphicsUnit.Pixel);
                }
                for (int y = ring.Top; y < ring.Bottom; y += 2)
                    for (int x = ring.Left; x < ring.Right; x += 2)
                    {
                        if (selBounds.Contains(x, y)) continue;
                        int c = comp.GetPixel(x - ring.Left, y - ring.Top).ToArgb(), n;
                        counts.TryGetValue(c, out n); counts[c] = n + 1;
                    }
            }
            int best = 0, bestN = 0;
            foreach (KeyValuePair<int, int> kv in counts) if (kv.Value > bestN) { best = kv.Key; bestN = kv.Value; }
            if (bestN == 0) return Color.White;
            return Color.FromArgb(255, Color.FromArgb(best));
        }

        // Thả vùng nổi xuống ảnh tại vị trí hiện tại rồi bỏ chọn
        private void CommitSelection()
        {
            if (!selActive && !selDefining) return;
            if (selFloating && floatBmp != null && canvas != null)
            {
                canvasGraphics.SetClip(Rectangle.Intersect(selectRect, new Rectangle(Point.Empty, canvas.Size)));
                canvasGraphics.DrawImage(floatBmp, new Rectangle(selBounds.X + selOffset.X, selBounds.Y + selOffset.Y, floatBmp.Width, floatBmp.Height));
            }
            ClearSelectionState();
        }

        private void DeleteSelection()
        {
            if (!selActive) return;
            if (!selFloating) LiftSelection();
            ClearSelectionState(); // bỏ vùng nổi = xóa; chỗ trống đã được tô màu nền
        }

        private void ClearSelectionState()
        {
            selDefining = false; selMoving = false; selActive = false; selFloating = false;
            selPoints.Clear(); selOffset = Point.Empty;
            if (selPath != null) { selPath.Dispose(); selPath = null; }
            if (floatBmp != null) { floatBmp.Dispose(); floatBmp = null; }
            if (!selLastDirty.IsEmpty) { Invalidate(selLastDirty); selLastDirty = Rectangle.Empty; }
        }

        // Viền "kiến bò": trắng liền + đen nét đứt
        private void DrawSelectionOutline(Graphics g)
        {
            if (!selActive && !selDefining) return;
            SmoothingMode oldSm = g.SmoothingMode; g.SmoothingMode = SmoothingMode.None;
            using (Pen w = new Pen(Color.White, 1f))
            using (Pen k = new Pen(Color.Black, 1f) { DashStyle = DashStyle.Dash })
            {
                if (selDefining)
                {
                    if (currentTool == DrawingTool.SelectFree)
                    {
                        if (selPoints.Count >= 2) { g.DrawLines(w, selPoints.ToArray()); g.DrawLines(k, selPoints.ToArray()); }
                    }
                    else { Rectangle r = DefineRect(); r.Width -= 1; r.Height -= 1; g.DrawRectangle(w, r); g.DrawRectangle(k, r); }
                }
                else if (selPath != null)
                {
                    using (GraphicsPath gp = (GraphicsPath)selPath.Clone())
                    using (Matrix mt = new Matrix(1, 0, 0, 1, selOffset.X, selOffset.Y))
                    {
                        gp.Transform(mt);
                        g.DrawPath(w, gp); g.DrawPath(k, gp);
                    }
                }
            }
            g.SmoothingMode = oldSm;
        }

        // Thanh công cụ nằm dưới vùng chọn; hết chỗ thì lên trên, hết nữa thì vào trong
        private void UpdateToolbarPosition()
        {
            if (selectRect.Width < 8 || selectRect.Height < 8) return;
            int w = toolbarPanel.Width, h = toolbarPanel.Height, gap = (int)(6 * ui);
            int x = selectRect.Right - w;
            int y = selectRect.Bottom + gap;
            if (y + h > Height)
            {
                y = selectRect.Top - h - gap;
                if (y < 0) y = Math.Max(0, selectRect.Bottom - h - gap);
            }
            x = Math.Max(0, Math.Min(x, Width - w));
            toolbarPanel.Location = new Point(x, y);
            toolbarPanel.Visible = true; toolbarPanel.BringToFront();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (inlineTextBox.Visible) return base.ProcessCmdKey(ref msg, keyData);
            if ((keyData == Keys.Delete || keyData == Keys.Back) && selActive) { DeleteSelection(); return true; }
            if (keyData == Keys.Escape && (selActive || selDefining)) { CommitSelection(); return true; }
            if (keyData == Keys.Escape) { if (palettePanel.Visible) { palettePanel.Visible = false; return true; } CloseForm(); return true; }
            if (keyData == (Keys.Control | Keys.C) || keyData == Keys.Enter) { CopySelectionToClipboard(); return true; }
            if (keyData == (Keys.Control | Keys.S)) { QuickSaveSelection(); return true; }
            if (keyData == (Keys.Control | Keys.Alt | Keys.S)) { SaveSelectionAs(); return true; }
            if (keyData == (Keys.Control | Keys.Z)) { UndoLastStroke(); return true; }
            if (keyData == (Keys.Control | Keys.Y) || keyData == (Keys.Control | Keys.Shift | Keys.Z)) { RedoLastStroke(); return true; }
            if (keyData == (Keys.Control | Keys.P)) { PrintSelection(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ShowSelectionContextMenu(Point location)
        {
            ContextMenu m = new ContextMenu();
            m.MenuItems.Add(Loc.T("menu.print"), new EventHandler(OnMenuPrint));
            m.MenuItems.Add(Loc.T("menu.copy"), new EventHandler(OnMenuCopy));
            m.MenuItems.Add(Loc.T("menu.quick"), new EventHandler(OnMenuQuickSave));
            m.MenuItems.Add(Loc.T("menu.saveas"), new EventHandler(OnMenuSave));
            m.MenuItems.Add("-");
            m.MenuItems.Add(Loc.T("menu.cancel"), new EventHandler(OnMenuCancel));
            m.Show(this, location);
        }
        private void OnMenuPrint(object sender, EventArgs e) { PrintSelection(); }
        private void OnMenuCopy(object sender, EventArgs e) { CopySelectionToClipboard(); }
        private void OnMenuQuickSave(object sender, EventArgs e) { QuickSaveSelection(); }
        private void OnMenuSave(object sender, EventArgs e) { SaveSelectionAs(); }
        private void OnMenuCancel(object sender, EventArgs e) { CloseForm(); }

        private void ShowError(string msg)
        {
            TopMost = false;
            MessageBox.Show(this, msg, Loc.T("err.title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (!IsDisposed) TopMost = true;
        }

        private void PrintSelection()
        {
            Bitmap bmp = GetFinalSelectionBitmap(); if (bmp == null) return;
            try
            {
                using (PrintDocument pd = new PrintDocument())
                {
                    pd.PrintPage += delegate(object s, PrintPageEventArgs pe)
                    {
                        Rectangle b = pe.MarginBounds;
                        float sc = Math.Min((float)b.Width / bmp.Width, (float)b.Height / bmp.Height);
                        int w = (int)(bmp.Width * sc), h = (int)(bmp.Height * sc);
                        pe.Graphics.DrawImage(bmp, b.Left + (b.Width - w) / 2, b.Top + (b.Height - h) / 2, w, h);
                    };
                    using (PrintDialog pDlg = new PrintDialog { Document = pd })
                    {
                        TopMost = false;
                        if (pDlg.ShowDialog() == DialogResult.OK) { pd.Print(); CloseForm(); } else TopMost = true;
                    }
                }
            }
            catch (Exception ex) { ShowError(Loc.T("err.print", ex.Message)); }
            finally { bmp.Dispose(); }
        }

        private Bitmap GetFinalSelectionBitmap()
        {
            if (selectRect.Width <= 0 || selectRect.Height <= 0 || screenShot == null) return null;
            CommitSelection();
            Bitmap bmp = new Bitmap(selectRect.Width, selectRect.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.DrawImage(screenShot, new Rectangle(0, 0, bmp.Width, bmp.Height), selectRect, GraphicsUnit.Pixel);
                g.DrawImage(canvas, new Rectangle(0, 0, bmp.Width, bmp.Height), selectRect, GraphicsUnit.Pixel);
                g.TranslateTransform(-selectRect.X, -selectRect.Y);
                foreach (TextItem item in textList) { using (Brush b = new SolidBrush(item.ItemColor)) g.DrawString(item.Text, item.ItemFont, b, item.Location); }
                g.ResetTransform();
            }
            return bmp;
        }

        // ---------------- Chia sẻ nhanh ----------------
        private void ShowShareMenu(Control anchor)
        {
            ContextMenu m = new ContextMenu();
            MenuItem head = new MenuItem(Loc.T("share.head")); head.Enabled = false; m.MenuItems.Add(head);
            m.MenuItems.Add(Loc.T("share.zalo"), new EventHandler(delegate(object s, EventArgs ev) { ShareTo("zalo"); }));
            MenuItem zc = new MenuItem(Loc.T("share.zalo.to"));
            for (int ci = 0; ci < AppSettings.ZaloContacts.Count; ci++)
            {
                string cn, cv;
                ShareHelper.SplitContact(AppSettings.ZaloContacts[ci], out cn, out cv);
                int idx = ci;   // bản sao cho hàm xử lý bên dưới
                zc.MenuItems.Add(cn, new EventHandler(delegate(object s, EventArgs ev) { ShareTo("zaloc:" + idx); }));
            }
            if (AppSettings.ZaloContacts.Count > 0) zc.MenuItems.Add("-");
            zc.MenuItems.Add(Loc.T("share.zalo.manage"), new EventHandler(delegate(object s, EventArgs ev) { ManageContacts(); }));
            m.MenuItems.Add(zc);
            m.MenuItems.Add("Messenger", new EventHandler(delegate(object s, EventArgs ev) { ShareTo("messenger"); }));
            m.MenuItems.Add("Telegram", new EventHandler(delegate(object s, EventArgs ev) { ShareTo("telegram"); }));
            m.MenuItems.Add("WhatsApp", new EventHandler(delegate(object s, EventArgs ev) { ShareTo("whatsapp"); }));
            m.MenuItems.Add(Loc.T("share.email"), new EventHandler(delegate(object s, EventArgs ev) { ShareTo("email"); }));
            m.MenuItems.Add("Gmail", new EventHandler(delegate(object s, EventArgs ev) { ShareTo("gmail"); }));
            m.MenuItems.Add("-");
            m.MenuItems.Add(Loc.T("share.browser"), new EventHandler(delegate(object s, EventArgs ev) { ShareTo("browser"); }));
            m.MenuItems.Add(Loc.T("share.other"), new EventHandler(delegate(object s, EventArgs ev) { ShareTo("other"); }));
            m.MenuItems.Add(Loc.T("share.folder"), new EventHandler(delegate(object s, EventArgs ev) { ShareTo("folder"); }));
            m.Show(anchor, new Point(0, anchor.Height));
        }

        private void ManageContacts()
        {
            TopMost = false;   // hộp thoại phải nằm trên lớp phủ chụp
            using (ContactsForm f = new ContactsForm()) f.ShowDialog(this);
            if (!IsDisposed) TopMost = true;
        }

        private void ShareTo(string target)
        {
            try
            {
                using (Bitmap bmp = GetFinalSelectionBitmap())
                {
                    if (bmp == null) return;
                    string dir = Path.Combine(Path.GetTempPath(), "HachihiShare");
                    Directory.CreateDirectory(dir);
                    ShareHelper.CleanOld(dir);
                    string path = Path.Combine(dir, "Screenshot_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + (AppSettings.UseJpg ? ".jpg" : ".png"));
                    ImageUtil.SaveBitmapToFile(bmp, path);

                    bool chat = (target != "browser" && target != "other" && target != "folder");
                    if (chat && !ImageUtil.TrySetClipboardImage(bmp)) { ShowError(Loc.T("err.clip")); return; }  // ảnh sẵn trong Clipboard để dán

                    string name = target;
                    bool ok = true;
                    string contactValue = null;   // khác null: gửi cho một người đã lưu trong danh sách
                    if (target.StartsWith("zaloc:"))
                    {
                        int ci;
                        if (!int.TryParse(target.Substring(6), out ci) || ci < 0 || ci >= AppSettings.ZaloContacts.Count) return;
                        ShareHelper.SplitContact(AppSettings.ZaloContacts[ci], out name, out contactValue);
                        ok = ShareHelper.OpenZaloChat(contactValue);
                    }
                    else switch (target)
                    {
                        case "zalo": name = "Zalo"; ok = ShareHelper.OpenZalo(); break;
                        case "messenger": name = "Messenger"; ok = ShareHelper.OpenMessenger(); break;
                        case "telegram": name = "Telegram"; ok = ShareHelper.OpenTelegram(); break;
                        case "whatsapp": name = "WhatsApp"; ok = ShareHelper.OpenWhatsApp(); break;
                        case "email": name = "Email"; ok = ShareHelper.OpenEmail(); break;
                        case "gmail": name = "Gmail"; ok = ShareHelper.OpenGmail(); break;
                        case "browser": ok = ShareHelper.OpenInBrowser(path); break;
                        case "other": ok = ShareHelper.OpenWithDialog(path); break;
                        case "folder": ok = ShareHelper.ShowInFolder(path); break;
                    }
                    if (!ok) { ShowError(Loc.T("err.share", name)); return; }
                    // Hướng dẫn bước tiếp theo (luôn hiện, vì người dùng cần biết phải chọn người nhận và dán ảnh)
                    if (chat) TrayApplicationContext.ToastAlways(Loc.T("share.toast.t", name), Loc.T(contactValue != null ? "share.toast.d2" : "share.toast.d"), null);
                    CloseForm();
                }
            }
            catch (Exception ex) { ShowError(Loc.T("err.share", ex.Message)); }
        }

        private void CopySelectionToClipboard()
        {
            try
            {
                using (Bitmap bmp = GetFinalSelectionBitmap())
                {
                    if (bmp == null) return;
                    if (ImageUtil.TrySetClipboardImage(bmp)) { TrayApplicationContext.Toast(Loc.T("toast.copied"), Loc.T("toast.copied.d"), null); CloseForm(); }
                    else ShowError(Loc.T("err.clip"));
                }
            }
            catch (Exception ex) { ShowError(Loc.T("err.copy", ex.Message)); }
        }

        // Ctrl+S: lưu thẳng vào thư mục mặc định, tên theo thời gian, không hỏi hộp thoại
        private void QuickSaveSelection()
        {
            try
            {
                using (Bitmap bmp = GetFinalSelectionBitmap())
                {
                    if (bmp == null) return;
                    Directory.CreateDirectory(AppSettings.SaveFolder);
                    string ext = AppSettings.UseJpg ? ".jpg" : ".png";
                    string baseName = "Screenshot_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    string path = Path.Combine(AppSettings.SaveFolder, baseName + ext);
                    int n = 1;
                    while (File.Exists(path)) path = Path.Combine(AppSettings.SaveFolder, baseName + "_" + (n++) + ext);
                    ImageUtil.SaveBitmapToFile(bmp, path);
                    TrayApplicationContext.Toast(Loc.T("toast.saved"), Path.GetFileName(path), path);
                    CloseForm();
                }
            }
            catch (Exception ex) { ShowError(Loc.T("err.save", ex.Message)); }
        }

        private void SaveSelectionAs()
        {
            try
            {
                using (Bitmap bmp = GetFinalSelectionBitmap())
                {
                    if (bmp == null) return;
                    using (SaveFileDialog sfd = new SaveFileDialog())
                    {
                        sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
                        sfd.FilterIndex = AppSettings.UseJpg ? 2 : 1;
                        sfd.FileName = "Screenshot_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                        try { Directory.CreateDirectory(AppSettings.SaveFolder); sfd.InitialDirectory = AppSettings.SaveFolder; } catch { }
                        TopMost = false;
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            string path = sfd.FileName;
                            string ext = Path.GetExtension(path).ToLowerInvariant();
                            if (ext != ".png" && ext != ".jpg" && ext != ".jpeg") path += (sfd.FilterIndex == 2 ? ".jpg" : ".png");
                            ImageUtil.SaveBitmapToFile(bmp, path);
                            try { AppSettings.SaveFolder = Path.GetDirectoryName(path); AppSettings.UseJpg = (sfd.FilterIndex == 2); } catch { }
                            TrayApplicationContext.Toast(Loc.T("toast.saved"), Path.GetFileName(path), path);
                            CloseForm();
                        }
                        else TopMost = true;
                    }
                }
            }
            catch (Exception ex) { ShowError(Loc.T("err.save", ex.Message)); }
        }

        private void CloseForm() { Close(); }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            AppSettings.PenWidth = drawPen.Width;
            AppSettings.PenColorArgb = drawPen.Color.ToArgb();
            AppSettings.Save();

            if (screenShot != null) screenShot.Dispose();
            if (dimmed != null) dimmed.Dispose();
            if (canvas != null) canvas.Dispose();
            if (canvasGraphics != null) canvasGraphics.Dispose();
            if (drawPen != null) drawPen.Dispose();
            foreach (UndoAction a in undoStack) if (a.Snapshot != null) a.Snapshot.Dispose();
            undoStack.Clear();
            ClearRedoStack();
            foreach (KeyValuePair<float, Font> kv in fontCache) kv.Value.Dispose();
            fontCache.Clear();
            if (previewTimer != null) previewTimer.Dispose();
            if (sizeFont != null) sizeFont.Dispose();
            toolTips.Dispose();
        }
    }

    // ============================================================
    // Cửa sổ chính: nút chụp, hướng dẫn 3 bước, cài đặt.
    // Kéo giãn được: các khung tự co giãn theo chiều rộng/cao, nội dung luôn căn giữa và cân đối.
    // ============================================================
    public class SettingsForm : Form
    {
        public event EventHandler CaptureRequested;
        public bool ForceClose = false;

        private static readonly Color Accent = Color.FromArgb(0, 174, 219);
        private static readonly Color Dark = Color.FromArgb(30, 41, 59);

        // Kích thước thiết kế (đơn vị logic = pixel ở 100%)
        private const int HeaderH = 80, MinH = 440, BaseW = 620, BaseH = 640, Pad = 24, MaxContentW = 920, ContentH = BaseH - HeaderH;   // ContentH: chiều cao phần thân khi đủ chỗ; thấp hơn thì cuộn

        private BufferedPanel header, body;   // body: phần thân, tự có thanh cuộn khi màn hình thấp
        private Label lblTitle, lblSub, lblHint, stepsTitle, setTitle, lblFolder, lblFmt, linkGuide, linkSupport, freeTitle, freeText;
        private PillButton btnFeedback, btnVi, btnEn;
        private Button btnCapture, btnChoose, btnOpen;
        private readonly RoundPanel[] cards = new RoundPanel[3];
        private readonly RoundPanel[] badges = new RoundPanel[3];
        private readonly Label[] cardTitles = new Label[3];
        private readonly Label[] cardTexts = new Label[3];
        private RoundPanel freePanel;
        private TextBox txtFolder;
        private RadioButton rbPng, rbJpg;
        private CheckBox chkStartup, chkToast, chkSelf;
        private Label lblVersion;
        private Button btnUpdate;
        private readonly ToolTip toolTips = new ToolTip();
        private bool loading = false, built = false;
        private float curScale = 1f;

        private static Label MkLabel(string text, int x, int y, int w, int h, float size, FontStyle style, Color color)
        {
            return new Label { Text = text, Location = new Point(x, y), Size = new Size(w, h), Font = new Font("Segoe UI", size, style), ForeColor = color, BackColor = Color.Transparent, AutoSize = false, UseMnemonic = false };
        }

        private static Label MkLink(string text, float size, ContentAlignment align)
        {
            Label l = MkLabel(text, 0, 0, 10, 10, size, FontStyle.Underline, Accent);
            l.Cursor = Cursors.Hand; l.TextAlign = align;
            return l;
        }

        private static Button MkButton(string text, bool primary)
        {
            RoundButton b = new RoundButton { Text = text, Primary = primary };
            b.ForeColor = primary ? Color.White : Color.FromArgb(40, 50, 60);
            b.Font = new Font("Segoe UI", 9.5F);
            return b;
        }

        private int U(double v) { return (int)Math.Round(v * curScale); }

        // Đặt vị trí theo đơn vị logic; mép phải/dưới tính từ giá trị đã làm tròn nên không bị hở 1px
        private void Place(Control c, double x, double y, double w, double h)
        {
            c.SetBounds(U(x), U(y), U(x + w) - U(x), U(y + h) - U(y));
        }

        public SettingsForm()
        {
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.None;   // bố cục tự tính trong Relayout() theo DPI hiện tại
            Text = Branding.ProductName;
            if (TrayApplicationContext.AppIcon != null) Icon = TrayApplicationContext.AppIcon;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            DoubleBuffered = true;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5F);
            float s0 = UiHelper.FormScale(this);
            {
                // Không để cửa sổ cao / rộng hơn màn hình (laptop màn hình thấp, DPI 125-150%): phần dôi ra sẽ cuộn được
                Rectangle wa = Screen.FromPoint(Cursor.Position).WorkingArea;
                Size nc = SizeFromClientSize(new Size(100, 100));
                int ch = (int)Math.Min(Math.Round(BaseH * s0), wa.Height - (nc.Height - 100) - 16);
                int cwid = (int)Math.Min(Math.Round(BaseW * s0), wa.Width - (nc.Width - 100) - 16);
                ClientSize = new Size(Math.Max(cwid, (int)Math.Round(BaseW * s0 * 0.8)), Math.Max(ch, (int)Math.Round(MinH * s0)));
            }
            toolTips.AutoPopDelay = 9000; toolTips.InitialDelay = 350; toolTips.ReshowDelay = 100;

            // --- Đầu trang: tên + khẩu hiệu + nút phản hồi (khối "miễn phí" gộp về một thẻ duy nhất bên dưới) ---
            header = new BufferedPanel { BackColor = Dark };
            header.Paint += delegate(object hs, PaintEventArgs he)
            {
                if (header.Width <= 0 || header.Height <= 0) return;
                using (LinearGradientBrush br = new LinearGradientBrush(header.ClientRectangle, Color.FromArgb(24, 34, 52), Color.FromArgb(0, 128, 170), 0f))
                    he.Graphics.FillRectangle(br, header.ClientRectangle);
            };
            lblTitle = MkLabel(Branding.ProductName, 0, 0, 10, 10, 19F, FontStyle.Bold, Color.White);
            lblSub = MkLabel("", 0, 0, 10, 10, 9.5F, FontStyle.Regular, Color.FromArgb(170, 190, 210));
            lblSub.AutoEllipsis = true;
            btnFeedback = new PillButton { Text = "💬  Gửi phản hồi", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            btnFeedback.Click += delegate { UiHelper.OpenUrl(Branding.FeedbackUrl, this); };
            btnVi = new PillButton { Text = "VI", Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            btnEn = new PillButton { Text = "EN", Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            btnVi.Click += delegate { SetLanguage("vi"); };
            btnEn.Click += delegate { SetLanguage("en"); };
            toolTips.SetToolTip(btnVi, "Tiếng Việt");
            toolTips.SetToolTip(btnEn, "English");
            header.Controls.AddRange(new Control[] { lblTitle, lblSub, btnVi, btnEn, btnFeedback });

            // --- Nút chụp lớn ---
            btnCapture = MkButton("📸  CHỤP MÀN HÌNH NGAY", true);
            btnCapture.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            ((RoundButton)btnCapture).Radius = 12;
            btnCapture.Click += delegate { if (CaptureRequested != null) CaptureRequested(this, EventArgs.Empty); };
            toolTips.SetToolTip(btnCapture, "Bắt đầu chụp (hoặc nhấn PrintScreen / Ctrl + Shift + S ở bất kỳ đâu)");
            lblHint = MkLabel("", 0, 0, 10, 10, 9.5F, FontStyle.Regular, Color.DimGray);
            lblHint.TextAlign = ContentAlignment.MiddleCenter;

            // --- 3 bước (3 khung co giãn đều nhau theo chiều rộng) ---
            stepsTitle = MkLabel("Cách dùng nhanh", 0, 0, 10, 10, 11.5F, FontStyle.Bold, Dark);
            stepsTitle.TextAlign = ContentAlignment.MiddleLeft;
            string[] cTitle = { "Chọn vùng", "Chú thích", "Sao chép / Lưu" };
            string[] cText = {
                "Nhấn PrintScreen rồi kéo chuột quanh vùng cần chụp.",
                "Dùng thanh công cụ: vẽ khung, mũi tên, làm mờ, đánh số, chèn chữ.",
                "Bấm Sao chép (Ctrl+C) để dán vào Zalo, Email... hoặc Lưu (Ctrl+S)."
            };
            Color cardFill = Color.FromArgb(240, 246, 250);
            for (int i = 0; i < 3; i++)
            {
                cards[i] = new RoundPanel { BackColor = Color.White, Fill = cardFill, Border = Color.FromArgb(222, 232, 240), Radius = 10 };
                badges[i] = new RoundPanel { BackColor = cardFill, Fill = Accent, Radius = 12 };
                Label bn = MkLabel((i + 1).ToString(), 0, 0, 10, 10, 10.5F, FontStyle.Bold, Color.White);
                bn.TextAlign = ContentAlignment.MiddleCenter; bn.Dock = DockStyle.Fill;
                badges[i].Controls.Add(bn);
                cardTitles[i] = MkLabel(cTitle[i], 0, 0, 10, 10, 10F, FontStyle.Bold, Dark);
                cardTitles[i].TextAlign = ContentAlignment.MiddleLeft;
                cardTexts[i] = MkLabel(cText[i], 0, 0, 10, 10, 9F, FontStyle.Regular, Color.FromArgb(70, 80, 90));
                cards[i].Controls.AddRange(new Control[] { badges[i], cardTitles[i], cardTexts[i] });
            }

            // --- Cài đặt ---
            setTitle = MkLabel("Cài đặt", 0, 0, 10, 10, 11.5F, FontStyle.Bold, Dark);
            setTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblFolder = MkLabel("Thư mục lưu:", 0, 0, 10, 10, 9.5F, FontStyle.Regular, Color.Black);
            txtFolder = new TextBox { ReadOnly = true, BackColor = Color.White };
            btnChoose = MkButton("Chọn...", false);
            btnOpen = MkButton("Mở thư mục", false);
            btnChoose.Click += new EventHandler(OnChooseFolder);
            btnOpen.Click += delegate
            {
                try { Directory.CreateDirectory(AppSettings.SaveFolder); Process.Start("explorer.exe", "\"" + AppSettings.SaveFolder + "\""); } catch { }
            };
            toolTips.SetToolTip(btnChoose, "Đổi thư mục lưu nhanh (dùng cho Ctrl+S)");
            toolTips.SetToolTip(btnOpen, "Mở thư mục ảnh đã lưu trong Explorer");

            lblFmt = MkLabel("Định dạng:", 0, 0, 10, 10, 9.5F, FontStyle.Regular, Color.Black);
            rbPng = new RadioButton { Text = "PNG – sắc nét (khuyên dùng)" };
            rbJpg = new RadioButton { Text = "JPG – dung lượng nhẹ" };
            rbPng.CheckedChanged += new EventHandler(OnFormatChanged);
            rbJpg.CheckedChanged += new EventHandler(OnFormatChanged);
            toolTips.SetToolTip(rbPng, "PNG: giữ chữ và đường nét sắc nhất, hợp với ảnh chụp màn hình");
            toolTips.SetToolTip(rbJpg, "JPG: dung lượng nhỏ hơn, hợp để gửi qua mạng chậm");

            chkStartup = new CheckBox { Text = "Tự khởi động cùng Windows (chạy ngầm ở khay hệ thống, luôn sẵn sàng bấm PrintScreen)" };
            chkStartup.CheckedChanged += new EventHandler(OnStartupChanged);

            chkToast = new CheckBox { Text = "Hiện thông báo nhỏ ở góc phải dưới sau khi sao chép / lưu ảnh" };
            chkToast.CheckedChanged += new EventHandler(OnToastChanged);

            chkSelf = new CheckBox { Text = "Include this app's own window in screenshots" };
            chkSelf.CheckedChanged += new EventHandler(OnSelfChanged);

            lblVersion = MkLabel("", 0, 0, 10, 10, 9.5F, FontStyle.Regular, Color.FromArgb(90, 100, 110));
            lblVersion.TextAlign = ContentAlignment.MiddleLeft;
            btnUpdate = MkButton("", false);
            btnUpdate.Click += new EventHandler(OnUpdateClick);
            toolTips.SetToolTip(chkToast, "Tắt (mặc định): sao chép / lưu xong là im lặng, không có thông báo nào.");

            // --- Thẻ "miễn phí" duy nhất ---
            freePanel = new RoundPanel { BackColor = Color.White, Fill = Color.FromArgb(232, 245, 233), Border = Color.FromArgb(200, 230, 201), Radius = 10 };
            freeTitle = MkLabel("💚  Miễn phí, dùng vĩnh viễn", 0, 0, 10, 10, 11F, FontStyle.Bold, Color.FromArgb(27, 94, 32));
            freeText = MkLabel("Đầy đủ tính năng, không quảng cáo, không giới hạn. Ảnh chỉ lưu trên máy của bạn.", 0, 0, 10, 10, 9F, FontStyle.Regular, Color.FromArgb(60, 85, 60));
            freePanel.Controls.AddRange(new Control[] { freeTitle, freeText });

            // --- Chân trang ---
            linkGuide = MkLink("Phím tắt & hướng dẫn chi tiết", 9.5F, ContentAlignment.MiddleLeft);
            linkGuide.Click += delegate { using (AboutForm f = new AboutForm()) f.ShowDialog(this); };
            linkSupport = MkLink("Hỗ trợ: " + Branding.Phone + "  •  " + Branding.Website, 9.5F, ContentAlignment.MiddleRight);
            linkSupport.Click += delegate { UiHelper.OpenUrl("https://" + Branding.Website, this); };

            body = new BufferedPanel { AutoScroll = true, BackColor = Color.White };
            body.Controls.AddRange(new Control[] { btnCapture, lblHint, stepsTitle, cards[0], cards[1], cards[2], setTitle, lblFolder, txtFolder, btnChoose, btnOpen, lblFmt, rbPng, rbJpg, chkStartup, chkToast, chkSelf, lblVersion, btnUpdate, freePanel, linkGuide, linkSupport });
            Controls.AddRange(new Control[] { header, body });

            ResumeLayout(false);
            built = true;
            ApplyTexts();   // đặt chữ theo ngôn ngữ đã chọn (các chữ tiếng Việt ở trên chỉ là giá trị khởi tạo)
            Relayout();
            RefreshAll();
        }

        // Đặt (hoặc đặt lại khi đổi ngôn ngữ) toàn bộ chữ và chú giải trên cửa sổ chính
        private void ApplyTexts()
        {
            lblSub.Text = Loc.T("hdr.sub");
            btnFeedback.Text = Loc.T("hdr.feedback");
            toolTips.SetToolTip(btnFeedback, Loc.T("hdr.feedback.tip"));
            btnVi.Active = (AppSettings.Language == "vi");
            btnEn.Active = (AppSettings.Language == "en");
            btnCapture.Text = Loc.T("btn.capture");
            toolTips.SetToolTip(btnCapture, Loc.T("btn.capture.tip"));
            stepsTitle.Text = Loc.T("steps.title");
            for (int i = 0; i < 3; i++)
            {
                cardTitles[i].Text = Loc.T("step" + (i + 1) + ".t");
                cardTexts[i].Text = Loc.T("step" + (i + 1) + ".d");
            }
            setTitle.Text = Loc.T("set.title");
            lblFolder.Text = Loc.T("lbl.folder");
            btnChoose.Text = Loc.T("btn.choose");
            btnOpen.Text = Loc.T("btn.open");
            toolTips.SetToolTip(btnChoose, Loc.T("btn.choose.tip"));
            toolTips.SetToolTip(btnOpen, Loc.T("btn.open.tip"));
            lblFmt.Text = Loc.T("lbl.format");
            rbPng.Text = Loc.T("rb.png");
            rbJpg.Text = Loc.T("rb.jpg");
            toolTips.SetToolTip(rbPng, Loc.T("rb.png.tip"));
            toolTips.SetToolTip(rbJpg, Loc.T("rb.jpg.tip"));
            chkStartup.Text = Loc.T("chk.startup");
            chkToast.Text = Loc.T("chk.toast");
            toolTips.SetToolTip(chkToast, Loc.T("chk.toast.tip"));
            chkSelf.Text = Loc.T("chk.self");
            toolTips.SetToolTip(chkSelf, Loc.T("chk.self.tip"));
            lblVersion.Text = Loc.T("upd.version", Branding.Version);
            btnUpdate.Text = Loc.T("upd.btn");
            toolTips.SetToolTip(btnUpdate, Loc.T("upd.btn.tip"));
            freeTitle.Text = Loc.T("free.t");
            freeText.Text = Loc.T("free.d");
            linkGuide.Text = Loc.T("link.guide");
            linkSupport.Text = Loc.T("link.support", Branding.Phone, Branding.Website);
            Invalidate(true);
        }

        private void SetLanguage(string code)
        {
            if (AppSettings.Language == code) return;
            AppSettings.Language = code;
            AppSettings.Save();
            ApplyTexts();
            RefreshAll();
            TrayApplicationContext.ApplyLanguage();   // menu khay đổi theo
        }

        // Sắp xếp lại toàn bộ theo kích thước cửa sổ và DPI hiện tại
        private void Relayout()
        {
            if (!built || ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            curScale = UiHelper.FormScale(this);

            // Cỡ tối thiểu nhỏ hơn bố cục đầy đủ: màn hình thấp thì phần thân cuộn được thay vì bị cắt mất
            Size ms = SizeFromClientSize(new Size(U(BaseW), U(MinH)));
            if (MinimumSize != ms) MinimumSize = ms;

            double s = curScale;
            double W = ClientSize.Width / s, H = ClientSize.Height / s;
            double bodyH = Math.Max(0, H - HeaderH);
            bool scroll = bodyH < ContentH;
            double Hc = scroll ? ContentH : bodyH;                       // chiều cao nội dung của phần thân
            double sbw = scroll ? SystemInformation.VerticalScrollBarWidth / s : 0;
            double Wb = W - sbw;                                         // chiều rộng phần thân (trừ thanh cuộn)
            double cw = Math.Min(Wb - 2 * Pad, MaxContentW);             // nội dung không giãn quá rộng, luôn căn giữa
            double L = (Wb - cw) / 2;
            double g = Math.Min(Math.Max(0, Hc - ContentH), 64);         // chiều cao dôi ra: dồn một phần cho 3 khung
            double cwh = Math.Min(W - 2 * Pad, MaxContentW), Lh = (W - cwh) / 2;   // đầu trang luôn rộng hết cửa sổ

            SuspendLayout();
            body.SuspendLayout();
            body.AutoScrollPosition = new Point(0, 0);   // về đầu trang trước khi đặt lại vị trí (vị trí con tính theo vùng đang cuộn)

            Place(header, 0, 0, W, HeaderH);
            Place(body, 0, HeaderH, W, bodyH);
            body.AutoScrollMinSize = scroll ? new Size(0, U(ContentH)) : Size.Empty;

            Place(lblTitle, Lh, 10, cwh - 250, 36);
            Place(lblSub, Lh + 2, 48, cwh - 250, 22);
            Place(btnFeedback, Lh + cwh - 150, 25, 150, 30);
            Place(btnEn, Lh + cwh - 150 - 8 - 40, 25, 40, 30);
            Place(btnVi, Lh + cwh - 150 - 8 - 40 - 4 - 40, 25, 40, 30);

            // Từ đây toạ độ tính theo phần thân (gốc nằm ngay dưới đầu trang)
            Place(btnCapture, L, 16, cw, 56);
            Place(lblHint, L, 73, cw, 20);

            Place(stepsTitle, L, 103, 300, 30);
            double gap = 12, cardW = (cw - 2 * gap) / 3, cardH = 100 + g;
            for (int i = 0; i < 3; i++)
            {
                Place(cards[i], L + i * (cardW + gap), 134, cardW, cardH);
                badges[i].SetBounds(U(12), U(10), U(24), U(24));
                cardTitles[i].SetBounds(U(44), U(9), U(cardW - 52), U(28));
                cardTexts[i].SetBounds(U(12), U(42), U(cardW - 24), U(cardH - 48));
            }

            Place(setTitle, L, 237 + g, 300, 30);
            double btnOpenX = L + cw - 116, btnChooseX = btnOpenX - 108, txtX = L + 96;
            Place(lblFolder, L, 275 + g, 96, 22);
            Place(txtFolder, txtX, 272 + g, btnChooseX - 8 - txtX, 26);
            Place(btnChoose, btnChooseX, 268 + g, 100, 30);
            Place(btnOpen, btnOpenX, 268 + g, 116, 30);
            Place(lblFmt, L, 313 + g, 96, 22);
            Place(rbPng, txtX, 310 + g, 240, 24);
            Place(rbJpg, txtX + 244, 310 + g, Math.Max(200, L + cw - (txtX + 244)), 24);
            Place(chkStartup, L, 342 + g, cw, 24);
            Place(chkToast, L, 368 + g, cw, 24);
            Place(chkSelf, L, 394 + g, cw, 24);
            Place(lblVersion, L, 427 + g, cw - 190, 24);
            Place(btnUpdate, L + cw - 180, 423 + g, 180, 32);

            Place(freePanel, L, Hc - 100, cw, 64);           // thẻ miễn phí + chân trang luôn bám đáy phần thân
            freeTitle.SetBounds(U(14), U(8), U(cw - 28), U(24));
            freeText.SetBounds(U(14), U(34), U(cw - 28), U(24));
            Place(linkGuide, L, Hc - 26, 260, 20);
            Place(linkSupport, L + cw - 296, Hc - 26, 296, 20);

            body.ResumeLayout(false);
            ResumeLayout(false);
            Invalidate(true);
        }

        // Lăn chuột khi tiêu điểm đang ở đầu trang / cửa sổ: vẫn cuộn phần thân
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (body != null && body.VerticalScroll.Visible)
            {
                Point p = body.AutoScrollPosition;
                body.AutoScrollPosition = new Point(-p.X, -p.Y - e.Delta);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Relayout();
        }

        // Kéo cửa sổ sang màn hình có DPI khác: tính lại bố cục
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == 0x02E0 && IsHandleCreated) // WM_DPICHANGED
            {
                try { BeginInvoke(new MethodInvoker(Relayout)); } catch { }
            }
        }

        // Cập nhật hiển thị theo trạng thái hiện tại
        public void RefreshAll()
        {
            loading = true;
            txtFolder.Text = AppSettings.SaveFolder;
            toolTips.SetToolTip(txtFolder, Loc.T("folder.tip", AppSettings.SaveFolder));
            rbPng.Checked = !AppSettings.UseJpg; rbJpg.Checked = AppSettings.UseJpg;
            chkStartup.Checked = TrayApplicationContext.IsStartupEnabled();
            chkToast.Checked = AppSettings.ShowToast;
            chkSelf.Checked = AppSettings.IncludeSelf;

            if (TrayApplicationContext.HotkeyWarning != null)
            {
                lblHint.Text = "⚠ " + TrayApplicationContext.HotkeyWarning;
                lblHint.ForeColor = Color.FromArgb(200, 60, 40);
            }
            else
            {
                lblHint.Text = Loc.T("hint.after");
                lblHint.ForeColor = Color.DimGray;
            }

            loading = false;
        }

        protected override void OnActivated(EventArgs e) { base.OnActivated(e); RefreshAll(); }

        private void OnChooseFolder(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = Loc.T("dlg.folder");
                fbd.SelectedPath = AppSettings.SaveFolder;
                if (fbd.ShowDialog(this) == DialogResult.OK) { AppSettings.SaveFolder = fbd.SelectedPath; AppSettings.Save(); RefreshAll(); }
            }
        }

        private void OnFormatChanged(object sender, EventArgs e)
        {
            if (loading) return;
            AppSettings.UseJpg = rbJpg.Checked; AppSettings.Save();
        }

        // ---------------- Cập nhật ----------------
        private void OnUpdateClick(object sender, EventArgs e)
        {
            if (!Updater.IsConfigured)
            {
                MessageBox.Show(this, Loc.T("upd.nocfg"), Loc.T("upd.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            btnUpdate.Enabled = false;
            btnUpdate.Text = Loc.T("upd.checking");
            System.Threading.Thread t = new System.Threading.Thread(delegate()
            {
                Updater.ReleaseInfo info = null;
                Exception err = null;
                try { info = Updater.CheckLatest(); } catch (Exception ex) { err = ex; }
                try { BeginInvoke(new MethodInvoker(delegate { AfterUpdateCheck(info, err); })); } catch { }
            });
            t.IsBackground = true;
            t.Start();
        }

        private void AfterUpdateCheck(Updater.ReleaseInfo info, Exception err)
        {
            btnUpdate.Enabled = true;
            btnUpdate.Text = Loc.T("upd.btn");
            string title = Loc.T("upd.title");
            if (err != null) { MessageBox.Show(this, Loc.T("upd.failcheck", err.Message), title, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (info == null || !Updater.IsNewer(info.Tag, Branding.Version)) { MessageBox.Show(this, Loc.T("upd.latest", Branding.Version), title, MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (string.IsNullOrEmpty(info.AssetUrl)) { MessageBox.Show(this, Loc.T("upd.noasset", info.Tag), title, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            string notes = string.IsNullOrEmpty(info.Notes) ? Loc.T("upd.notes.none") : info.Notes.Trim();
            if (notes.Length > 700) notes = notes.Substring(0, 700) + "...";
            if (MessageBox.Show(this, Loc.T("upd.ask", info.Tag, Branding.Version, notes), title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            using (UpdateProgressForm f = new UpdateProgressForm(info))
            {
                DialogResult dr = f.ShowDialog(this);
                if (dr == DialogResult.Cancel) return;
                if (dr != DialogResult.OK) { MessageBox.Show(this, Loc.T("upd.failed", f.ErrorText), title, MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                if (!Updater.LaunchApply(f.NewExePath)) { MessageBox.Show(this, Loc.T("upd.uac"), title, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            }
            TrayApplicationContext.ExitApplication();   // file mới sẽ ghi đè file cũ rồi tự mở lại
        }

        private void OnSelfChanged(object sender, EventArgs e)
        {
            if (loading) return;
            AppSettings.IncludeSelf = chkSelf.Checked; AppSettings.Save();
        }

        private void OnToastChanged(object sender, EventArgs e)
        {
            if (loading) return;
            AppSettings.ShowToast = chkToast.Checked; AppSettings.Save();
        }

        private void OnStartupChanged(object sender, EventArgs e)
        {
            if (loading) return;
            if (!TrayApplicationContext.SetStartupEnabled(chkStartup.Checked))
            {
                MessageBox.Show(this, Loc.T("err.startup"), Loc.T("err.title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                loading = true; chkStartup.Checked = TrayApplicationContext.IsStartupEnabled(); loading = false;
            }
        }

        // Bấm X chỉ ẩn xuống khay hệ thống, không thoát ứng dụng
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!ForceClose && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                if (!AppSettings.TrayHintShown)
                {
                    AppSettings.TrayHintShown = true; AppSettings.Save();
                    TrayApplicationContext.Notify(Loc.T("tray.hint"));
                }
                return;
            }
            base.OnFormClosing(e);
        }
    }

    // ============================================================
    // Danh sách người nhận Zalo hay gửi ảnh: lưu tên + số điện thoại (hoặc link nhóm zalo.me)
    // ============================================================
    public class ContactsForm : Form
    {
        private readonly float sc;
        private int U(double v) { return (int)Math.Round(v * sc); }
        private ListBox list;
        private TextBox txtName, txtValue;

        public ContactsForm()
        {
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.None;
            sc = UiHelper.FormScale(this);
            Text = Loc.T("ct.title");
            if (TrayApplicationContext.AppIcon != null) Icon = TrayApplicationContext.AppIcon;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5F);
            ClientSize = new Size(U(460), U(440));
            MinimumSize = SizeFromClientSize(new Size(U(400), U(400)));
            AnchorStyles tl = AnchorStyles.Top | AnchorStyles.Left, tlr = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            AnchorStyles bl = AnchorStyles.Bottom | AnchorStyles.Left, blr = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            Label help = new Label { Text = Loc.T("ct.help"), AutoSize = false, ForeColor = Color.FromArgb(70, 80, 90), Location = new Point(U(20), U(14)), Size = new Size(U(420), U(62)), Anchor = tlr };
            list = new ListBox { IntegralHeight = false, Location = new Point(U(20), U(82)), Size = new Size(U(420), U(170)), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            Label l1 = new Label { Text = Loc.T("ct.name"), AutoSize = false, Location = new Point(U(20), U(262)), Size = new Size(U(420), U(20)), Anchor = blr };
            txtName = new TextBox { Location = new Point(U(20), U(284)), Size = new Size(U(420), U(26)), Anchor = blr };
            Label l2 = new Label { Text = Loc.T("ct.value"), AutoSize = false, Location = new Point(U(20), U(318)), Size = new Size(U(420), U(20)), Anchor = blr };
            txtValue = new TextBox { Location = new Point(U(20), U(340)), Size = new Size(U(420), U(26)), Anchor = blr };
            RoundButton btnAdd = new RoundButton { Text = Loc.T("ct.add"), Primary = true, ForeColor = Color.White, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(U(20), U(384)), Size = new Size(U(100), U(36)), Anchor = bl };
            RoundButton btnDel = new RoundButton { Text = Loc.T("ct.del"), ForeColor = Color.FromArgb(40, 50, 60), Font = new Font("Segoe UI", 9.5F), Location = new Point(U(128), U(384)), Size = new Size(U(100), U(36)), Anchor = bl };
            RoundButton btnClose = new RoundButton { Text = Loc.T("about.close"), ForeColor = Color.FromArgb(40, 50, 60), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(U(440 - 110), U(384)), Size = new Size(U(110), U(36)), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            btnAdd.Click += new EventHandler(OnAdd);
            btnDel.Click += new EventHandler(OnDelete);
            btnClose.Click += delegate { Close(); };
            AcceptButton = btnAdd; CancelButton = btnClose;
            Controls.AddRange(new Control[] { help, list, l1, txtName, l2, txtValue, btnAdd, btnDel, btnClose });
            ResumeLayout(false);
            PerformLayout();
            Reload();
        }

        private void Reload()
        {
            list.Items.Clear();
            foreach (string e in AppSettings.ZaloContacts)
            {
                string n, v;
                ShareHelper.SplitContact(e, out n, out v);
                list.Items.Add(n + "   —   " + v);
            }
        }

        private static string Clean(string t) { return (t ?? "").Replace("|", "/").Replace("\r", " ").Replace("\n", " ").Trim(); }

        private void OnAdd(object sender, EventArgs e)
        {
            string value = Clean(txtValue.Text);
            if (ShareHelper.ZaloUrl(value) == null)
            {
                MessageBox.Show(this, Loc.T("ct.bad"), Loc.T("err.title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string name = Clean(txtName.Text);
            if (name.Length == 0) name = value;
            if (AppSettings.ZaloContacts.Count >= 30) return;
            AppSettings.ZaloContacts.Add(name + "|" + value);
            AppSettings.Save();
            txtName.Clear(); txtValue.Clear();
            Reload();
            txtName.Focus();
        }

        private void OnDelete(object sender, EventArgs e)
        {
            int i = list.SelectedIndex;
            if (i < 0 || i >= AppSettings.ZaloContacts.Count) return;
            AppSettings.ZaloContacts.RemoveAt(i);
            AppSettings.Save();
            Reload();
        }
    }

    // ============================================================
    // Giới thiệu, phím tắt và mẹo sử dụng (kéo giãn được, nội dung tự xuống dòng theo chiều rộng)
    // ============================================================
    public class AboutForm : Form
    {
        private static readonly Color Accent = Color.FromArgb(0, 174, 219);
        private static readonly Color Dark = Color.FromArgb(30, 41, 59);
        private static readonly Color Body = Color.FromArgb(60, 70, 82);

        private RichTextBox rtb;
        private Font fHead, fBold, fReg, fGap;
        private readonly float sc;
        private int U(double v) { return (int)Math.Round(v * sc); }

        public AboutForm()
        {
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.None;
            sc = UiHelper.FormScale(this);
            Text = Loc.T("about.title");
            if (TrayApplicationContext.AppIcon != null) Icon = TrayApplicationContext.AppIcon;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true; MinimizeBox = false; ShowInTaskbar = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5F);
            ClientSize = new Size(U(520), U(580));
            MinimumSize = SizeFromClientSize(new Size(U(420), U(440)));

            Label lblTitle = new Label { Text = Branding.ProductName, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Accent, AutoSize = false, UseMnemonic = false,
                Location = new Point(U(24), U(16)), Size = new Size(U(472), U(38)), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Label lblVersion = new Label { Text = Loc.T("about.ver", Branding.Version), Font = new Font("Segoe UI", 9.5F, FontStyle.Italic), ForeColor = Color.DimGray, AutoSize = false,
                Location = new Point(U(26), U(56)), Size = new Size(U(470), U(22)), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };

            RoundPanel card = new RoundPanel { BackColor = Color.White, Fill = Color.FromArgb(246, 249, 252), Border = Color.FromArgb(222, 232, 240), Radius = 10,
                Location = new Point(U(24), U(90)), Size = new Size(U(472), U(404)), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            rtb = new RichTextBox { ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = card.Fill, ScrollBars = RichTextBoxScrollBars.Vertical, TabStop = false, DetectUrls = true,
                Location = new Point(U(14), U(12)), Size = new Size(card.Width - U(28), card.Height - U(24)), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            rtb.LinkClicked += delegate(object s, LinkClickedEventArgs e)
            {
                string url = e.LinkText;
                if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase)) url = "https://" + url;
                UiHelper.OpenUrl(url, this);
            };
            card.Controls.Add(rtb);

            RoundButton btnFeedback = new RoundButton { Text = Loc.T("hdr.feedback"), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Primary = true, ForeColor = Color.White,
                Size = new Size(U(180), U(36)), Location = new Point(U(24), U(580 - 56)), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnFeedback.Click += delegate { UiHelper.OpenUrl(Branding.FeedbackUrl, this); };
            RoundButton btnClose = new RoundButton { Text = Loc.T("about.close"), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(40, 50, 60),
                Size = new Size(U(116), U(36)), Location = new Point(U(520 - 24 - 116), U(580 - 56)), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            btnClose.Click += delegate { Close(); };
            AcceptButton = btnClose; CancelButton = btnClose;

            Controls.AddRange(new Control[] { lblTitle, lblVersion, card, btnFeedback, btnClose });
            ResumeLayout(false);
            PerformLayout();

            fHead = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            fBold = new Font("Segoe UI", 10F, FontStyle.Bold);
            fReg = new Font("Segoe UI", 10F);
            fGap = new Font("Segoe UI", 5F);
            BuildContent();
        }

        // ---- Nội dung (dựng bằng RichTextBox để tự xuống dòng khi kéo giãn) ----
        private void Run(string text, Font f, Color c)
        {
            rtb.SelectionStart = rtb.TextLength; rtb.SelectionLength = 0;
            rtb.SelectionFont = f; rtb.SelectionColor = c;
            rtb.SelectedText = text;
        }

        private void Para(int indent, int hanging)
        {
            rtb.SelectionStart = rtb.TextLength; rtb.SelectionLength = 0;
            rtb.SelectionBullet = false; rtb.SelectionIndent = indent; rtb.SelectionHangingIndent = hanging;
        }

        private void Heading(string text, bool first)
        {
            if (!first) { Para(0, 0); Run("\n", fGap, Body); }
            Para(0, 0); Run(text + "\n", fHead, Accent);
        }

        private void Bullet(string bold, string rest)
        {
            Para(U(6), U(13));
            Run("•  ", fReg, Accent);
            if (!string.IsNullOrEmpty(bold)) Run(bold, fBold, Dark);
            Run(rest + "\n", fReg, Body);
        }

        private void BuildContent()
        {
            rtb.Clear();
            Heading(Loc.T("about.keys"), true);
            Bullet(Loc.T("k.start.k"), Loc.T("k.start.d"));
            Bullet(Loc.T("k.copy.k"), Loc.T("k.copy.d"));
            Bullet("Ctrl + S", Loc.T("k.save.d"));
            Bullet("Ctrl + Alt + S", Loc.T("k.saveas.d"));
            Bullet(Loc.T("k.undo.k"), Loc.T("k.undo.d"));
            Bullet("Ctrl + P", Loc.T("k.print.d"));
            Bullet(Loc.T("k.share.k"), Loc.T("k.share.d"));
            Bullet("Esc", Loc.T("k.esc.d"));

            Heading(Loc.T("about.tips"), false);
            Bullet(Loc.T("t.wheel.k"), Loc.T("t.wheel.d"));
            Bullet(Loc.T("t.shift.k"), Loc.T("t.shift.d"));
            Bullet(Loc.T("t.handles.k"), Loc.T("t.handles.d"));
            Bullet(Loc.T("t.dbl.k"), Loc.T("t.dbl.d"));
            Bullet(Loc.T("t.blur.k"), Loc.T("t.blur.d"));
            Bullet(Loc.T("t.step.k"), Loc.T("t.step.d"));
            Bullet(Loc.T("t.right.k"), Loc.T("t.right.d"));

            Heading(Loc.T("about.contact"), false);
            Para(0, 0); Run(Branding.Company + "\n", fBold, Dark);
            Para(0, 0); Run(Branding.SupportLine + "\n", fReg, Body);
            Para(0, 0); Run("www." + Branding.Website + "\n", fReg, Body);
            Para(0, 0); Run(Loc.T("about.feedback"), fReg, Body);

            rtb.Select(0, 0);
            rtb.ScrollToCaret();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (fHead != null) fHead.Dispose();
            if (fBold != null) fBold.Dispose();
            if (fReg != null) fReg.Dispose();
            if (fGap != null) fGap.Dispose();
        }
    }
}
