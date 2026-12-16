# Bản đồ: Dữ liệu màn (bước 1)

## Đích đến

Định dạng dữ liệu màn đã chốt: lưu ở đâu, vẽ bãi thế nào, game tìm màn ra sao, thêm màn 6 không sửa code.

## Đã chốt

- **Dạng lưu: ScriptableObject** (người dùng chốt 16/12).
  Hệ quả: công cụ kiểm màn chạy trong Unity Editor; có thể làm Inspector riêng vẽ lưới thành ô màu.

- **Cách kiểm soát độ khó: người vẽ bãi, máy tô màu, đo và xếp vào màn** (người dùng chốt 16/12).
  Học theo repo Blossom-Mania (github.com/THien442/Blossom-Mania): đặt núm → máy xếp → máy giải thử → ra con số → ghim seed.

  | Việc | Ai làm |
  |---|---|
  | Vẽ bãi: tường, đường, ô có xe (chưa có màu), hộp "?", hầm (hướng, số xe bên trong) | Người |
  | Số xe | Tự ra từ số ô xe đã vẽ; máy kiểm bội số 3 |
  | Số màu của màn | Người (núm thô) |
  | Thang mục tiêu cho 5 màn | Người |
  | Tô màu từng xe, giải thử, đo, ghim cách tô trúng mục tiêu | Máy |
  | Xếp bãi nào vào màn mấy | Máy |

  **Con số đo độ khó** (ưu tiên theo thứ tự):
  1. Số màu.
  2. **Đỉnh khay**: số xe nhiều nhất từng có trong khay trong một ván; lấy mức thấp nhất trên mọi thứ tự lấy xe. Không thứ tự nào giữ được khay dưới mức đầy thì màn không giải được.
  3. **Tỉ lệ thắng của bot Greedy + ε (ε = 30%)**: để phân biệt hai màn có cùng đỉnh khay.

  **Quy trình**:
  1. Người vẽ 8–10 bãi, không gán trước màn nào.
  2. Máy tô thử nhiều lần cho mỗi bãi, báo khoảng độ khó bãi đó đạt được (đỉnh khay thấp nhất – cao nhất).
  3. Máy xếp bãi vào 5 ô mục tiêu và ghim cách tô. Ô nào không có bãi phù hợp thì máy báo nên vẽ bãi kiểu gì (rộng hơn / hẹp hơn, cột sâu hơn).
  4. Máy kiểm cả thang: màn sau không được dễ hơn màn trước ở con số nào, và phải khó hơn ở ít nhất một con số.
  5. Người chơi thử. Màn nào thấy lệch thì sửa con số mục tiêu, không tô màu bằng tay.

- **Đo tỉ lệ thắng: bot sàng lọc, người chơi thử kiểm chứng** (người dùng chốt 16/12).
  - **Bot sàng lọc** (trong `DifficultyMeter`, dùng chung lõi luật `GameSession`, mỗi phương án chơi 1000 ván, có seed):
    - **Random agent** (chọn bừa trong các xe có mắt): làm mốc so sánh giữa các màn.
    - **Greedy + ε** (ưu tiên xe giúp đủ bộ 3, tránh mở màu mới khi khay gần đầy; ε% số lần chọn bừa để giả lập người sơ ý): gần người thật hơn. ε = 10% ("người giỏi"), 30% ("người mới").
  - **Người chơi thử kiểm chứng**: 3–5 người chơi 5 màn đã chọn, theo thứ tự. Mỗi màn ghi **số lần thử đến khi thắng** và cảm nhận dễ / vừa / khó.
  - **So thứ tự**: người thấy thứ tự khó dễ khác bot thì chỉnh ε hoặc mục tiêu màn đó, rồi chạy lại bot. Cần đúng thứ tự, không cần con số % khớp người.
  - Lý do không chỉ dùng người: bot phải đo hàng trăm cách tô cho mỗi bãi trước khi chọn; người chỉ chơi được 5 màn đã chọn, ít ván nên số dao động mạnh, và người học sau mỗi lần thử.
  - Kiểm tra bộ đo bằng EditMode test trên bãi nhỏ tính tay được: tất cả lấy được → 100%; bắt buộc đầy khay → 0%; cùng seed → cùng kết quả.

  **Thang mục tiêu ban đầu** (số đoán, chỉnh sau khi chơi thử):

  | Màn | Số màu | Đỉnh khay | Tỉ lệ thắng (bot Greedy + ε, ε = 30%) |
  |---|---|---|---|
  | 1 | 3 | 3 | 100% |
  | 2 | 4 | 4 | ~85% |
  | 3 | 4 | 5 | ~70% |
  | 4 | 5 | 5 | ~55% |
  | 5 | 6 | 6 | ~40% |

  Tỉ lệ thắng tính trên mỗi lần thử (~40% ≈ thử 2–3 lần mới qua). Người dùng chốt cột này 16/12: bot Greedy + ε với ε = 30% ("người mới"), màn 1 = 100%. Bot chọn bừa chỉ làm mốc, không có mục tiêu.

  Hệ quả: trong dữ liệu màn, ô xe chỉ cần ghi "có xe"; màu do máy ghi vào khi ghim. Cần thêm công cụ giải thử (chạy trong Editor) theo đúng luật ở LUAT_CHOI.md.

- **Q2 – Vẽ lưới bằng ký tự** (người dùng chốt 16/12). Mỗi dòng chữ là một hàng của bãi:

  | Ký tự | Nghĩa |
  |---|---|
  | `.` | Đường trống |
  | `C` | Có xe (chưa có màu) |
  | `?` | Hộp "?" |
  | `#` | Ngoài bãi / tường |
  | `^ v < >` | Hầm, ký tự chỉ hướng miệng hầm |

  - Số xe trong từng hầm: danh sách riêng, theo thứ tự đọc trên→dưới, trái→phải.
  - Màu: máy ghi vào lưới thứ hai cùng kích thước (`R G B Y…`); người không sửa tay.
  - Lưới bấm-để-vẽ trong Editor: làm sau nếu còn thời gian, ghi ra đúng dạng này.

- **Q3 – Một file "Thang màn"** (người dùng chốt 16/12).
  Danh sách có thứ tự; mỗi ô ghi mục tiêu (số màu, đỉnh khay, tỉ lệ thắng) và bãi máy xếp vào. Game đọc file này: ô 1 = màn 1.
  Thêm màn 6 = vẽ bãi + thêm ô 6 + chạy công cụ, không sửa code.
  - File Thang màn đặt trong thư mục `Resources`, game nạp bằng `Resources.Load` lúc khởi động (trước khi vào scene), giống `LevelDesignTable` của Blossom-Mania.
  - File bãi không cần nằm trong `Resources`: Thang màn liên kết tới chúng nên Unity tự đóng gói theo.
  - Khác Blossom: Blossom không có file màn (bàn chơi tạo lại từ seed); Car Match bãi vẽ tay nên Thang màn phải trỏ tới file bãi.

- **Q4 – Một file "Cấu hình game"** (người dùng chốt 16/12).
  Khay 7 ô, xu đầu 100, thắng +50, thua +20, Thêm chỗ 150, 5 mạng, hồi 1 mạng/phút. Công cụ giải thử đọc số ô khay từ đây.

## Ghi chú từ người dùng

- Xe lấy được thì game báo bằng mắt mở (đã có trong LUAT_CHOI.md mục 2). Nên cái khó không phải là tìm xe lấy được, mà là đoán trước lấy xe này sẽ mở ra xe nào, và giữ khay không đầy.

## Chưa rõ

- (hết)
