# Luật chơi

Bản dựng lại cơ chế của Car Match – Traffic Puzzle.

**Nguồn sự thật duy nhất** cho luật chơi và mọi con số của game (khay, xu, mạng).
Định dạng màn, độ khó: [DU_LIEU_MAN.md](DU_LIEU_MAN.md). Lớp, cấu trúc dữ liệu: [THIET_KE_CODE.md](THIET_KE_CODE.md). Thuật ngữ: [GLOSSARY.md](GLOSSARY.md).
Bằng chứng, lý do và ngày chốt: [ban_do/LUAT_CHOI_MAP.md](ban_do/LUAT_CHOI_MAP.md).

## 1. Bãi

- Bãi là lưới ô vuông. Mỗi ô là một trong các loại:
  - **Đường trống**: xe chạy qua được.
  - **Xe**: một xe, có một màu.
  - **Hộp "?"**: che một xe (xem mục 5).
  - **Hầm**: chứa sẵn một hàng xe (xem mục 6).
  - **Ngoài bãi**: không thuộc bãi; xe không vào, không đi qua. Ô ngoài bãi nằm giữa bãi chính là **tường**.
- **Lối ra** là đường lớn chạy dọc cạnh dưới của bãi. Coi nó như **một hàng ô đường trống nằm ngay dưới hàng cuối**: xe ở hàng cuối luôn kề lối ra.
- Màu xe cố định theo dữ liệu màn. Số xe mỗi màu (tính cả xe trong hộp và hầm) là bội số của 3.

## 2. Chọn xe

- Xe **chọn được** khi kề (trên, dưới, trái, phải) một ô đường trống có đường đi qua các ô đường trống tới lối ra, hoặc kề thẳng lối ra (xe ở hàng cuối).
- Xe chọn được có mắt mở; xe bị kẹt không có mắt.
- Chạm xe chọn được: xe chạy theo đường trống ra lối ra rồi vào khay. Ô của nó thành đường trống.
- Chạm xe bị kẹt: xe rung nhẹ và phát tiếng báo; không có gì khác xảy ra.

## 3. Khay

- Khay có 7 ô.
- Xe mới vào khay đứng ngay sau xe cùng màu đã có; chưa có xe cùng màu thì đứng cuối.
- Có đủ 3 xe cùng màu thì 3 xe đó biến mất, các xe còn lại dồn sang trái.
- **Cảnh báo**: khay còn đúng 1 ô trống thì ô đó đỏ lên.

## 4. Thắng và thua

- **Thắng**: bãi hết xe (kể cả trong hộp và hầm) và khay trống.
- **Khay đầy**: khay đủ 7 xe mà không có bộ 3. Xe thứ 7 nếu tạo được bộ 3 thì vẫn xóa và chơi tiếp.
- Khi khay đầy: **thua**, hiện bảng "Out of Space!" có nút **Try Again** (chơi lại màn đó) và **Levels** (về menu chọn màn).
- Thắng: hiện bảng "Level Complete!" có nút **Next Level** (màn cuối thì là **All Levels Done**, về menu) và **Levels**.
- Trong lúc chơi luôn có nút **Restart** (chơi lại màn từ đầu) và **Levels** ở trên cùng.

## 4b. Menu chọn màn

- Mở game là vào menu: một nút cho mỗi màn trong thang màn, ghi số màu của màn. Mọi màn mở sẵn, chơi theo thứ tự nào cũng được.
- Danh sách cuộn được, nên thang có bao nhiêu màn cũng vừa màn hình.

## 5. Hộp "?"

- Chiếm một ô, chắn đường, không chạm lấy được.
- Khi một xe sát bên (trên, dưới, trái, phải) được lấy đi, hộp mở ra thành xe thường (màu ghi trong dữ liệu màn), từ đó theo luật chọn xe bình thường.
- Điều kiện mở là **việc lấy xe kề**, không phải "ô kề đang trống": ô kề trống sẵn từ đầu không làm hộp mở; ô vừa trống mà có xe khác lấp vào ngay (hầm nhả) thì hộp vẫn mở.
- Hộp mở ra thành xe không làm mở hộp khác (không có phản ứng dây chuyền).

## 6. Hầm

- Chiếm một ô bất kỳ trong bãi, chắn đường như xe.
- Quay về 1 trong 4 hướng; trên hầm có mũi tên chỉ hướng và số xe còn bên trong.
- Dữ liệu màn ghi hướng và danh sách màu các xe bên trong (theo thứ tự ra).
- Ô ngay trước miệng hầm trống thì hầm nhả ngay 1 xe vào ô đó, số giảm 1. Áp dụng cả lúc vào màn: ô đó trống sẵn thì hầm nhả luôn 1 xe trước lượt đầu.
- Hết xe (số 0): hầm vẫn nằm đó và vẫn chắn đường.
- Ràng buộc thiết kế: ô trước miệng hầm phải thuộc bãi, và khi dọn hết các vật cản thì ô đó phải thông được ra lối ra.
- Ràng buộc thiết kế: hai hầm không được chung một ô trước miệng, để thứ tự nhả xe luôn rõ ràng.
- Game gốc còn có "thang máy"; bản này gộp chung vào hầm vì luật giống nhau.

## 7. Chưa làm (đã thiết kế, chưa có trong game)

Các mục dưới đây đã chốt luật nhưng **chưa dựng**; bản APK hiện tại không có. Con số đã nằm sẵn trong `GameConfig`.

- **Mạng**: tối đa 5. Thua mất 1. Hồi 1 mạng mỗi 1 phút. Hết mạng thì không vào màn được, hiện đồng hồ chờ.
- **Xu**: bắt đầu 100. Thắng +50, thua +20.
- **Lưu tiến độ**: xu, mạng và các màn đã qua được lưu giữa các lần mở game; màn chưa qua thì khóa.
- **Bảng Debug**, mở bằng nút **Debug** ở menu:

  | Nhóm | Nút |
  |---|---|
  | Tài nguyên | +1000 xu · Hồi đầy mạng · Bật/tắt mạng vô hạn |
  | Màn chơi | Nhảy tới màn bất kỳ (kể cả chưa mở) · Thắng ngay · Thua ngay |
  | Dữ liệu | Xóa toàn bộ tiến độ đã lưu |

## Chưa chốt

- **Booster** (Undo, Shuffle, Super Undo, Magnet): dựng cái nào, bao nhiêu lượt, có mua bằng xu không. Quyết khi bàn 5 màn và độ khó.

## Tạm hoãn

- **Thêm chỗ**: khi khay đầy, 150 xu đổi 1 ô khay thêm và chơi tiếp; mỗi màn mua tối đa 1 lần. Chưa làm; khi làm lại thì sửa mục 4.

## Làm sau nếu còn thời gian

- Xáo màu xe mỗi lần chơi lại một màn (như game gốc).
