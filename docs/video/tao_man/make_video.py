# Video hướng dẫn tạo một màn: vẽ bãi (Level Painter) → kiểm B1 → thêm vào thang → đo khoảng % thắng
# (Coloring Tuner) → chọn vị trí trong thang → ghi màu → kiểm lại.
# Ảnh trong anh/ là ảnh chụp thật cửa sổ Unity ngày 17/12. Chạy: python make_video.py
import os, subprocess
from PIL import Image, ImageDraw, ImageFont

W, H, FPS = 1280, 720, 20
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, 'tao_man_tu_ve_den_xep_thang.mp4')

BG = (246, 247, 249); INK = (29, 34, 48); MUTE = (107, 114, 128); LINE = (229, 231, 235)
RED = (220, 38, 38); GREEN = (22, 163, 74); BLUE = (37, 99, 235); ORANGE = (234, 88, 12); WHITE = (255, 255, 255)


def font(size, bold=False):
    return ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf' if bold else 'C:/Windows/Fonts/segoeui.ttf', size)


F = {s: font(s) for s in (16, 18, 20, 22, 24, 28)}
FB = {s: font(s, True) for s in (16, 18, 20, 22, 24, 28, 32, 40, 48)}

PAINTER_CROP = (18, 0, 1297, 742)   # ảnh chụp: vùng cửa sổ Level Painter
TUNER_CROP = (18, 0, 1297, 772)     # ảnh chụp: vùng cửa sổ Coloring Tuner
SHOT_H = 572                         # chiều cao ảnh trong video
TOP = 92


def wrap(d, text, f, width):
    out = []
    for para in text.split('\n'):
        line = ''
        for word in para.split(' '):
            test = (line + ' ' + word).strip()
            if d.textlength(test, font=f) <= width:
                line = test
            else:
                out.append(line)
                line = word
        out.append(line)
    return out


def header(d, tag, title):
    if tag:
        tw = d.textlength(tag, font=FB[22]) + 28
        d.rounded_rectangle((24, 26, 24 + tw, 62), radius=18, fill=BLUE)
        d.text((38, 29), tag, font=FB[22], fill=WHITE)
        d.text((40 + tw, 22), title, font=FB[32], fill=INK)
    else:
        d.text((24, 22), title, font=FB[32], fill=INK)


CIRCLED = str.maketrans({'①': '(1)', '②': '(2)', '③': '(3)', '④': '(4)', '⑤': '(5)', '⑥': '(6)', '★': 'dấu *'})  # Segoe UI has no circled digits


def notes(d, x, y, width, items):
    """items: list of (kind, text). kind: 'p' paragraph, 'b' bullet, 'k' key result (green), 'w' warning (orange)."""
    for kind, text in items:
        text = text.translate(CIRCLED)
        f = FB[20] if kind in ('k', 'w') else F[20]
        color = GREEN if kind == 'k' else ORANGE if kind == 'w' else INK
        indent = 22 if kind == 'b' else 0
        lines = wrap(d, text, f, width - indent)
        if kind == 'b':
            d.ellipse((x + 4, y + 11, x + 12, y + 19), fill=BLUE)
        for ln in lines:
            d.text((x + indent, y), ln, font=f, fill=color)
            y += 28
        y += 12
    return y


def shot_frame(img_name, crop, tag, title, items, boxes=()):
    shot = Image.open(os.path.join(HERE, 'anh', img_name)).convert('RGB').crop(crop)
    s = SHOT_H / shot.height
    sw = int(shot.width * s)
    shot = shot.resize((sw, SHOT_H), Image.LANCZOS)
    img = Image.new('RGB', (W, H), BG)
    d = ImageDraw.Draw(img)
    header(d, tag, title)
    x0 = 20
    img.paste(shot, (x0, TOP))
    d.rectangle((x0 - 1, TOP - 1, x0 + sw, TOP + SHOT_H), outline=LINE, width=1)
    for (a, b, c, e) in boxes:
        rx0 = x0 + (a - crop[0]) * s; ry0 = TOP + (b - crop[1]) * s
        rx1 = x0 + (c - crop[0]) * s; ry1 = TOP + (e - crop[1]) * s
        d.rounded_rectangle((rx0 - 4, ry0 - 4, rx1 + 4, ry1 + 4), radius=8, outline=RED, width=4)
    nx = x0 + sw + 22
    notes(d, nx, TOP + 4, W - nx - 20, items)
    return img


