# Bản đồ: Luật chơi

## Đích đến

_Đã tới: `LUAT_CHOI.md` viết ngày 16/12._

File `LUAT_CHOI.md` ghi chính xác mọi luật bản Unity sẽ dựng, mọi điểm đã được chốt (không còn "suy ra"). Chỉ là quyết định, chưa code.

## Ghi chú

- Nguồn: video (`bang_luat_choi.md`) + chơi thử game gốc màn 5 ngày 16/12 (ảnh trong `bang_chung/`).
- Quyết định từng điểm cùng người dùng; không tự chốt thay.

## Đã chốt

- **Chọn xe**: xe chỉ chọn được khi kề một ô trống có đường (qua các ô trống) tới lối ra.
  Kiểm trong game: không mâu thuẫn. Ô trống chỉ sinh ra khi lấy xe đi, mà xe lấy được thì đã thông ra lối ra, nên khi chơi bình thường mọi ô trống luôn thông. Ô trống bị vây chỉ có thể do người thiết kế màn đặt sẵn (hoặc hầm nhả xe). Vùng xám có viền bên trong bãi là "ngoài bãi", không phải ô trống.
- **Xếp vào khay**: xe mới chèn ngay sau xe cùng màu đã có; chưa có thì xếp cuối.
  Kiểm trong game: đúng. Khay R G + xe đỏ → R R G (ảnh 02). Y B B R R + xe vàng → Y Y B B R R.
- **Thua**: khay đủ 7 xe mà không có bộ 3.
  Kiểm trong game: đúng; xe thứ 7 mà vừa đủ bộ 3 thì vẫn xóa và chơi tiếp. Game gốc khi đầy khay hiện "Out of Space!" mời trả xu thêm ô, từ chối thì mất 1 mạng → "Level Failed" → "Try Again" (ảnh 03–05). Bản của mình: khay đầy → mời "Thêm chỗ" (nếu còn lượt mua) → từ chối thì thua, mất 1 mạng, có nút chơi lại.
- **Cảnh báo khay**: khay còn đúng 1 ô trống thì ô đó đỏ lên (như game gốc). Người dùng chốt 16/12.
- **Hầm**: chiếm một ô bất kỳ trong bãi (mép hoặc giữa), chắn đường như xe. Quay về 1 trong 4 hướng, có mũi tên và số xe còn lại. Dữ liệu màn ghi hướng và danh sách màu xe bên trong. Ô trước miệng hầm trống thì nhả ngay 1 xe vào đó, số giảm 1. Hết xe (số 0) vẫn nằm đó và vẫn chắn đường.
  Bằng chứng: video màn 6 (hầm ở mép, ảnh 06), ảnh người dùng gửi màn 8 (6 hầm giữa bãi) và hầm quay sang phải.
  **Ràng buộc khi thiết kế màn** (người dùng chốt 16/12): ô trước miệng hầm phải là ô trong bãi, và khi dọn hết xe/hộp/hầm khác thì ô đó phải thông được ra lối ra. Công cụ kiểm màn phải báo lỗi nếu vi phạm.
- **Hộp "?"** (đề xuất, người dùng chưa phản đối): chiếm một ô, chắn đường, không chạm lấy được. Xe sát bên (trên/dưới/trái/phải) được lấy đi thì hộp mở thành xe thường; màu ghi trong dữ liệu màn. Bằng chứng: video màn 12 (ảnh 06).
- **Tường**: không phải vật cản riêng; là ô "ngoài bãi" nằm giữa bãi, chiếm trọn một ô (cùng nền xám, viền kem như vùng ngoài bãi). Mỗi ô của màn là 1 trong 4 loại: đường trống, xe, hộp/hầm, ngoài bãi. Người dùng chốt 16/12. Bằng chứng: video màn 15 (ảnh 08).
- **Thang máy = hầm** (người dùng chốt 16/12): gộp làm một loại "hầm". Game gốc có hai hình (cổng tím có vòm; hộp cam có mũi tên), luật giống nhau; bản này dùng một hình có mũi tên. README ghi chú việc gộp.
- **Xu và mạng: giữ lại** (người dùng chốt 16/12):
  - Mạng: tối đa 5; thua mất 1; hồi 1 mạng mỗi 1 phút; hết mạng thì không vào màn được, hiện đồng hồ chờ.
  - Xu: bắt đầu 100; thắng +50, thua +20.
  - "Thêm chỗ": hiện khi khay đầy; 150 xu đổi 1 ô khay thêm và chơi tiếp; mỗi màn mua tối đa 1 lần. (Mua booster bằng xu: quyết khi chốt booster.)
  - Lưu xu, mạng, màn đã qua giữa các lần mở game.
- **Bảng Debug** (người dùng chốt 16/12): mở bằng nút Debug hiện ngay ở menu Home. Có trong bản APK nộp; README ghi cách dùng. Gồm 7 nút:
  - Tài nguyên: +1000 xu; hồi đầy mạng; bật/tắt mạng vô hạn.
  - Màn chơi: nhảy tới màn bất kỳ (kể cả chưa mở); thắng ngay; thua ngay.
  - Dữ liệu: xóa toàn bộ tiến độ đã lưu.
- **Màu xe cố định** theo dữ liệu màn (người dùng chốt 16/12). Xáo màu mỗi lần chơi lại như game gốc: để sau, làm nếu còn thời gian.

- **Bổ sung khi viết LUAT_CHOI.md** (người dùng chốt 16/12): số xe mỗi màu là bội số của 3 (tính cả hộp, hầm); xe trong hầm ra theo thứ tự ghi trong dữ liệu; chạm xe bị kẹt thì xe rung nhẹ và có tiếng báo (theo game gốc).

## Phát hiện thêm khi chơi

- 4 booster hiện ngay từ màn 5, mỗi cái 3 lượt. Đã thử trong game ngày 16/12 (video 09); người dùng xác nhận đúng:
  - **Undo**: xe vừa lấy (xe cuối vào khay) quay về đúng ô cũ trong bãi.
  - **Shuffle**: xáo màu các xe còn trong bãi; vị trí ô giữ nguyên, khay không đổi.
  - **Super Undo** (mô tả cửa hàng: "save cars for later"): rút xe trong khay ra một hàng chờ dưới khay, khay trống lại; chạm xe đang chờ thì nó vào lại khay.
  - **Magnet**: khay trống thì không làm gì. Khay có xe thì hút thêm xe cùng màu từ bãi cho đủ bộ 3 và xóa luôn.
- Chơi lại cùng màn: hình bãi giữ nguyên nhưng màu xe khác lần trước (game gốc xáo màu mỗi lần chơi).
- Có hệ thống mạng (tim) và xu.

## Chưa rõ

- Booster: dựng cái nào → chuyển sang bản đồ "5 màn và độ khó" (người dùng hẹn quyết ở đó).

## Ngoài phạm vi

(chưa có)
