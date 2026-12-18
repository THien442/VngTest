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
| 17/12 | V4.1 | Thứ tự một lượt `Pick`: 8 bước (§3 GameSession, §4 A4) | Hộp, hầm, khay đổi chỗ tách rời và không tạo thêm lần lấy xe → kết quả không đổi theo thứ tự; cố định để sự kiện và test dễ đoán. Luật hộp/hầm: [LUAT_CHOI_MAP](LUAT_CHOI_MAP.md) | Thứ tự tùy ý; lặp đến khi bãi ổn định (thừa, không có dây chuyền) | |
| 17/12 | V4.2 | B1 kiểm cấu trúc, chỉ ra ô lỗi (§4.1) | Solver chỉ trả lời thắng/thua, không nói sai ở ô nào; B1 dùng lại BFS của A1 nên thêm ít code. Bắt thêm: xe bị hầm/tường nhốt, hộp không có xe kề | Để Solver bắt mọi lỗi | |
| 17/12 | V4.3 | B1 gặp lỗi: Editor liệt kê hết và chặn tô màu; game ghi log, về màn chọn màn (§4.1) | Một hàm dùng cho cả hai nơi; 5 màn đã kiểm trong Editor nên lỗi trong game chỉ để phòng xa | Dừng ở lỗi đầu tiên; game cố chơi tiếp màn lỗi | |
| 17/12 | V4.4 | C1: 200 lần tô/bãi, đo đỉnh trước, chỉ đo tỉ lệ thắng cho lần đúng đỉnh, giữ lần gần mục tiêu nhất (§4.2) | Đo đỉnh nhanh, bot 1000 ván chậm: lọc trước cho đỡ tốn. Seed nhỏ hơn khi hòa để kết quả lặp lại được | Đo cả hai cho mọi lần tô; giữ lần đầu tiên trúng | |
| 17/12 | V5.1 | `BoardParser` (và `TunnelData`) vào Lõi luật, nhận chuỗi thuần; `GameSession` không giữ `LevelData` (§2, §3) | Code Editor không có trong APK, mà game cần dựng ván lúc vào màn; giữ Lõi luật C# thuần để test và Solver chạy không cần Unity | `BoardParser` ở Công cụ Editor; Lõi luật dùng thẳng `LevelData`; thêm lớp trung gian `LevelSpec` (chép trùng) | |
| 17/12 | V5.2 | Mỗi `GameSession` giữ `ExitPathFinder` riêng; `Clone()` chép `dist` (§3) | Dùng chung thì ván này ghi đè `dist` của ván kia, đọc sai xe có mắt mà không báo lỗi; chép ~70 số rẻ | Dùng chung một máy và luôn tính lại trước khi hỏi (thừa, quên một chỗ là sai) | |
| 17/12 | V5.3 | `SessionController` điều phối một màn: chạm → `Pick` → sự kiện → phần hình; thắng/thua → `PlayerProgress` (§2) | Tách phần vẽ khỏi xu, mạng, chuyển màn; dễ sửa, dễ test. Tên đi cặp với `GameSession` | Để `BoardView` tự làm hết; tên `LevelController` (lẫn với `LevelData`), `GameController` (quá rộng) | |
| 17/12 | V5.4 | Assembly và chiều phụ thuộc (§1) | Lõi luật ở đáy để test và Solver chạy một mình; viết nhầm chiều thì Unity báo lỗi | Chuỗi thẳng Lõi → Tiến trình → Dữ liệu → Hiển thị (tạo phụ thuộc không cần) | |
| 18/12 | — | Ghi đúng phần đã dựng: 4 assembly, danh sách lớp Hiển thị và Công cụ, cách kiểm thử; Tiến trình và Debug ghi "chưa làm" (§1, §2, §5) | Tài liệu cũ mô tả `PlayerProgress`, Home, Debug như đã có | | |
| 18/12 | — | Xe chạy ngay khi chạm, chỉ bước vào khay xếp hàng (§2) | Đo bằng script bấm tự động trong Play mode: bản cũ xếp hàng cả lượt, bấm 10 lần/giây thì xe thứ 10 đứng chờ 2 giây, bấm 2,5 lần/giây vẫn trễ tới 1,7 giây. Bản mới: mọi lần chạm ~16 ms (1 khung hình), khay luôn khớp lõi | Giữ hàng đợi cả lượt, chỉ tăng tốc diễn | |
| 18/12 | — | Cảm giác tay: nhận chạm lúc ấn xuống, vùng bấm phủ kín ô, xe chạy đều, không dừng ở lối ra, xe trong khay không bị chạy lại từ đầu (§2) | Người dùng chơi thử thấy khựng và bấm trượt. Đọc code: vùng nhận chạm chỉ là thân xe (~62% diện tích ô); nhận lúc nhấc tay; xe dừng hẳn ở lối ra rồi tăng tốc lại; mỗi lần khay đổi, mọi xe chạy lại từ vận tốc 0; mỗi ô rẽ mất phần thời gian dư | Chỉ tăng tốc độ diễn | |
| 18/12 | — | Menu chọn màn là danh sách cuộn (`ScrollRect`) (§2) | Nút xếp cứng theo tọa độ: từ màn 8 tràn khỏi màn hình 16:9 | Thu nhỏ nút theo số màn | |
| 17/12 | — | Sắp xếp tài liệu 3 tầng: nguồn sự thật / nhật ký / trang giải thích | Một điều chỉ ghi một chỗ; trước đó đỉnh khay có 3 định nghĩa ở 3 file | Giữ nhiều trang tổng quan trùng nhau | |

Phản biện đã dùng: Codex về ExitPathFinder và toàn bộ cấu trúc (17/12); agent Claude phản biện lại Codex (17/12) → phát hiện 3 định nghĩa đỉnh khay, 2 thuật toán Solver, kích thước `dist`.

Video tổng quan một lần chạm xe: `12_mot_lan_cham_xe.mp4`.

## Còn mở

Xem [THIET_KE_CODE.md §5](../THIET_KE_CODE.md).
