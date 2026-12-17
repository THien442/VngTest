# Dữ liệu màn và độ khó

**Nguồn sự thật duy nhất** cho: định dạng file màn, thang màn, cách đo và kiểm soát độ khó.
Luật và con số game: [LUAT_CHOI.md](LUAT_CHOI.md). Lớp, cấu trúc dữ liệu, giải thuật: [THIET_KE_CODE.md](THIET_KE_CODE.md). Thuật ngữ (đỉnh khay…): [GLOSSARY.md](GLOSSARY.md).
Vì sao chọn, đã loại gì, ngày chốt: [ban_do/DU_LIEU_MAN_MAP.md](ban_do/DU_LIEU_MAN_MAP.md).

## 1. Định dạng file màn

- Lưu bằng **ScriptableObject**; sửa trong Inspector. Công cụ kiểm màn chạy trong Unity Editor.
- **`LevelData`** (một bãi):
  - `string[] grid`: mỗi chuỗi là một hàng, người vẽ.

    | Ký tự | Nghĩa |
    |---|---|
    | `.` | Đường trống |
    | `C` | Có xe (chưa có màu) |
    | `?` | Hộp "?" |
    | `#` | Ngoài bãi / tường |
    | `^ v < >` | Hầm, ký tự chỉ hướng miệng |

  - `string[] colors`: lưới cùng kích thước, máy ghi màu (`R G B Y…`) cho ô xe và ô hộp; người không sửa tay.
  - `TunnelData[] tunnels`: mỗi hầm một phần tử `{ int row, col; string colors }`, ghép với ô hầm theo **tọa độ**. Ký tự đầu = xe ra trước; độ dài = số xe. Người tạo mục và đặt độ dài, máy tô màu.
  - Chỉ đọc. Mỗi lần vào màn, `BoardParser` dựng ván mới (xe, hầm có id) từ dữ liệu này.
- **`LevelLadder`** (thang màn): danh sách có thứ tự, ô 1 = màn 1; mỗi ô ghi mục tiêu (§3) và trỏ tới một `LevelData`. Đặt trong `Resources`, nạp bằng `Resources.Load` lúc khởi động. Thêm màn 6 = vẽ bãi + thêm ô + chạy công cụ, không sửa code.
- **`GameConfig`**: chứa các con số game; **giá trị** do [LUAT_CHOI.md](LUAT_CHOI.md) quy định. Công cụ giải thử đọc số ô khay từ đây.
- **Vẽ bãi bằng cửa sổ `CarMatch/Level Design/2 Level Painter`** **[17/12]**: chọn bút (Đường, Xe, Hộp ?, Tường, Hầm 4 hướng + số xe), kéo chuột trái để tô, chuột phải để xóa thành đường, Ctrl+Z hoàn tác. Cửa sổ báo lỗi B1 ngay (viền đỏ trên ô lỗi, tổng xe chia hết cho 3), có nút đổi kích thước (tối đa 12×12), lật ngang, tạo màn mới, thêm vào cuối thang và nút mở Difficulty Tuner. Painter chỉ lo hình bãi; tô màu và đo nằm ở Difficulty Tuner.
- **Bộ công cụ gom thành 3 cửa sổ theo thứ tự làm việc** **[chốt 17/12]**: `1 Ladder` (bảng cả thang: thứ tự, mục tiêu, đo thật, báo lỗi đường độ khó; đổi thứ tự, thêm/bỏ màn), `2 Level Painter` (vẽ hình bãi, kiểm B1), `3 Difficulty Tuner` (tô màu và đo % thắng cho một màn, chọn số seed và số ván). Bỏ menu `Color Levels` (tô lại cả thang dễ ghi đè seed đã chọn tay) và menu `Check Levels` (thay bằng nút Measure all của Ladder).
  - Sửa hình bãi thì **xóa màu cũ** (hầm giữ số xe, màu thành `-`), vì màu cũ không còn khớp. Phải tô lại bằng C1 trước khi chơi.
  - Vẫn sửa được bằng cách gõ tay trong Inspector như trước.

## 2. Ai làm gì

| Việc | Ai |
|---|---|
| Vẽ bãi: tường, đường, ô có xe (chưa màu), hộp "?", hầm (hướng, số xe) | Người |
| Số xe | Tự ra từ số ô xe (cả hộp, hầm); máy kiểm bội số 3 |
| Số màu của màn, thang mục tiêu 5 màn | Người |
| Tô màu, giải thử, đo, ghim cách tô trúng mục tiêu | Máy |
| Xếp bãi nào vào màn mấy | Máy |
| Chơi thử, chỉnh con số mục tiêu; được chọn seed khác seed máy chọn trong cửa sổ **Difficulty Tuner** (không tô từng ô bằng tay) **[chốt 17/12]** | Người |

## 3. Đo độ khó

