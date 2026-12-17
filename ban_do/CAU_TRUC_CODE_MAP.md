# Nhật ký quyết định: Thiết kế code

Chỉ ghi **vì sao, ngày nào, đã loại gì, video giải thích**. Thiết kế hiện hành chỉ nằm ở [THIET_KE_CODE.md](../THIET_KE_CODE.md).
Video ở `video_cau_truc/`; video trong `video_cau_truc/da_thay/` mô tả phương án đã bỏ.

## Quyết định

| Ngày | Mã | Quyết định (→ THIET_KE_CODE) | Lý do | Đã loại | Video |
|---|---|---|---|---|---|
| 16/12 | V1 | Project ở gốc repo (§1) | Một repo cho code và tài liệu | | |
| 16/12 | V4 | Chia việc CLI / Coplay (§1) | Unity không mở một project hai lần | | |
| 16/12 | V2.1 | Danh sách đối tượng (§2) | Gạch danh từ trong LUAT_CHOI, giữ cái có trạng thái hoặc hành vi riêng. Hộp, hầm là lớp riêng; xe là đối tượng có id để View bám đúng xe | Gộp hộp, hầm vào `Cell` bằng switch | 1_doi_tuong |
| 17/12 | V2.3a | ExitPathFinder: `Queue` + `dist` + `path` (§3) | Chọn ô kề có nước đầu tiên có thể cho đường vòng (8 ô thay vì 2). `dist` thay cả `visited` lẫn `parent`. `path` phải chép vì `Run()` sau đó ghi đè `dist` | `visited` + `parent` (A); BFS lại khi chạm (C) | 2, 3, 4, 7 |
| 17/12 | V2.3a | Đường vào khay = `path` + `slotIndex` (§3 TurnEvent) | Đoạn trên đường lớn không có luật chặn, lõi không cần tính | Lõi tính cả đường vào khay | 8 |
| 17/12 | V2.3b | Khóa Solver = tập xe đã lấy (§3 Solver) | Khay, hộp, hầm đều suy ra từ tập này nếu không có hai hầm chung miệng | Thêm khay, pha, xu vào khóa | 9 |
| 17/12 | V2.3c | `GamePhase` 3 pha + `recordEvents` (§3 GameSession) | Lõi phải tự chặn chạm sai pha (bot, test không có giao diện). Một lõi cho người và bot. Rút từ 4 pha xuống 3 khi tạm hoãn Thêm chỗ | 4 pha có `OfferExtraSlot`; lõi thứ hai cho bot | da_thay/10 |
| 17/12 | V2.3d | `TunnelData[]` (DU_LIEU_MAN §1) | Xem nhật ký dữ liệu màn | | |
| 17/12 | V2.3e | Hầm: `Car[]` + con trỏ (§3 Tunnel) | Thứ tự xe cố định, chỉ tiến độ đổi; Clone rẻ | `Queue<Car>` (Clone phải chép từng xe); `Stack` (sai thứ tự) | |
| 17/12 | V2.3f | Tray bỏ mảng đếm màu (§3 Tray) | Khay ≤ 8 xe, một vòng quét đủ; một nguồn dữ liệu thì không lệch | `int[] countByColor` | |
| 17/12 | V2.3g | Solver: thử k = 3..7, dừng khi thắng, `HashSet` (§3, §4 D1/E1) | Mỗi lần chạy dừng sớm hoặc bị khay nhỏ cắt nhánh; chỉ cần có/không | Giải một lần với `Dictionary<ulong,int>` (phải duyệt hết trạng thái) | |
| 17/12 | V2.3h | `dist` = `int[rows+1, cols]` (§3) | Hàng ô canh cho lối ra: một luật cho mọi xe | `int[rows, cols]` + if riêng cho hàng cuối | 11 |
| 17/12 | V2.3i | Clone: dùng chung cái không đổi (§3) | Bỏ bước "tạo hầm/hộp mới rồi trỏ lại" dễ quên. Phản biện độc lập: agent Claude và Codex cùng kết luận "sửa nhỏ" | Chép sâu cả Car (thừa); hoàn tác make/unmake (dễ sai khi hạn gần) | 13 |
| 17/12 | — | Sắp xếp tài liệu 3 tầng: nguồn sự thật / nhật ký / trang giải thích | Một điều chỉ ghi một chỗ; trước đó đỉnh khay có 3 định nghĩa ở 3 file | Giữ nhiều trang tổng quan trùng nhau | |

Phản biện đã dùng: Codex về ExitPathFinder và toàn bộ cấu trúc (17/12); agent Claude phản biện lại Codex (17/12) → phát hiện 3 định nghĩa đỉnh khay, 2 thuật toán Solver, kích thước `dist`.

Video tổng quan một lần chạm xe: `12_mot_lan_cham_xe.mp4`.

## Còn mở

Xem [THIET_KE_CODE.md §5](../THIET_KE_CODE.md).
