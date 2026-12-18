# Nhật ký dùng AI

| # | Việc | Công cụ | AI làm gì | Tôi phải sửa gì |
|---|---|---|---|---|
| 1 | Chốt luật chơi | Claude Code + computer use | Chơi thử game gốc, chụp ảnh và quay video làm bằng chứng, viết file luật | AI kết luận hầm chỉ nằm trên viền bãi và không chắn đường. Tôi chỉ ra hầm nằm được trong bãi, có chắn đường, và miệng hầm phải hướng ra chỗ đi được |
| 2 | Kiểm soát độ khó | Claude Code | Đưa ra 5 yếu tố độ khó và cách xếp màu bằng tay | Cách này chưa giúp tôi kiểm soát được độ khó. Tôi đưa dự án cũ Blossom Mania để so sánh, rồi chốt: tôi vẽ bãi và chọn số màu, máy tô màu và đo |
| 3 | Chọn cấu trúc dữ liệu | Claude Code | Đề xuất cấu trúc cho từng đối tượng, kèm lý do | AI tự ghi "tối đa 64 xe" và "màn 5 có 36–54 xe" như đã chốt, tôi bắt bỏ. Tôi yêu cầu viết lại lý do theo đặc tính kỹ thuật, ví dụ Queue là vào trước ra trước |
| 4 | Chọn class hay struct | Claude Code + agent phụ | Giải thích vì sao `Car` là class | Tôi chỉ hỏi lý do, AI lại gắn nhãn cho mọi kiểu và đẩy tôi chốt thêm 3 kiểu. Tôi cho agent khác đánh giá độc lập, nó tìm ra lý do sai, rồi tôi cho hoàn tác hết |
| 5 | Tài liệu khớp với code | Claude Code | Viết lại tài liệu cấu trúc dữ liệu theo code | Tài liệu ghi `path` như một trường của `ExitPathFinder`, tôi tìm trong code không thấy (thật ra là giá trị trả về của hàm). Tôi yêu cầu soát cả file, sửa thêm các chỗ sai khác |
| 6 | Tự động tô màu | Claude Code | Viết `ColorAssigner`: thử 200 cách tô, chọn theo đỉnh khay và tỉ lệ thắng | Tôi nghi ngờ đỉnh khay thấp chưa chắc là dễ, đo lại thì đúng vậy. Tôi chốt chọn theo tỉ lệ thắng, màn 5 từ 31,2% lên 40,5% (mục tiêu 40%) |
| 7 | Công cụ thiết kế màn | Claude Code + Coplay MCP | Làm công cụ vẽ bãi, đo độ khó và xếp thứ tự màn | Công cụ ghi thẳng vào file màn, tôi bấm nhầm một nút là cả thang bị tô lại. Tôi yêu cầu chỉ lưu khi bấm Save, có backup, gom còn 3 cửa sổ, vẽ đường và tường khác nhau rõ hơn |
| 8 | Đánh giá giải thuật | Codex + Claude Code | Codex tìm ra màn có thể bị kẹt và Solver chạm trần 1 triệu trạng thái; Claude chạy lại để kiểm chứng và sửa | Tôi hỏi lại có cần đo khay tối thiểu không, hóa ra không cần nên bỏ. Gỡ luật "hết nước đi thì thua" do AI tự thêm, trái với điều tôi đã chốt |
| 9 | Cảm giác điều khiển | Claude Code + Coplay MCP | Viết script tự bấm để đo độ trễ, sửa cho xe chạy ngay khi chạm | AI đo thấy ổn nhưng tôi chơi vẫn thấy khựng. AI tìm lại ra 5 nguyên nhân (vùng chạm nhỏ, nhận chạm lúc nhấc tay, xe phanh ở lối ra…) và tôi cho sửa cả 5 |
| 10 | Làm lại giao diện | Codex + Claude Code + Coplay MCP | Vẽ ảnh concept, tạo hình ảnh, thay vào game, thử trên nhiều tỉ lệ màn hình | Menu ban đầu rối, tôi yêu cầu đơn giản hơn, đổi "Levels" thành "Home". Tôi phát hiện xe to nhỏ khác nhau giữa các màn, yêu cầu sửa về cùng một cỡ |
