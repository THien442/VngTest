# Thiết kế code

**Nguồn sự thật duy nhất** cho: project Unity, các lớp, cấu trúc dữ liệu và giải thuật **hiện hành**.
Luật và con số game: [LUAT_CHOI.md](LUAT_CHOI.md). Định dạng màn, độ khó: [DU_LIEU_MAN.md](DU_LIEU_MAN.md). Thuật ngữ: [GLOSSARY.md](GLOSSARY.md).
Vì sao chọn, đã loại gì, ngày chốt: [ban_do/CAU_TRUC_CODE_MAP.md](ban_do/CAU_TRUC_CODE_MAP.md). Trang minh họa: `doi_tuong.html`, `cau_truc_du_lieu.html`, `giai_thuat.html`.

Đánh dấu: **[chốt]** đã quyết · **[đề xuất]** chưa quyết.

## 1. Project và cách làm việc

- **[chốt]** Project Unity 6000.0.37f1 ở gốc repo `S:\VngTest`, `.gitignore` chuẩn Unity; `_nhap_web_cu/` không vào repo.
- **[chốt]** Chia việc:

  | Việc | Làm bằng |
  |---|---|
  | Viết code C# | Sửa file trực tiếp |
  | Scene, prefab, giao diện, chụp màn hình kiểm tra | Coplay (Unity Editor đang mở) |
  | Chạy test, build APK | Unity CLI chạy nền (đóng Editor); khi Editor mở thì dùng Test Runner |

- **[đề xuất]** Mỗi khối là một assembly; chiều phụ thuộc: Lõi luật → Tiến trình → Dữ liệu → Hiển thị; Công cụ Editor dùng Lõi luật + Dữ liệu. Chỉ có **một** lõi luật cho game, Solver, bot và test.
- **[đề xuất]** Kiểm thử: EditMode test cho Lõi luật và Tiến trình (đồng hồ giả), cộng một test kiểm 5 màn giải được và khó tăng dần.

## 2. Đối tượng **[chốt]**