def text_frame(title, items, tag=None):
    img = Image.new('RGB', (W, H), BG)
    d = ImageDraw.Draw(img)
    header(d, tag, title)
    notes(d, 60, 120, W - 120, items)
    return img


def placement_frame():
    """Bước 10: bãi này tô ra được khoảng % thắng nào, và đặt nó ở đâu trong thang."""
    img = Image.new('RGB', (W, H), BG)
    d = ImageDraw.Draw(img)
    header(d, 'Bước 10', 'Xác định vị trí của màn trong thang')
    # trục 0–100%
    L, R, AX = 120, 1160, 430
    def X(p): return L + (R - L) * p
    buckets = [0, 4, 12, 22, 33, 43, 37, 30, 15, 4]   # 200 seed, mỗi cột 10%
    mx = max(buckets)
    # dải 10%–90% số seed
    d.rectangle((X(0.318), 150, X(0.799), AX), fill=(219, 234, 254))
    d.text((X(0.318) + 8, 154), 'Phần lớn seed (10%–90%): 32% → 80%', font=F[18], fill=BLUE)
    for i, n in enumerate(buckets):
        if n == 0:
            continue
        h = 220 * n / mx
        d.rectangle((X(i / 10) + 6, AX - h, X((i + 1) / 10) - 6, AX), fill=(51, 65, 85))
        tw = d.textlength(str(n), font=F[16])
        d.text((X(i / 10 + 0.05) - tw / 2, AX - h - 22), str(n), font=F[16], fill=MUTE)
    d.line((L, AX, R, AX), fill=INK, width=2)
    for p in range(0, 101, 10):
        d.line((X(p / 100), AX, X(p / 100), AX + 8), fill=INK, width=2)
        t = f'{p}%'
        d.text((X(p / 100) - d.textlength(t, font=F[16]) / 2, AX + 10), t, font=F[16], fill=INK)
    # min / max
    for p, label in ((0.174, 'thấp nhất 17%'), (0.949, 'cao nhất 95%')):
        d.line((X(p), 170, X(p), AX), fill=MUTE, width=2)
        d.text((X(p) - d.textlength(label, font=F[16]) / 2, AX + 34), label, font=F[16], fill=MUTE)
    # màn 10 = 30%, màn 11 = 25%
    d.line((X(0.30), 130, X(0.30), AX), fill=ORANGE, width=3)
    d.text((X(0.30) + 6, 122), 'Màn 10: 30%', font=FB[18], fill=ORANGE)
    d.line((X(0.25), 130, X(0.25), AX), fill=GREEN, width=4)
    d.text((X(0.25) - d.textlength('Màn 11 (mới): 25%', font=FB[18]) - 6, 122), 'Màn 11 (mới): 25%', font=FB[18], fill=GREEN)
    d.text((L, AX + 62), 'Số seed (trong 200) theo % thắng của bot trộn — cùng một bãi, chỉ khác cách tô màu', font=F[18], fill=MUTE)
    notes(d, 60, 548, W - 120, [
        ('b', 'Bãi này tô được từ 17% đến 95% → nó hợp với mọi vị trí có mục tiêu trong khoảng đó.'),
        ('b', 'Ta thêm vào CUỐI thang, nên nó phải khó hơn màn đứng trước (màn 10: 30%) → chọn mục tiêu 25%.'),
        ('k', 'Muốn đặt màn ở giữa thang (ví dụ 60%)? Kéo nó lên trong Inspector của LevelLadder, mục tiêu nằm giữa hai màn kề bên.'),
    ])
    return img


