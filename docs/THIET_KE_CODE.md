# Thiết kế code

**Nguồn sự thật duy nhất** cho: project Unity, các lớp, cấu trúc dữ liệu và giải thuật **hiện hành**.
Luật và con số game: [LUAT_CHOI.md](LUAT_CHOI.md). Định dạng màn, độ khó: [DU_LIEU_MAN.md](DU_LIEU_MAN.md). Thuật ngữ: [GLOSSARY.md](GLOSSARY.md).
Vì sao chọn, đã loại gì, ngày chốt: [ban_do/CAU_TRUC_CODE_MAP.md](ban_do/CAU_TRUC_CODE_MAP.md). Trang minh họa: `cau_truc_du_lieu.html`, `giai_thuat.html`.

Đánh dấu: **[chốt]** đã quyết · **[đề xuất]** chưa quyết.

## 1. Project và cách làm việc

- **[chốt]** Project Unity 6000.0.37f1 ở thư mục `CarPuzzle/` (`S:\VngTest\CarPuzzle`); tài liệu trong `docs/`, `.gitignore` chuẩn Unity; `_nhap_web_cu/` không vào repo.
- **[chốt]** Chia việc:

  | Việc | Làm bằng |
  |---|---|
  | Viết code C# | Sửa file trực tiếp |
  | Scene, prefab, giao diện, chụp màn hình kiểm tra | Coplay (Unity Editor đang mở) |
  | Chạy test, build APK | Unity CLI chạy nền (đóng Editor); khi Editor mở thì dùng Test Runner |

- **[chốt]** Mỗi khối là một assembly: `CarMatch.Core` (Lõi luật), `CarMatch.Data` (Dữ liệu màn), `CarMatch.View` (Hiển thị), `CarMatch.Tools` (Công cụ Editor). Phụ thuộc: Lõi luật không dùng ai; Dữ liệu màn dùng Lõi luật; Hiển thị dùng Lõi luật + Dữ liệu màn; Công cụ Editor dùng Lõi luật + Dữ liệu màn. Không phụ thuộc vòng. Chỉ có **một** lõi luật cho game, Solver, bot và test. Khối Tiến trình chưa làm (§5).
- **[chốt]** Kiểm thử: EditMode test trong `Assets/Tests/` chia theo khối: `Core` (BoardParser, ExitPathFinder, GameSession, Tray), `Data` (thang màn: đủ ≥ 5 màn, mỗi màn hợp lệ, đúng số màu, `GameConfig` khớp luật), `Tools` (Solver, bot và tỉ lệ thắng, ColorAssigner, Level Painter, mọi màn trong thang thắng được, số màu không giảm). Test thang đọc số màn từ `LevelLadder`, nên thêm màn 6, 7… thì tự được kiểm.

## 2. Đối tượng **[chốt]**

