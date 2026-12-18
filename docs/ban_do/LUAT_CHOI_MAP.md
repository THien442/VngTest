# Nhật ký quyết định: Luật chơi

Chỉ ghi **vì sao, ngày nào, bằng chứng, đã loại gì**. Nội dung luật hiện hành chỉ nằm ở [LUAT_CHOI.md](../LUAT_CHOI.md); không chép lại con số ở đây.

Nguồn: video gốc (ghi chép thô `bang_chung/bang_luat_choi_tu_video.md`) + chơi thử game gốc màn 5 ngày 16/12 (ảnh trong `bang_chung/`). Quyết định từng điểm cùng người dùng.

## Quyết định

| Ngày | Quyết định (→ LUAT_CHOI) | Lý do / bằng chứng | Đã loại |
|---|---|---|---|
| 16/12 | Chọn xe cần đường thông ra lối ra (§2) | Kiểm trong game: ô trống chỉ sinh ra khi lấy xe, nên khi chơi bình thường luôn thông; ô trống bị vây chỉ do người thiết kế đặt hoặc hầm nhả | "Xe có cạnh trống" |
| 17/12 | Lối ra = hàng ô trống ảo dưới hàng cuối (§1) | Màn 5 game gốc: xe đáy bị vây trong bãi vẫn có mắt. Video `video_cau_truc/8_diem1_xe_sat_duong_lon.mp4` | Chỉ xét ô trống trong bãi |
| 16/12 | Xếp khay: chèn sau xe cùng màu (§3) | Ảnh 02: R G + đỏ → R R G; Y B B R R + vàng → Y Y B B R R | |
| 16/12 | Thua khi khay đầy không có bộ 3; xe cuối tạo bộ 3 vẫn xóa (§4) | Ảnh 03–05: "Out of Space!" → "Level Failed" → "Try Again" | |
| 17/12 | Tạm hoãn "Thêm chỗ"; khay đầy thua luôn (§4, Tạm hoãn) | Người dùng: tạm thời không quan tâm mua thêm ô | Mời mua khi khay đầy |
| 16/12 | Cảnh báo ô trống cuối đỏ lên (§3) | Như game gốc | |
| 16/12 | Hầm ở ô bất kỳ, có hướng và số; ràng buộc miệng hầm thông được (§6) | Video màn 6 (ảnh 06), ảnh màn 8 (6 hầm giữa bãi), hầm quay phải | |
| 17/12 | Hai hầm không chung ô trước miệng (§6) | Để Solver suy được trạng thái từ tập xe đã lấy. Video `video_cau_truc/9_diem2_solver.mp4` | |
| 16/12 | Hộp "?" mở khi xe kề được lấy (§5) | Video màn 12 (ảnh 06). Đề xuất, người dùng không phản đối | |
| 17/12 | Điều kiện mở hộp là **việc lấy xe kề**, không phải ô kề trống (§5) | Thẻ hướng dẫn game 2:42 "Collect adjacent car…"; màn 11 (3:04) mỗi hộp mở đúng lúc xe dưới nó bị lấy. Video `bang_chung/10_hop_mo_khi_lay_xe_ke.mp4`. Video không có cảnh phân biệt được hai cách hiểu, chốt theo câu chữ | "Mở khi ô kề trống" |
| 17/12 | Hầm nhả xe cả lúc vào màn nếu ô trước miệng trống (§6) | Đúng câu luật "trống thì nhả ngay", không cần luật riêng | Coi là lỗi dữ liệu màn |
| 16/12 | Tường = ô ngoài bãi lọt giữa bãi (§1) | Video màn 15 (ảnh 08): cùng nền xám, viền kem | Tường là vật cản riêng |
| 16/12 | Thang máy gộp vào hầm (§6) | Luật giống nhau; README ghi chú việc gộp | Hai loại riêng |
| 16/12 | Giữ xu và mạng (§7) | | Bỏ xu, mạng |
| 16/12 | Bảng Debug mở từ Home, có trong APK (nay ở §7) | Đề bài chấm Debug | |
| 18/12 | Xu, mạng, lưu tiến độ và bảng Debug chuyển vào §7 "Chưa làm" | Hết giờ trước hạn nộp; ưu tiên cơ chế chính, 5 màn và công cụ kiểm màn. Tài liệu ghi đúng cái game đang có | Ghi như đã có |
| 18/12 | Ghi rõ bảng thắng/thua, nút Restart, menu chọn màn cuộn được (§4, §4b) | Ghi lại đúng giao diện đã dựng | |
| 16/12 | Màu xe cố định theo dữ liệu màn (§1) | Đơn giản, đo độ khó được | Xáo màu mỗi lần chơi (để sau) |
| 16/12 | Bội số 3; xe hầm ra theo thứ tự dữ liệu; xe kẹt rung + tiếng báo | Bổ sung khi viết LUAT_CHOI | |

## Phát hiện thêm khi chơi (16/12, video `bang_chung/09_booster.mp4`)

- 4 booster hiện từ màn 5, mỗi cái 3 lượt (người dùng xác nhận):
  - **Undo**: xe vừa vào khay quay về đúng ô cũ.
  - **Shuffle**: xáo màu xe còn trong bãi; vị trí và khay giữ nguyên.
  - **Super Undo**: rút xe trong khay ra hàng chờ dưới khay; chạm xe đang chờ thì vào lại khay.
  - **Magnet**: khay có xe thì hút thêm xe cùng màu từ bãi cho đủ bộ 3 và xóa.
- Chơi lại cùng màn: hình bãi giữ nguyên, màu xe khác.

## Còn mở

- Booster: dựng cái nào (xem LUAT_CHOI "Chưa chốt").