STEPS = [
    ('intro', text_frame('Tạo một màn: từ vẽ bãi đến xếp vào thang', [
        ('p', 'Hai công cụ trong menu CarMatch › Level Design:'),
        ('b', 'Level Painter: vẽ hình bãi (tường, xe, hộp ?, hầm) và kiểm lỗi B1 ngay khi vẽ.'),
        ('b', 'Coloring Tuner: máy tô màu, cho bot chơi thử, đo % thắng; người chọn mục tiêu.'),
        ('p', ' '),
        ('p', 'Các chặng: ① Vẽ bãi → ② Kiểm B1 → ③ Thêm vào thang → ④ Đo bãi tô ra được khoảng % thắng nào → ⑤ Chọn vị trí, ghi màu → ⑥ Kiểm lại.'),
        ('k', 'Người vẽ hình bãi. Máy tô màu và đo. Người quyết định màn đứng ở đâu.'),
    ]), 7),
    ('01_new.png', 'Bước 1', 'Tạo file màn', [
        ('b', 'Mở CarMatch › Level Design › Level Painter.'),
        ('b', 'Bấm New level: tạo Level07.asset trong Resources/Levels, lưới trống 7×6.'),
        ('b', 'Số màn tự lấy tiếp theo số lớn nhất đang có (kể cả trong Old/).'),
    ], [(418, 24, 492, 43)]),
    ('02_resize.png', 'Bước 2', 'Đặt kích thước bãi', [
        ('b', 'Ô ② Size: Rows 6, Cols 7, bấm Resize.'),
        ('b', 'Giữ góc trên-trái; ô mới thêm vào là tường.'),
        ('b', 'Xe luôn thoát ra ở cạnh dưới (dải EXIT).'),
    ], [(22, 262, 265, 320)]),
    ('03_walls.png', 'Bước 3', 'Vẽ tường', [
        ('b', 'Chọn bút Wall, kéo chuột trái qua các ô.'),
        ('b', 'Chuột phải: xóa ô thành đường.'),
        ('b', 'Ctrl+Z: hoàn tác cả một nét kéo.'),
    ], [(148, 97, 263, 119), (273, 62, 665, 403)]),
    ('04_cars_half.png', 'Bước 4', 'Vẽ xe — kiểm B1 chạy ngay', [
        ('b', 'Bút Car, kéo qua các ô cần đặt xe (xe chưa có màu: ô trắng).'),
        ('b', 'Ô ④ Check đếm liền: 14 xe, chưa chia hết cho 3 → gợi ý thêm 1 hoặc bớt 2.'),
        ('w', 'Lỗi B1 hiện ngay khi vẽ; ô bị lỗi (xe kẹt, hầm bị chắn…) có viền đỏ.'),
    ], [(148, 69, 263, 91), (968, 48, 1290, 160)]),
    ('05_cars_all.png', 'Bước 4', 'Vẽ nốt xe', [
        ('b', 'Để trống cột giữa (cột 3) làm lối cho xe trong hầm chạy xuống EXIT.'),
        ('b', 'Hai góc dưới là tường: bãi hẹp dần về phía lối ra.'),
    ], [(273, 62, 665, 403)]),
    ('06_boxes.png', 'Bước 5', 'Đặt hộp "?"', [
        ('b', 'Bút Box ?, bấm vào ô. Hộp che màu chiếc xe bên trong.'),
        ('b', 'Hộp phải kề một xe, hộp khác hoặc miệng hầm, để có lúc được mở ra.'),
    ], [(25, 97, 145, 119), (273, 66, 665, 122)]),
    ('07_tunnel_valid.png', 'Bước 6', 'Đặt hầm', [
        ('b', 'Bút Tunnel ↓ (miệng hầm quay xuống), kéo Cars in tunnel = 5, bấm vào ô.'),
        ('b', 'Ô ngay trước miệng hầm phải là đường hoặc xe, không được là tường.'),
        ('k', 'Tổng 24 + 4 + 5 = 33 xe ✓ chia hết cho 3 → Shape is valid.'),
    ], [(146, 125, 263, 147), (25, 178, 263, 198), (968, 48, 1290, 140)]),
    ('08_added.png', 'Bước 7', 'Thêm vào thang', [
        ('b', 'Bấm Add to ladder: màn thành Level 11 (cuối thang).'),
        ('b', 'Mục tiêu tạm: 3 màu, 50%. Sẽ đổi ở Coloring Tuner.'),
        ('w', 'Màn chưa có màu → game chưa nạp được. Phải tô màu trước khi chơi.'),
    ], [(495, 24, 585, 43), (18, 24, 207, 43), (968, 152, 1290, 252)]),
    ('09_tuner_open.png', 'Bước 8', 'Mở Coloring Tuner', [
        ('b', 'Ở Painter bấm Open in Coloring Tuner…: Tuner mở đúng Level 11.'),
        ('b', 'Hàng Targets: số màu và % thắng mục tiêu của ô thang này.'),
        ('b', 'Khung "In level asset": màu đang lưu trong màn (hiện chưa có).'),
    ], [(22, 78, 520, 98), (355, 125, 625, 452)], TUNER_CROP),
    ('10_run_spread.png', 'Bước 9', 'Đo xem bãi này làm được gì', [
        ('b', 'Đặt Colors = 6, bấm Run 200 seeds.'),
        ('b', 'Máy tô 200 cách (mỗi seed một cách, mỗi màu đủ bội số 3), mỗi cách cho bot chơi 1000 ván.'),
        ('k', 'Biểu đồ dưới: cùng một bãi mà % thắng trải từ 17% đến 95% — tùy cách tô.'),
    ], [(85, 78, 275, 98), (1192, 53, 1290, 72), (955, 262, 1295, 430)], TUNER_CROP),
    ('placement', placement_frame(), 11),
    ('11_run_target.png', 'Bước 11', 'Đặt mục tiêu và chạy lại', [
        ('b', 'Win rate = 25%, bấm Save targets, rồi Run 200 seeds lần nữa.'),
        ('b', 'Danh sách ① xếp theo độ lệch so với mục tiêu; ★ là seed máy chọn.'),
        ('k', 'Seed 65: đỉnh khay 4, thắng 24,2% (lệch 0,8).'),
        ('p', 'Muốn cách tô khác: bấm một dòng khác để xem trước, rồi Write selected seed.'),
    ], [(280, 78, 530, 98), (22, 164, 335, 183), (22, 742, 505, 762)], TUNER_CROP),
    ('12_written.png', 'Bước 12', 'Ghi màu vào màn', [
        ('b', 'Bấm Write chosen seed to level… và xác nhận.'),
        ('k', 'Khung "In level asset" giờ có màu: đỉnh khay 4 · thắng 24,2%.'),
        ('b', 'Màn đã chơi được trong game.'),
    ], [(928, 744, 1125, 766), (355, 125, 625, 485)], TUNER_CROP),
    ('13_measure.png', 'Bước 13', 'Kiểm lại', [
        ('b', 'Painter ⑥: Solve + win rate → giải được, đỉnh khay 4, bot trộn 24,2%, bot chọn bừa 0%.'),
        ('b', 'Chạy menu CarMatch › Check Levels để đo cả thang.'),
        ('b', 'Chơi thử thật: thấy dễ/khó sai thì quay lại Tuner chọn seed khác hoặc sửa bãi.'),
        ('w', 'Sửa hình bãi sẽ xóa màu cũ → phải tô lại (bước 9–12).'),
    ], [(968, 262, 1290, 347)]),
    ('outro', text_frame('Tóm tắt', [
        ('b', 'Painter: New level → Size → vẽ tường, xe, hộp ?, hầm → ④ Check phải "Shape is valid", tổng xe chia hết cho 3.'),
        ('b', 'Add to ladder → Open in Coloring Tuner.'),
        ('b', 'Run 200 seeds với số màu muốn có → xem bãi tô ra khoảng % thắng nào.'),
        ('b', 'Chọn vị trí trong thang: mục tiêu nằm giữa màn trước và màn sau (thang không được dễ dần).'),
        ('b', 'Đặt Win rate → Save targets → Run → Write chosen seed.'),
        ('b', 'Kiểm lại: Solve + win rate, Check Levels, chơi thử.'),
    ]), 10),
]


