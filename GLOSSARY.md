# Thuật ngữ

**Nguồn sự thật duy nhất** cho nghĩa của thuật ngữ. Luật cụ thể và con số: [LUAT_CHOI.md](LUAT_CHOI.md).

**Bãi**: lưới ô vuông chứa xe; mỗi ô là đường trống, xe, hộp "?", hầm hoặc ngoài bãi.

**Lối ra**: đường lớn dọc cạnh dưới của bãi, nơi xe được chọn chạy ra để vào khay. Coi như một hàng ô đường trống ảo ngay dưới hàng cuối.

**Xe chọn được** (xe **có mắt**): xe kề một ô trống có đường đi (qua các ô trống) tới lối ra, hoặc kề thẳng lối ra.
_Tránh_: "xe có cạnh trống" (thiếu điều kiện thông ra lối ra).

**Khay**: hàng ô chứa xe đã chọn (số ô: LUAT_CHOI §3). Tên lớp: `Tray`.

**Bộ 3**: ba xe cùng màu trong khay; xuất hiện là biến mất ngay.

**Khay đầy**: khay hết ô mà không có bộ 3. Dẫn tới thua.

**Cảnh báo khay**: ô trống cuối cùng của khay đỏ lên khi khay chỉ còn 1 chỗ.

**Ngoài bãi**: ô không thuộc bãi; xe không vào, không đi qua.

**Tường**: các ô ngoài bãi nằm lọt giữa bãi.
_Tránh_: coi tường là một loại vật cản riêng.

**Hầm**: ô chắn đường, quay 1 trong 4 hướng, chứa sẵn một hàng xe; nhả 1 xe khi ô trước miệng trống. Tên lớp: `Tunnel`.

**Hộp "?"**: ô chắn đường che một xe; mở ra khi xe sát bên được lấy đi. Tên lớp: `MysteryBox`.

**Đỉnh khay**: số ô khay ít nhất để thắng một màn = số xe nhiều nhất từng có trong khay, **tính cả lúc xe vừa vào chưa xóa bộ 3**, lấy mức thấp nhất trên mọi thứ tự lấy xe. Nhỏ nhất có thể là 3.
_Tránh_: đếm số xe nằm lại sau khi xóa (nhỏ hơn đúng 1).

**Tỉ lệ thắng**: phần trăm ván bot trộn 70/20/10 thắng một màn (cách đo: DU_LIEU_MAN §3).