| Khối | Đối tượng |
|---|---|
| A · Lõi luật (C# thuần) | `Board`, `Cell`, `Car`, `MysteryBox`, `Tunnel`, `Tray`, `GameSession`, `ExitPathFinder`, `TurnEvent`, `BoardParser`, `TunnelData` |
| B · Dữ liệu (ScriptableObject) | `LevelData`, `LevelLadder`, `GameConfig` — chi tiết ở [DU_LIEU_MAN.md](DU_LIEU_MAN.md) |
| C · Tiến trình (**chưa làm**) | `PlayerProgress`, `SaveSystem`, `IClock` — xu, mạng, lưu tiến độ ([LUAT_CHOI.md §7](LUAT_CHOI.md)) |
| D · Hiển thị (MonoBehaviour) | `GameApp` (menu chọn màn cuộn được, vào màn, bảng kết quả), `SessionController`, `BoardView`, `CarView`, `TrayView`, `Hud` (nút Levels, Restart), `ResultPanel` (bảng Thắng / Thua); phụ trợ `Ui`, `Shapes`, `Palette`, `Sfx`. Bảng Debug chưa làm |
| E · Công cụ Editor | `ColorAssigner`, `Solver` + `CarSetKey`, `DifficultyMeter`, `Bot` (hồ sơ Random, trộn 70/20/10), `WinRateMeter`, `LevelPainter`, `LevelBackup`; 3 cửa sổ `LadderWindow`, `LevelPainterWindow`, `DifficultyTunerWindow` + cửa sổ phụ `LevelBackupWindow` (`4 Backups`) |

**Lõi luật lấy màn từ đâu [chốt]:** `BoardParser` nằm trong Lõi luật và chỉ nhận chuỗi thuần: `Parse(grid, colors, tunnels, trayCapacity)` → `GameSession` (game, bot và Solver cùng truyền số ô khay của game: 7). `LevelData` (Unity) chỉ là hộp đựng các chuỗi đó; game đọc `LevelData` rồi đưa chuỗi cho `BoardParser`, test đưa chuỗi gõ tay. Lõi luật không dùng kiểu nào của Unity; `GameSession` không giữ `LevelData`.

**Ai gọi ai trong một lượt [chốt]:** `SessionController` (một cho mỗi màn) nối ba phần, không tự tính luật: `BoardView` báo xe bị chạm → `SessionController` gọi `GameSession.Pick` → nhận `List<TurnEvent>` → đưa phần hình diễn lại → thắng/thua thì báo `GameApp` hiện bảng kết quả. Lõi luật tính xong lượt ngay khi chạm. Phần hình **[chốt 18/12]**: xe chạy ngay (nhiều xe chạy cùng lúc), hộp mở và hầm nhả ngay, mắt xe bật theo bãi hiện tại; chỉ bước **ghi xe vào khay** xếp hàng theo thứ tự chạm (`Queue<Turn>`), vì `slotIndex` của xe sau được tính sau khi xe trước và bộ 3 của nó đã vào khay. Còn xe chờ thì khay diễn nhanh hơn (×0,6).

**Cảm giác tay [chốt 18/12]:** xe nhận chạm lúc **ấn xuống** (không đợi nhấc tay) trên **vùng bấm phủ kín ô** (trong suốt, lớn hơn thân xe). Xe chạy **quãng đường đều mỗi khung hình** (thời gian dư ở góc rẽ chuyển sang đoạn sau), tới lối ra thì **bay tiếp vào khay không dừng**, giữ tốc độ đang có. Xe trong khay chỉ di chuyển khi ô của nó đổi; xe đang bay mà đổi ô thì được lái sang ô mới, không dừng lại.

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
- `Board` · `Tray` · `int[] tunnelNext` · `GamePhase Phase` (`enum GamePhase { Playing, Won, Lost }`) · `bool recordEvents`.
- **[chốt 17/12]** Bên ngoài Lõi luật chỉ đọc được trạng thái: `Board` có indexer chỉ đọc, `Tray.Cars` và `Tunnel.Cars` là `IReadOnlyList`, `tunnelNext` riêng tư (đọc qua `TunnelRemaining`), `Phase` chỉ đổi qua `Pick` hoặc `ForcePhase` (để dành cho nút Debug "Thắng ngay / Thua ngay", chưa làm). `Board` và `Tunnel` chép mảng đầu vào.
- `Pick` chỉ chạy ở `Playing`. Khay đầy → `Lost`; bãi và khay trống → `Won`.
- Thứ tự một lượt `Pick(xe)` **[chốt]**:
  1. Kiểm: pha `Playing` và xe có mắt (theo `dist` hiện có). Sai thì từ chối, không đổi gì.
  2. Lập `path` (chỉ khi `recordEvents`).
  3. Gỡ xe khỏi ô P; P thành đường.
  4. Mở mọi hộp kề P (trên → dưới → trái → phải).
  5. Hầm có ô trước miệng là P nhả 1 xe vào P (nếu còn).
  6. Xe vào khay; đủ bộ 3 thì xóa.
  7. Xét kết quả: bãi và khay trống → `Won`; khay đầy → `Lost`.
  8. Chạy lại `ExitPathFinder` để có `dist` cho lượt sau.
  Các bước 4–6 đổi những chỗ tách rời (ô hộp, ô P, khay) và không tạo thêm lần "lấy xe", nên trạng thái cuối không phụ thuộc thứ tự; thứ tự cố định để sự kiện và test dễ đoán.
- Lúc tạo ván: hầm nào có ô trước miệng trống thì nhả 1 xe ngay, rồi chạy `ExitPathFinder` lần đầu.
- Một lượt được tính trọn rồi trả `List<TurnEvent>`; phần hình diễn lại theo thứ tự. `recordEvents = false` (bot, Solver): không ghi sự kiện, không lập `path`.
- `Clone()`: chép `cells.Clone()`, `tunnelNext.Clone()`, `new List<Car>(tray)`, `phase`, `dist` (máy tìm đường riêng); bản sao luôn `recordEvents = false`. Dùng chung: mọi `Car`, `Tunnel`, `MysteryBox`.

### TurnEvent
- Thứ tự trong một lượt theo đúng các bước của `Pick`: `CarToTray(xe, ô xuất phát, path, slotIndex)` → `BoxOpened(ô, xe)` (0..3 cái) → `TunnelReleased(hầm, xe → ô)` (0..1) → `TripleCleared(màu)` (0..1). Pha đổi thì phần hình đọc `phase` sau lượt.
- `CarToTray` mang ô xuất phát (cần khi `path` rỗng và hầm lấp ngay ô vừa trống) + `path` (trong bãi tới lối ra) + `slotIndex` (ô đích trong khay, do Tray quyết). Đoạn trên đường lớn phần hình tự vẽ.

### ExitPathFinder
- Mỗi `GameSession` giữ một `ExitPathFinder` riêng; `Clone()` chép luôn `dist` (không tính lại), không ván nào dùng chung `dist` với ván khác. **[chốt]**
- `Queue<(int,int)> frontier`: tạo một lần, tái dùng.
- `int[rows+1, cols] dist`: −1 = không tới được lối ra. Hàng `rows` là lối ra (ô canh), sẵn `dist = 0`, nạp vào Queue từ đầu.
  Lan BFS chỉ đi vào ô `r < rows`; chỉ bước xét ô kề mới nhìn xuống hàng `rows`; không đọc `Board.cells` ở hàng `rows`.
- Xe có mắt khi có ô kề `dist ≥ 0`.
- `(int,int)[] path` (không phải trường của `ExitPathFinder`; là giá trị trả về của `Path(r, c)`, `GameSession.Pick` giữ trong biến cục bộ rồi chép vào `TurnEvent.path`): chọn ô kề có `dist` nhỏ nhất, rồi mỗi bước sang ô kề có `dist` nhỏ hơn đúng 1; bằng nhau theo thứ tự trên → dưới → trái → phải. Độ dài = `dist` của ô kề được chọn (xe sát lối ra: rỗng). Lập lúc chạm, chép vào `TurnEvent` vì `Run()` sau đó ghi đè `dist`.

### Solver
- Khóa trạng thái: `CarSetKey` (2 `ulong`, 128 bit, B1 giới hạn 128 xe) = tập xe đã lấy (bit `id`). Đủ để suy ra khay (mỗi màu còn `đã lấy mod 3` xe), hộp đã mở, hầm đã nhả bao nhiêu — với điều kiện hai hầm không chung ô trước miệng ([LUAT_CHOI.md §6](LUAT_CHOI.md)).
- `HashSet<CarSetKey> deadStates`: trạng thái đã thử và thua; tập mới cho mỗi lần giải. Tra khóa con **trước** khi Clone.
- Xe "trơ" (lấy đi không mở hộp, không nhả hầm, không cho xe khác có mắt) cùng màu thay được cho nhau: mỗi lượt chỉ thử xe trơ đầu tiên của mỗi màu **[chốt 18/12]**.

## 4. Giải thuật

| Mã | Câu hỏi | Giải thuật | Lớp | |
|---|---|---|---|---|
| A1 | Xe nào có mắt? | BFS nhiều nguồn từ hàng lối ra, ghi `dist` | ExitPathFinder | [chốt] |
| A2 | Xe đi đường nào? | Đi xuống theo `dist` giảm dần (§3 ExitPathFinder) | ExitPathFinder | [chốt] |
| A3 | Xe vào khay đứng đâu, khi nào xóa? | Chèn theo nhóm màu + xóa bộ 3 bằng một vòng quét | Tray | [chốt] |
| A4 | Một lượt xử lý theo thứ tự nào? | 8 bước cố định (§3 GameSession); hộp mở theo việc lấy xe kề | GameSession | [chốt] |
| B1 | Dữ liệu màn có sai không? | Kiểm cấu trúc, mỗi lỗi kèm hàng/cột (§4.1). Thắng được hay không là việc của D1; màn có thể đi vào thế hết nước đi (không xe nào có mắt, khay chưa đầy) là **màn lỗi**, B1 loại (§4.1 "Lấy hết"), luật không thêm kiểu thua này **[chốt 17/12]** | BoardParser | [chốt] |
| C1 | Gán màu nào vào xe nào? | Fisher–Yates shuffle có seed, thử nhiều lần, chọn theo §4.2 | ColorAssigner | [chốt] |
| D1 | Khay k ô có thắng được không? | DFS + quay lui + `deadStates`; tìm được một cách thắng là dừng | Solver | [chốt] |
| E1 | Màn thắng được không? | Bot thắng ≥ 1 ván (E2) là đủ chứng minh; bot thắng 0 ván thì hỏi D1 với khay của game (7). Không đo đỉnh khay **[chốt 18/12]** | DifficultyMeter | [chốt] |
| E2 | Tỉ lệ thắng? | Monte Carlo: bot chơi 1000 ván có seed (Random, trộn 70/20/10 — [DU_LIEU_MAN.md §3](DU_LIEU_MAN.md)); bot chỉ chơi tới, không quay lui; bãi được đọc và kiểm (Parse) **một lần** cho mỗi cách tô, mỗi ván chơi trên một bản `Clone()` của trạng thái ban đầu **[chốt 18/12]**. Số ô khay lấy từ `GameConfig` (công cụ Editor đọc rồi truyền xuống) | WinRateMeter, Bot | [chốt] |

### 4.1 B1: danh sách kiểm **[chốt]**
- **Hình**: các hàng dài bằng nhau; ký tự hợp lệ; có ít nhất 1 xe.
- **Hầm**: mỗi ô hầm có đúng 1 `TunnelData` cùng tọa độ và ngược lại; hầm có ≥ 1 xe; ô trước miệng nằm trong bãi, không phải `#` hay hầm; hai hầm không chung ô trước miệng.
- **Đường ra**: bỏ hết xe và hộp, giữ hầm và tường, chạy BFS của A1; mọi ô xe, ô hộp, ô trước miệng hầm phải tới được lối ra (có ô kề `dist ≥ 0`).
- **Hộp** **[sửa 18/12]**: mỗi hộp phải **nối tới một xe hoặc một ô trước miệng hầm qua chuỗi hộp kề nhau** (hộp mở khi xe kề bị lấy, mở ra thành xe nên mở tiếp hộp kề). Loang từ mọi ô xe và ô trước miệng hầm (trừ ô trước miệng là hộp: hầm chưa nhả được) qua các ô hộp; hộp không được loang tới là lỗi. Vd. `RRR???` qua, `RRR#???` lỗi tại 3 hộp.
- **Lấy hết** **[chốt 18/12]** (lưới an toàn, chỉ chạy khi các bước trên không lỗi): chơi thử với khay không bao giờ đầy, lấy xe có mắt bất kỳ tới khi hết; xe, hộp hay xe hầm còn sót là lỗi tại ô đó. Lấy xe chỉ mở thêm đường, nên thứ tự nào cũng cho cùng kết quả: qua được bước này thì không thứ tự nào đi vào thế hết nước đi.
- **Số xe**: ô xe + ô hộp + xe trong hầm chia hết cho 3.
- **Màu** (sau khi tô): `colors` cùng cỡ `grid`, có màu ở mọi ô xe và ô hộp; chuỗi màu hầm dài bằng số xe hầm; mỗi màu chia hết cho 3.
- Đầu ra: danh sách lỗi (rỗng = hợp lệ), mỗi lỗi ghi hàng, cột và lý do.
- Gặp lỗi: **Editor** liệt kê mọi lỗi, màn còn lỗi thì không cho tô màu. **Trong game** chạy cùng hàm; có lỗi thì `Debug.LogError` và quay về màn chọn màn.

### 4.2 C1: thử và chọn cách tô **[chốt]**
1. Mỗi bãi tô thử **200 lần** (seed khác nhau). Mỗi lần đo tỉ lệ thắng (E2, 1000 ván), ghi `(seed, thắng được, tỉ lệ)`.
2. Lần tô nào thắng được (E1) thì giữ; lần không thắng được bỏ **[chốt 18/12]**.
3. Giữ lần có tỉ lệ thắng **gần mục tiêu nhất**; bằng nhau thì seed nhỏ hơn.
4. Túi màu **chia đều theo bộ 3**, bộ dư cho các màu đầu (18 xe, 4 màu → 6, 6, 3, 3); seed chỉ đổi chỗ, không đổi số xe mỗi màu. Xe trong hầm cùng túi, tô sau cùng **[chốt 17/12]**.
5. Công cụ Editor, 3 cửa sổ trong `CarMatch/Level Design`: `1 Ladder` (`LadderWindow`: bảng cả thang, đo tất cả, đổi thứ tự, báo màn lệch mục tiêu hoặc phá đường độ khó), `2 Level Painter` (`LevelPainterWindow`: vẽ hình bãi), `3 Difficulty Tuner` (`DifficultyTunerWindow`): chọn số seed và số ván, xem các seed, so bãi, sửa mục tiêu rồi lưu vào `LevelLadder`, xem/ghi một seed tự chọn **[chốt 17/12]**.

Cách dùng các con số để xếp màn: [DU_LIEU_MAN.md §3](DU_LIEU_MAN.md).

## 5. Chưa chốt

- Trần số trạng thái của Solver (hiện 1 triệu): chốt sau khi đo trên bãi thật.
- Khối Tiến trình và bảng Debug (chưa làm): hồi mạng phải dời mốc thời gian khi cộng mạng để giữ phần lẻ; nút Debug "Thắng ngay / Thua ngay" gọi `GameSession.ForcePhase`.
- Booster: [LUAT_CHOI.md — Chưa chốt](LUAT_CHOI.md).