| Khối | Đối tượng |
|---|---|
| A · Lõi luật (C# thuần) | `Board`, `Cell`, `Car`, `MysteryBox`, `Tunnel`, `Tray`, `GameSession`, `ExitPathFinder`, `TurnEvent` |
| B · Dữ liệu (ScriptableObject) | `LevelData`, `LevelLadder`, `GameConfig` — chi tiết ở [DU_LIEU_MAN.md](DU_LIEU_MAN.md) |
| C · Tiến trình | `PlayerProgress`, `SaveSystem`, `IClock` |
| D · Hiển thị (MonoBehaviour) | `BoardView`, `CarView`, `TrayView`, `HUD`, bảng Thắng / Thua / Home / Debug |
| E · Công cụ Editor | `BoardParser`, `ColorAssigner`, `Solver`, `DifficultyMeter`, `RandomBot`, `GreedyBot` |

Không thành lớp: màu (enum), đường trống / tường (loại ô), lối ra (hàng ảo dưới bãi), mắt (suy ra từ `dist`), bộ 3 (sự kiện).

## 3. Cấu trúc dữ liệu **[chốt]**

Quy tắc chung (Clone): **không đổi thì dùng chung, có đổi thì chép.**

### Car
- `readonly int id` (0..n−1, mọi xe của màn kể cả trong hộp và hầm) · `readonly CarColor color`.
- Không có trường vị trí; vị trí do ô hoặc khay giữ. Không bao giờ đổi → dùng chung giữa các bản sao.

### Cell (struct)
- `struct Cell { CellType type; Car car; Tunnel tunnel; MysteryBox box; }`, `enum CellType { Road, Outside, Car, Box, Tunnel }`.
- Là struct để `cells.Clone()` chép thật từng ô.

### MysteryBox
- `Car hidden`. Mở hộp = đổi ô thành ô xe với `car = hidden`; hộp không bị sửa, không có cờ "đã mở".

### Tunnel
- `int index` · `Car[] cars` (xe của riêng hầm này, theo thứ tự ra; tạo mới mỗi ván từ `TunnelData`) · `Dir dir`.
- Không bao giờ đổi. Tiến độ nhả nằm ở `GameSession.tunnelNext[index]`.
- Nhả xe: `cars[tunnelNext[i]++]` vào ô trước miệng; số trên hầm = `cars.Length − tunnelNext[i]`.

### Board
- `Cell[,] cells`: lưới ô, không đổi kích thước trong ván.

### Tray
- `List<Car> cars` · `int capacity` (giá trị: [LUAT_CHOI.md §3](LUAT_CHOI.md)).
- Không có mảng đếm màu: một vòng quét vừa tìm chỗ chèn (sau xe cùng màu cuối) vừa đếm xe cùng màu (xe cùng màu luôn liền nhau).

### GameSession
- `Board` · `Tray` · `int[] tunnelNext` · `GamePhase phase` (`enum GamePhase { Playing, Won, Lost }`) · `bool recordEvents`.
- `Pick` chỉ chạy ở `Playing`. Khay đầy → `Lost`; bãi và khay trống → `Won`.
- Một lượt được tính trọn rồi trả `List<TurnEvent>`; phần hình diễn lại theo thứ tự. `recordEvents = false` (bot, Solver): không ghi sự kiện, không lập `path`.
- `Clone()`: chép `cells.Clone()`, `tunnelNext.Clone()`, `new List<Car>(tray)`, `phase`; bản sao luôn `recordEvents = false`. Dùng chung: mọi `Car`, `Tunnel`, `MysteryBox`, `LevelData`.

### TurnEvent
- Ví dụ một lượt: `CarToTray(xe, path, slotIndex)`, `BoxOpened(ô, xe)`, `TunnelReleased(hầm, xe → ô)`, `TripleCleared(màu)`.
- `CarToTray` mang `path` (trong bãi tới lối ra) + `slotIndex` (ô đích trong khay, do Tray quyết). Đoạn trên đường lớn phần hình tự vẽ.

### ExitPathFinder
- `Queue<(int,int)> frontier`: tạo một lần, tái dùng.
- `int[rows+1, cols] dist`: −1 = không tới được lối ra. Hàng `rows` là lối ra (ô canh), sẵn `dist = 0`, nạp vào Queue từ đầu.
  Lan BFS chỉ đi vào ô `r < rows`; chỉ bước xét ô kề mới nhìn xuống hàng `rows`; không đọc `Board.cells` ở hàng `rows`.
- Xe có mắt khi có ô kề `dist ≥ 0`.
- `(int,int)[] path`: chọn ô kề có `dist` nhỏ nhất, rồi mỗi bước sang ô kề có `dist` nhỏ hơn đúng 1; bằng nhau theo thứ tự trên → dưới → trái → phải. Độ dài = `dist` của ô kề được chọn (xe sát lối ra: rỗng). Lập lúc chạm, chép vào `TurnEvent` vì `Run()` sau đó ghi đè `dist`.

### Solver
- Khóa trạng thái: `ulong` = tập xe đã lấy (bit `id`). Đủ để suy ra khay (mỗi màu còn `đã lấy mod 3` xe), hộp đã mở, hầm đã nhả bao nhiêu — với điều kiện hai hầm không chung ô trước miệng ([LUAT_CHOI.md §6](LUAT_CHOI.md)).
- `HashSet<ulong> deadStates`: trạng thái đã thử với khay k ô và thua; tập mới cho mỗi k. Tra khóa con **trước** khi Clone.

## 4. Giải thuật

| Mã | Câu hỏi | Giải thuật | Lớp | |
|---|---|---|---|---|
| A1 | Xe nào có mắt? | BFS nhiều nguồn từ hàng lối ra, ghi `dist` | ExitPathFinder | [chốt] |
| A2 | Xe đi đường nào? | Đi xuống theo `dist` giảm dần (§3 ExitPathFinder) | ExitPathFinder | [chốt] |
| A3 | Xe vào khay đứng đâu, khi nào xóa? | Chèn theo nhóm màu + xóa bộ 3 bằng một vòng quét | Tray | [chốt] |
| B1 | Dữ liệu màn có sai không? | Kiểm bất biến (ký tự, bội 3, mỗi ô hầm đúng một `TunnelData`, không chung miệng hầm) + kiểm miệng hầm thông được lối ra | BoardParser | [đề xuất] |
| C1 | Gán màu nào vào xe nào? | Fisher–Yates shuffle, thử nhiều lần | ColorAssigner | [đề xuất] |
| D1 | Khay k ô có thắng được không? | DFS + quay lui + `deadStates`; tìm được một cách thắng là dừng | Solver | [chốt] |
| E1 | Đỉnh khay? | Hỏi D1 với k = 3, 4, …, 7; k đầu tiên thắng = đỉnh; tới 7 không thắng → loại màn | DifficultyMeter | [chốt] |
| E2 | Tỉ lệ thắng? | Monte Carlo: bot chơi 1000 ván có seed (Random, Greedy + ε); bot chỉ chơi tới, không Clone | DifficultyMeter | [chốt] |

Định nghĩa đỉnh khay: [GLOSSARY.md](GLOSSARY.md). Cách dùng các con số để xếp màn: [DU_LIEU_MAN.md §3](DU_LIEU_MAN.md).

## 5. Chưa chốt

- Quan hệ giữa các lớp theo OOP (ai giữ ai, ai gọi ai); assembly và chiều phụ thuộc (§1).
- Cách kiểm thử (§1).
- Giới hạn số xe mỗi màn (khóa `ulong` chứa tối đa 64) và trần số trạng thái của Solver: chốt sau khi đo trên bãi thật.
- Hồi mạng: khi cộng mạng phải dời mốc thời gian để giữ phần lẻ. Lối cho nút Debug "Thắng ngay / Thua ngay" đặt thẳng `phase`.
- Booster: [LUAT_CHOI.md — Chưa chốt](LUAT_CHOI.md).