Ba con số, ưu tiên theo thứ tự:
1. **Số màu**: phân bậc thô.
2. **Đỉnh khay** (định nghĩa: [GLOSSARY.md](GLOSSARY.md)): mức thấp nhất trên mọi thứ tự lấy xe. Màn hợp lệ khi đỉnh ≤ số ô khay. Tính bằng giải thuật E1 ([THIET_KE_CODE.md §4](THIET_KE_CODE.md)). **Chỉ đo, không đặt mục tiêu [chốt 17/12]**: đỉnh khay nói về người chơi hoàn hảo; đo 200 seed thấy đỉnh thấp hơn vẫn có thể khó hơn (màn 3: seed đỉnh 4 thắng 36%, seed đỉnh 5 thắng 99,6%).
   Ví dụ một thứ tự lấy xe:

   | Lượt | Lấy | Lúc xe vừa vào | Sau khi xóa bộ 3 |
   |---|---|---|---|
   | 1 | Đỏ | 1 | 1 |
   | 2 | Xanh | 2 | 2 |
   | 3 | Đỏ | 3 | 3 |
   | 4 | Đỏ | **4** ← đỉnh của thứ tự này | 1 |
   | 5 | Xanh | 2 | 2 |
   | 6 | Xanh | 3 | 0 |

3. **Tỉ lệ thắng của bot trộn 70/20/10** **[chốt 17/12]**: con số mục tiêu chính để chọn cách tô (đỉnh khay chỉ đo chỗ hẹp nhất, không đo việc tìm ra thứ tự đúng khó hay dễ). Tính bằng E2.
   - Bot dùng chung lõi luật, khay 7 ô, 1000 ván mỗi màn, ván thứ i dùng seed = seed gốc + i. Bot chỉ thấy màu xe có mắt (không nhìn trước hộp, hầm).
   - Mỗi xe có mắt thuộc 1 loại theo số xe cùng màu đang trong khay: **chốt bộ 3** (đang có 2), **thành đôi** (đang có 1), **màu mới** (đang có 0).
   - **Mỗi lượt** bot tung xúc xắc chọn cách đi:
     - **70% G1**: chốt bộ 3 > thành đôi > màu mới.
     - **20% G2**: chốt bộ 3 trước; thành đôi và màu mới ngang nhau, trừ khi khay **gần đầy** (còn ≤ 3 ô trống) thì thành đôi > màu mới.
     - **10% chọn bừa**: bốc đều một xe trong mọi xe có mắt.
     - Bằng hạng thì bốc ngẫu nhiên. Hết xe có mắt mà khay chưa đầy (màn lỗi theo B1) thì tính thua.
   - Bot **Random** (100% chọn bừa) chạy kèm làm mốc.
   - **Người chơi thử kiểm chứng**: 3–5 người chơi 5 màn theo thứ tự, ghi số lần thử đến khi thắng và cảm nhận dễ / vừa / khó. Thứ tự khó dễ khác bot thì chỉnh tỉ lệ trộn hoặc mục tiêu rồi chạy lại. Cần đúng thứ tự, không cần khớp %.
   - Kiểm bộ đo bằng EditMode test trên bãi nhỏ tính tay được: tất cả lấy được → 100%; bắt buộc đầy khay → 0%; cùng seed → cùng kết quả.

## 4. Thang mục tiêu 5 màn

Số đoán ban đầu, chỉnh sau khi chơi thử. Tỉ lệ thắng tính trên mỗi lần thử (~40% ≈ 2–3 lần mới qua).

| Màn | Số màu | Tỉ lệ thắng (bot trộn 70/20/10) |
|---|---|---|
| 1 | 3 | 100% |
| 2 | 4 | ~85% |
| 3 | 4 | ~70% |
| 4 | 5 | ~55% |
| 5 | 6 | ~40% |

Đỉnh khay không có mục tiêu, chỉ cần ≤ 7 (thắng được) **[chốt 17/12]**.

Luật kiểm thang: số màu không giảm, tỉ lệ thắng không tăng.

## 5. Quy trình làm 5 màn

1. Người vẽ 8–10 bãi, không gán trước màn nào.
2. Máy tô thử nhiều lần mỗi bãi, báo khoảng độ khó bãi đạt được (tỉ lệ thắng thấp nhất – cao nhất).
3. Máy xếp bãi vào 5 ô mục tiêu, ghim cách tô. Ô không có bãi phù hợp thì máy báo nên vẽ bãi kiểu gì.
4. Máy kiểm cả thang (§4).
5. Người chơi thử; màn lệch thì sửa con số mục tiêu.

## 6. Hình bãi ảnh hưởng độ khó

| Hình bãi | Hệ quả | Mức |
|---|---|---|
| Rộng, nhiều cột, lối ra rộng | Nhiều xe có mắt cùng lúc, nhiều lựa chọn để né | Dễ |
| Hẹp, cột sâu, lối ra hẹp | 1–2 xe có mắt mỗi lượt, gần như bị ép thứ tự | Khó |
| Có hộp "?" | Không thấy trước màu, phải tính rủi ro | Khó hơn |
| Có hầm | Xe xuất hiện thêm theo thứ tự cố định, kéo dài màn | Khó hơn |

Không bãi nào đạt mục tiêu thì lỗi ở hình bãi, không ở cách tô.

## 7. Chưa chốt

- Giới hạn số xe mỗi màn: [THIET_KE_CODE.md §5](THIET_KE_CODE.md).
- Booster: [LUAT_CHOI.md — Chưa chốt](LUAT_CHOI.md).
