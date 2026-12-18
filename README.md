# Car Match – Traffic Puzzle (bản dựng lại cơ chế)

Bài về nhà Builder. Unity 6000.0.37f1, nộp APK. Project Unity nằm trong `CarPuzzle/`.

**Cách chơi:** chạm xe có mắt để xe chạy ra lối ra (cạnh dưới) và vào khay 7 ô. Đủ 3 xe cùng màu thì biến mất. Hết xe là thắng, khay đầy 7 xe mà không có bộ 3 là thua. Có hộp "?" che xe và hầm nhả xe. Luật đầy đủ: [LUAT_CHOI.md](LUAT_CHOI.md).

## 1. Vì sao chọn game này
Cơ chế gọn (chạm, chọn xe, khay) nhưng độ khó đến từ dữ liệu màn, nên đo và chỉnh được bằng công cụ. Việc đó khớp yêu cầu "độ khó tăng hợp lý" và "dữ liệu màn tách khỏi code".

## 2. Đã làm / chưa làm
**Đã làm**
- Luật chơi, thắng/thua, nút chơi lại, menu chọn màn cuộn được, âm thanh, xe rung khi bị kẹt.
- 6 màn, mỗi màn là một file dữ liệu. Thêm màn mới không cần sửa code.
- Lõi luật là C# thuần, có 132 test EditMode.
- Công cụ trong Unity Editor: giải thử (có thắng được không), đo tỉ lệ thắng bằng bot, tự tô màu cho đúng độ khó (3 cửa sổ: Ladder, Level Painter, Difficulty Tuner).

**Chưa làm**
- Xu, mạng, lưu tiến độ, bảng Debug, booster (đã thiết kế, xem LUAT_CHOI.md §7).
- Chưa chơi thử trên điện thoại thật, mới chơi trong Unity. Con số tỉ lệ thắng là của bot, người chơi thật chưa kiểm.

## 3. Màn 5 khó hơn màn 1 ở đâu
| Màn | Số xe | Số màu | Thêm điều gì | % thắng bot |
|---|---|---|---|---|
| 1 | 6 | 2 | chạm xe, bộ 3 | 100% |
| 2 | 24 | 3 | nhiều xe, tường | 100% |
| 3 | 15 | 4 | hộp "?" | 89,7% |
| 4 | 21 | 5 | dải tường | 85,1% |
| 5 | 27 | 6 | hầm | 62,0% |
| 6 | 51 | 6 | 3 hầm (màn thêm) | 30,0% |

Màn 5 có 6 màu và có hầm. Xe trong hộp và hầm không thấy trước màu, nên phải chọn xe sao cho khay không đầy. Bot chọn bừa thắng 0,3%.

## 4. Thêm một tuần sẽ làm gì
1. Chơi thử trên điện thoại, chỉnh cảm giác chạm.
2. Làm xu, mạng, lưu tiến độ.
3. Cho người thật chơi để kiểm lại thang độ khó.
4. Làm booster và bảng Debug.

## Thư mục
- `CarPuzzle/`: project Unity (`Assets/Scripts`: Core, Data, View, Tools).
- [LUAT_CHOI.md](LUAT_CHOI.md): luật và con số. [DU_LIEU_MAN.md](DU_LIEU_MAN.md): định dạng màn, độ khó. [THIET_KE_CODE.md](THIET_KE_CODE.md): lớp, cấu trúc dữ liệu, giải thuật. [GLOSSARY.md](GLOSSARY.md): thuật ngữ.
- [HUONG_DAN_TOOL.html](HUONG_DAN_TOOL.html): cách dùng công cụ kiểm màn.
- `ban_do/`: nhật ký quyết định (lý do, ngày chốt, phương án đã loại).
