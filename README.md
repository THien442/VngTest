# Car Match – Traffic Puzzle (bản dựng lại cơ chế)

Bài về nhà Builder. Unity 6000.0.37f1, nộp APK. Project Unity nằm trong `CarPuzzle/`.


## 1. Chọn game nào, vì sao
Game: Car Match (Traffic Puzzle).

Tôi chọn game này vì hai lý do:
1. Khi làm bài test, tôi từng gặp một game có thuật toán tương tự nên đã quen hướng giải, và đây cũng là game đầu tiên tôi chơi thử trong 3 game của đề.
2. Thời hạn là 72 giờ, nên tôi chốt sớm để có nhiều thời gian tìm hiểu và thực hiện nhất.

## 2. Đã làm / chưa làm
**Đã làm**
1. Cơ chế chơi: luật, hộp, hầm, thắng/thua, nút chơi lại, menu, âm thanh.
2. Điều khiển: chạm là xe chạy ngay, xe kẹt rung và có tiếng báo.
3. Dữ liệu màn: 6 màn là file dữ liệu, thêm màn không sửa code.
4. Công cụ trong Unity Editor: vẽ bãi, giải thử, đo bằng bot, tô màu.
5. Cấu trúc code: lõi luật (Core) là C# thuần, không phụ thuộc Unity.
6. Tài liệu.

**Chưa làm**
1. Giới hạn tạm thời: màn tối đa 128 xe. Solver (kiểm tra màn có thắng được không) dừng sau 1 triệu trạng thái. Nếu nới giới hạn quá cao, Solver có thể chạy rất lâu hoặc không kết luận được, và bot đo tỉ lệ thắng cũng chậm theo số xe.
2. Độ khó: tỉ lệ thắng chỉ đo bằng bot, chưa có người thật kiểm tra.
3. Đồ họa: 2D khối màu, chưa có model 3D và VFX.
4. Tiến trình người chơi: xu, mạng, lưu tiến độ, booster, bảng Debug (đã thiết kế, chưa làm).

## 3. Màn 5 khó hơn màn 1 ở đâu, tăng độ khó bằng cách nào

**Màn 5 khó hơn màn 1 ở chỗ:**
1. Nhiều màu hơn: 6 màu so với 2 màu, nên khó gom đủ bộ 3 trước khi khay đầy.
2. Có vật che màu: hộp "?" và hầm giấu màu xe, không nhìn trước được nên phải chọn xe sao cho khay không đầy.
3. Nhiều xe hơn: 27 xe so với 6 xe.
4. Kết quả đo: bot thắng màn 1 là 100%, màn 5 là 62%; bot chọn bừa thắng màn 5 chỉ 0,3%.

**Tăng độ khó bằng cách:**
1. Mỗi màn thêm dần một yếu tố: số màu (2 → 6), tường chắn đường, hộp "?", hầm.
2. Độ khó nằm trong dữ liệu màn, không nằm trong code: đổi hình bãi, số màu, hộp, hầm là đổi độ khó.
3. Đo bằng số: bot chơi mỗi màn 1000 ván, Solver kiểm tra màn có thắng được không, công cụ tô màu chọn cách tô cho tỉ lệ thắng gần mục tiêu của màn.

| Màn | Số xe | Số màu | Thêm điều gì | % thắng bot |
|---|---|---|---|---|
| 1 | 6 | 2 | chạm xe, bộ 3 | 100% |
| 2 | 24 | 3 | nhiều xe, tường | 100% |
| 3 | 15 | 4 | hộp "?" | 89,7% |
| 4 | 21 | 5 | dải tường | 85,1% |
| 5 | 27 | 6 | hộp "?" + 1 hầm | 62,0% |
| 6 | 51 | 6 | hộp "?" + 3 hầm (màn thêm) | 30,0% |

## 4. Thêm một tuần, làm gì trước tiên
Nới giới hạn của Solver và công cụ đo: màn tối đa 128 xe, Solver dừng sau 1 triệu trạng thái. Hiện giữ giới hạn vì nếu nới quá cao, Solver có thể chạy rất lâu hoặc không kết luận được, và bot đo tỉ lệ thắng cũng chậm theo số xe. Hướng làm: đo thời gian chạy theo số xe, rồi tối ưu phần chậm nhất.

## Thư mục
- `CarPuzzle/`: project Unity (`Assets/Scripts`: Core, Data, View, Tools; `Assets/Tests`: kiểm thử).
- `docs/`: toàn bộ tài liệu.
  - [LUAT_CHOI.md](docs/LUAT_CHOI.md): luật và con số. [DU_LIEU_MAN.md](docs/DU_LIEU_MAN.md): định dạng màn, độ khó. [THIET_KE_CODE.md](docs/THIET_KE_CODE.md): lớp, cấu trúc dữ liệu, giải thuật. [GLOSSARY.md](docs/GLOSSARY.md): thuật ngữ.
  - [HUONG_DAN_TOOL.html](docs/HUONG_DAN_TOOL.html): cách dùng công cụ kiểm màn.
  - `ban_do/`: nhật ký quyết định (lý do, ngày chốt, phương án đã loại).
  - `video/`: video minh hoạ cấu trúc, giải thuật, cách tạo màn.