class Video:
    def __init__(self, path):
        self.p = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24',
                                   '-s', f'{W}x{H}', '-r', str(FPS), '-i', '-', '-c:v', 'libx264',
                                   '-pix_fmt', 'yuv420p', '-crf', '20', path], stdin=subprocess.PIPE)
        self.last = None

    def show(self, img, sec, fade=0.4):
        if self.last is not None:
            n = int(fade * FPS)
            for i in range(1, n + 1):
                self.p.stdin.write(Image.blend(self.last, img, i / n).tobytes())
        b = img.tobytes()
        for _ in range(int(sec * FPS)):
            self.p.stdin.write(b)
        self.last = img

    def close(self):
        self.p.stdin.close()
        self.p.wait()


def seconds(items):
    words = sum(len(t.split()) for _, t in items)
    return max(6.0, min(13.0, 3.0 + words * 0.17))


if __name__ == '__main__':
    v = Video(OUT)
    os.makedirs(os.path.join(HERE, 'khung'), exist_ok=True)
    for k, step in enumerate(STEPS):
        if step[0] in ('intro', 'outro', 'placement'):
            img, sec = step[1], step[2]
        else:
            name, tag, title, items, boxes = step[:5]
            crop = step[5] if len(step) > 5 else PAINTER_CROP
            img, sec = shot_frame(name, crop, tag, title, items, boxes), seconds(items)
        img.save(os.path.join(HERE, 'khung', f'{k:02d}.png'))
        v.show(img, sec)
    v.close()
    print(OUT)
