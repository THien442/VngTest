# Nhật ký quyết định: Dữ liệu màn và độ khó

Chỉ ghi **vì sao, ngày nào, đã loại gì**. Nội dung hiện hành chỉ nằm ở [DU_LIEU_MAN.md](../DU_LIEU_MAN.md); không chép lại con số ở đây.

## Quyết định

| Ngày | Quyết định (→ DU_LIEU_MAN) | Lý do | Đã loại |
|---|---|---|---|
| 16/12 | Lưu bằng ScriptableObject (§1) | Sửa trong Inspector; công cụ kiểm màn chạy trong Editor | JSON riêng (không sửa trong Inspector) |
| 16/12 | Người vẽ bãi, máy tô màu, đo, xếp vào màn (§2) | Học Blossom-Mania (github.com/THien442/Blossom-Mania): đặt núm → máy xếp → giải thử → đo → ghim. Không có máy đo thì chỉnh bãi là đoán | Người tô màu bằng tay |
| 16/12 | Ba con số đo: số màu, đỉnh khay, tỉ lệ thắng bot (§3) | Đỉnh khay chỉ đo chỗ hẹp nhất; cần thêm tỉ lệ thắng để phân biệt màn cùng đỉnh | Chỉ dùng số nước đi (như Blossom) |
| 16/12 | Bot sàng lọc, người chơi thử kiểm chứng (§3) | Bot đo được hàng trăm cách tô mỗi bãi; người chỉ chơi 5 màn, ít ván, số dao động và người học sau mỗi lần | Chỉ dùng người |
| 16/12 | Cột tỉ lệ thắng theo Greedy + ε 30%, màn 1 = 100% (§4) | Giả lập người mới; bot chọn bừa chỉ làm mốc | |
| 17/12 | Thay Greedy + ε bằng bot trộn theo từng lượt: 70% G1, 20% G2, 10% chọn bừa; gần đầy = còn ≤ 3 ô (§3) | Giống người thật lúc khôn lúc ẩu ngay trong một ván; G1 một mình quá khôn, G2 một mình quá ẩu | Greedy + ε một tham số; trộn theo từng ván; hai mức ε 10% / 30% |
| 17/12 | Test thang chỉ kiểm màn 1 = 100% và tỉ lệ thắng không tăng; không bắt khớp % mục tiêu | Mục tiêu % là số đoán, chưa có C1 để chỉnh màn | Bắt khớp ±10 điểm |
| 17/12 | Thống nhất định nghĩa đỉnh khay (GLOSSARY) | Trước đó 3 tài liệu ghi 3 định nghĩa, một bản lệch 1. Thang 3/4/5/5/6 được đặt theo định nghĩa "số ô ít nhất", nên giữ nguyên thang | "Số xe nằm lại + 1 ô" |
| 18/12 | §4 đổi từ "số đoán ban đầu" sang thang thật (6 màn, mục tiêu và số đo) | Bảng cũ (3/4/4/5/6 màu; 100/85/70/55/40%) lệch với `LevelLadder` sau khi vẽ và tô màn thật | Giữ bảng đoán |
| 16/12 | Vẽ lưới bằng ký tự (§1) | Nhìn chuỗi là thấy hình bãi | Lưới bấm-để-vẽ (để sau) |
| 17/12 | `TunnelData[]` ghép theo tọa độ (§1) | Ghép theo thứ tự đọc thì thêm/xóa một hầm làm lệch màu mà không báo lỗi. Mảng vì số hầm cố định, chỉ đọc; Unity không lưu Dictionary/Queue/Stack | `List<string>` theo thứ tự đọc; danh sách số xe riêng |
| 16/12 | Một file Thang màn trong `Resources` (§1) | Thêm màn không sửa code; giống `LevelDesignTable` của Blossom. Khác Blossom: bãi vẽ tay nên thang phải trỏ tới file bãi | Mỗi màn một file tìm theo tên |
| 16/12 | Một file Cấu hình game (§1) | Công cụ giải thử đọc số ô khay từ đây | Số cứng trong code |

## Ghi chú từ người dùng

- Xe lấy được thì game đã báo bằng mắt mở. Cái khó là đoán trước lấy xe này sẽ mở ra xe nào, và giữ khay không đầy.
