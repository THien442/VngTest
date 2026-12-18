# Vẽ lại hoạt hình cho giai_thuat.html: A1, A2, B1, E2 và khóa trạng thái D1.
# Chạy: python video/giai_thuat/make_videos.py [a1 a2 b1 e2 key]  (không ghi gì = vẽ hết)
# Số dist tính bằng đúng BFS của ExitPathFinder: hàng lối ra là hàng thừa 'rows', dist = 0.
import os, sys, subprocess, random
from collections import deque
from PIL import Image, ImageDraw, ImageFont

W, H, FPS = 960, 540, 10
HERE = os.path.dirname(os.path.abspath(__file__))
ANH = os.path.join(HERE, 'anh')

BG = (246, 247, 249); INK = (29, 34, 48); MUTE = (107, 114, 128); LINE = (209, 213, 219)
WHITE = (255, 255, 255); RED = (220, 38, 38); GREEN = (22, 163, 74); ORANGE = (234, 88, 12)
BLUE = (37, 99, 235); YELLOW = (250, 204, 21); WALL = (71, 85, 105); ROADX = (74, 80, 110); GREY = (107, 114, 128)
CAR = {'R': (231, 76, 60), 'G': (46, 204, 113), 'B': (52, 152, 219), 'Y': (241, 196, 15)}
NAME = {'R': 'đỏ', 'G': 'xanh lá', 'B': 'xanh dương', 'Y': 'vàng'}
SHADE = [(147, 197, 253), (96, 165, 250), (59, 130, 246), (79, 70, 229), (67, 56, 202), (55, 48, 163)]
FOOT_ANIM = 'Hoạt hình minh họa do ta vẽ, không phải game gốc'


def font(size, bold=False):
    return ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf' if bold else 'C:/Windows/Fonts/segoeui.ttf', size)


F = {s: font(s) for s in range(11, 40)}
FB = {s: font(s, True) for s in range(11, 40)}


class Video:
    def __init__(self, name):
        self.p = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24',
                                   '-s', f'{W}x{H}', '-r', str(FPS), '-i', '-', '-c:v', 'libx264',
                                   '-pix_fmt', 'yuv420p', '-crf', '20', '-movflags', '+faststart',
                                   os.path.join(HERE, name)], stdin=subprocess.PIPE)

    def hold(self, img, sec):
        b = img.tobytes()
        for _ in range(max(1, round(sec * FPS))):
            self.p.stdin.write(b)

    def close(self):
        self.p.stdin.close()
        self.p.wait()


# ---------- khung chung ----------

def wrap(d, s, f, width):
    out = []
    for para in s.split('\n'):
        line = ''
        for w in para.split(' '):
            t = (line + ' ' + w).strip()
            if d.textlength(t, font=f) <= width or not line:
                line = t
            else:
                out.append(line)
                line = w
        out.append(line)
    return out


def frame(title, tag=None, cap=None, foot=FOOT_ANIM):
    img = Image.new('RGB', (W, H), BG)
    d = ImageDraw.Draw(img)
    d.text((40, 24), title, font=FB[25], fill=INK)
    if tag:
        tw = d.textlength(tag, font=F[15])
        d.text((920 - tw, 32), tag, font=F[15], fill=MUTE)
    if cap:
        caption(d, cap)
    if foot:
        fw = d.textlength(foot, font=F[13])
        d.text((925 - fw, 512), foot, font=F[13], fill=MUTE)
    return img, d


def caption(d, s):
    d.rounded_rectangle((30, 440, 930, 508), radius=12, fill=WHITE, outline=LINE)
    for size in (21, 19, 17):
        lines = wrap(d, s, F[size], 860)
        if len(lines) <= 2:
            break
    lh = size + 8
    y = 474 - lh * len(lines) / 2
    for i, ln in enumerate(lines):
        d.text((50, y + i * lh), ln, font=F[size], fill=INK)


def text_c(d, x, y, s, f, fill=INK):
    d.text((x - d.textlength(s, font=f) / 2, y), s, font=f, fill=fill)


def lines(d, x, y, items, size=19, gap=8):
    for it in items:
        s, col, bold = (it + (False,))[:3] if isinstance(it, tuple) else (it, INK, False)
        for ln in wrap(d, s, (FB if bold else F)[size], 920 - x):
            d.text((x, y), ln, font=(FB if bold else F)[size], fill=col)
            y += size + gap
    return y


def pill(d, x, y, s, color):
    w = d.textlength(s, font=FB[16]) + 28
    d.rounded_rectangle((x, y, x + w, y + 30), radius=15, fill=color)
    d.text((x + 14, y + 4), s, font=FB[16], fill=WHITE)


def intro(v, imgs, tag, tag_color, body, sec=5):
    img, d = frame('Đối chiếu với video gameplay gốc (YouTube 6653I2nyMdY)', cap=body,
                   foot='Ảnh: trích từ video gốc. Phần sau: hoạt hình do ta vẽ')
    pill(d, 40, 66, tag, tag_color)
    if not imgs:
        text_c(d, W / 2, 230, 'Không có khung hình nào trong video gốc', FB[24], MUTE)
    else:
        ims = []
        for f, _ in imgs:
            im = Image.open(os.path.join(ANH, f)).convert('RGB')
            h = 262
            ims.append(im.resize((round(im.width * h / im.height), h)))
        gap = 30
        total = sum(i.width for i in ims) + gap * (len(ims) - 1)
        x = (W - total) / 2
        for im, (_, cap) in zip(ims, imgs):
            img.paste(im, (int(x), 105))
            yy = 372
            for ln in wrap(d, cap, FB[14], im.width):
                d.text((x, yy), ln, font=FB[14], fill=INK)
                yy += 19
            x += im.width + gap
    v.hold(img, sec)


# ---------- bãi ----------

DIRS = ((-1, 0), (1, 0), (0, -1), (0, 1))   # trên, dưới, trái, phải: đúng thứ tự DR/DC của code


def bfs(g, layers=None):
    """dist như ExitPathFinder.Run: hàng lối ra (rows, c) = 0, chỉ lan qua ô '.'."""
    R, C = len(g), len(g[0])
    dist = {(R, c): 0 for c in range(C)}
    q = deque(dist)
    while q:
        r, c = q.popleft()
        for dr, dc in DIRS:
            nr, nc = r + dr, c + dc
            if 0 <= nr < R and 0 <= nc < C and (nr, nc) not in dist and g[nr][nc] == '.':
                dist[(nr, nc)] = dist[(r, c)] + 1
                q.append((nr, nc))
    return dist


def best_neighbor(g, dist, r, c):
    """Như BestNeighbor: ô kề có dist nhỏ nhất (gồm hàng lối ra), bằng nhau lấy ô gặp trước."""
    R, C = len(g), len(g[0])
    best = None
    for dr, dc in DIRS:
        nr, nc = r + dr, c + dc
        if 0 <= nr <= R and 0 <= nc < C and (nr, nc) in dist:
            if best is None or dist[(nr, nc)] < dist[best]:
                best = (nr, nc)
    return best


def eyes(g, dist):
    return {(r, c) for r in range(len(g)) for c in range(len(g[0]))
            if g[r][c] in CAR and best_neighbor(g, dist, r, c) is not None}


def path(g, dist, r, c):
    """Như ExitPathFinder.Path: các ô xe đi qua, không gồm hàng lối ra."""
    R, C = len(g), len(g[0])
    cur = best_neighbor(g, dist, r, c)
    d0 = dist[cur]
    out = []
    for i in range(d0):
        out.append(cur)
        want = d0 - 1 - i
        if want == 0:
            break
        for dr, dc in DIRS:
            nr, nc = cur[0] + dr, cur[1] + dc
            if 0 <= nr < R and 0 <= nc < C and dist.get((nr, nc)) == want:
                cur = (nr, nc)
                break
    return out


def draw_car(d, x, y, s, ch, eye=False, ids=None):
    d.rounded_rectangle((x + 4, y + 4, x + s - 4, y + s - 4), radius=s // 5, fill=CAR[ch])
    if eye:
        for ex in (0.36, 0.64):
            cx, cy, rr = x + s * ex, y + s * 0.42, s * 0.12
            d.ellipse((cx - rr, cy - rr, cx + rr, cy + rr), fill=WHITE)
            d.ellipse((cx - rr * 0.5, cy - rr * 0.5, cx + rr * 0.5, cy + rr * 0.5), fill=(17, 24, 39))
    if ids is not None:
        text_c(d, x + s / 2, y + s * 0.62, f'#{ids}', FB[max(11, s // 4)], WHITE)


def outline(d, x, y, s, color, w=4):
    d.rounded_rectangle((x + 1, y + 1, x + s - 1, y + s - 1), radius=s // 5, outline=color, width=w)


def draw_board(d, x0, y0, g, s=56, dist=None, maxd=99, eye=frozenset(), neg=False, marks=None,
               exit_nums=False, exit_label='LỐI RA', hide=frozenset(), dim=frozenset()):
    R, C = len(g), len(g[0])
    marks = marks or {}
    for r in range(R):
        for c in range(C):
            x, y, ch = x0 + c * s, y0 + r * s, g[r][c]
            d.rectangle((x, y, x + s, y + s), fill=WHITE, outline=LINE)
            if ch == '#':
                d.rectangle((x, y, x + s, y + s), fill=WALL)
                if neg:
                    d.text((x + s - 26, y + 3), '−1', font=FB[14], fill=(254, 202, 202))
            elif ch == 'T':
                d.rectangle((x, y, x + s, y + s), fill=(31, 41, 55))
                d.polygon([(x + s * .3, y + s * .32), (x + s * .7, y + s * .32), (x + s * .5, y + s * .68)],
                          fill=(250, 204, 21))
            elif ch == '?':
                d.rounded_rectangle((x + 4, y + 4, x + s - 4, y + s - 4), radius=s // 5, fill=(148, 163, 184))
                text_c(d, x + s / 2, y + s / 2 - s * 0.3, '?', FB[min(39, int(s * 0.45))], WHITE)
            elif ch in CAR and (r, c) not in hide:
                draw_car(d, x, y, s, ch, (r, c) in eye)
                if neg:
                    d.text((x + s - 26, y + 3), '−1', font=FB[14], fill=(153, 27, 27))
            elif ch == '.' and dist is not None and (r, c) in dist and 0 < dist[(r, c)] <= maxd:
                k = dist[(r, c)]
                d.rectangle((x + 1, y + 1, x + s - 1, y + s - 1), fill=SHADE[min(k, len(SHADE)) - 1])
                text_c(d, x + s / 2, y + s / 2 - 14, str(k), FB[22], WHITE)
            if (r, c) in dim:
                d.rectangle((x + 1, y + 1, x + s - 1, y + s - 1), fill=(241, 245, 249))
            if (r, c) in marks:
                outline(d, x, y, s, marks[(r, c)])
    # hàng lối ra: hàng thừa 'rows', không phải ô của bãi
    ey = y0 + R * s
    d.rectangle((x0 - 24, ey + 4, x0 + C * s + 24, ey + 4 + s * 0.86), fill=ROADX)
    my = ey + 4 + s * 0.43
    for xx in range(int(x0 - 20), int(x0 + C * s + 20), 22):
        d.line((xx, my, xx + 11, my), fill=(203, 213, 225), width=2)
    for c in range(C):
        x = x0 + c * s
        if exit_nums:
            d.rounded_rectangle((x + 8, ey + 9, x + s - 8, ey + s * 0.86 - 1), radius=8, fill=(22, 101, 52),
                                outline=(74, 222, 128), width=3)
            text_c(d, x + s / 2, ey + 9 + (s * 0.86 - 10) / 2 - 14, '0', FB[22], WHITE)
        if (R, c) in marks:
            d.rounded_rectangle((x + 4, ey + 6, x + s - 4, ey + s * 0.86 + 2), radius=8,
                                outline=marks[(R, c)], width=4)
    text_c(d, x0 + C * s / 2, ey + s * 0.86 + 8, exit_label, FB[16], GREEN)
    return ey + s * 0.86 + 30


def cell_xy(x0, y0, s, rc, R):
    r, c = rc
    return x0 + c * s, y0 + r * s + (4 if r == R else 0)


def legend(d, x, y, items):
    for col, s in items:
        d.rounded_rectangle((x, y + 3, x + 22, y + 25), radius=5, fill=col, outline=LINE)
        d.text((x + 32, y), s, font=F[18], fill=INK)
        y += 34
    return y


# ---------- A1 ----------

A1_G = ['RGBYR', 'GBBYG', 'Y.#.R', 'B.R.G', '....B']


def video_a1():
    v = Video('1_bfs_loang.mp4')
    T = 'A1 · Multi-source BFS (tô loang): xe nào lấy được?'
    intro(v, [('t37.5.jpg', '0:37.5 hàng dưới cùng có mắt, hàng trên không'),
              ('t38.5.jpg', '0:38.5 xe được lấy chạy ra, ô nó đứng thành trống')],
          'CÓ CĂN CỨ TỪ VIDEO', GREEN,
          'Video chỉ cho thấy KẾT QUẢ (xe chọn được có mắt). Cách tính bằng BFS loang là lựa chọn của ta.')
    g = [list(r) for r in A1_G]
    dist = bfs(g)
    X, Y, S = 120, 76, 56

    img, d = frame(T, cap='Bãi xe. Câu hỏi: xe nào đi ra được lối ra?')
    draw_board(d, X, Y, g, S)
    legend(d, 520, 90, [(WHITE, 'Ô trắng = đường trống'), (WALL, 'Ô xám = tường'),
                        (ROADX, 'Đường dưới bãi = LỐI RA')])
    v.hold(img, 3.5)

    img, d = frame(T, 'bước 0', 'Bước 0: mọi ô của hàng LỐI RA = 0, cho cả hàng vào hàng đợi (nhiều điểm '
                   'xuất phát). Ô có xe, ô tường = −1: số không lan qua.')
    draw_board(d, X, Y, g, S, dist, 0, neg=True, exit_nums=True, exit_label='hàng LỐI RA (dist = 0)')
    lines(d, 520, 90, [('dist = số bước tới lối ra', INK, True),
                       ('Hàng lối ra là hàng thừa thứ rows trong bảng dist[rows+1, cols].', MUTE),
                       ('Nó không phải ô của bãi.', MUTE)])
    v.hold(img, 5.5)

    caps = {1: 'Bước 1: từ các ô 0, lan sang ô trống kề bên → số 1.',
            2: 'Bước 2: từ mỗi ô 1, lan sang ô trống kề chưa có số → số 2.',
            3: 'Bước 3: → số 3. Hàng đợi rỗng thì dừng.'}
    top = max(v_ for k, v_ in dist.items())
    for L in range(1, top + 1):
        img, d = frame(T, f'loang {L}/{top}', caps.get(L, f'Lan tiếp → số {L}.'))
        draw_board(d, X, Y, g, S, dist, L, exit_nums=True, exit_label='hàng LỐI RA (dist = 0)')
        lines(d, 520, 90, [('dist = số bước tới lối ra', INK, True)])
        v.hold(img, 2.8)

    e = eyes(g, dist)
    img, d = frame(T, cap='Xe kề một ô có số (kể cả hàng lối ra = 0) thì có MẮT = chọn được. '
                          'Xe không kề ô nào có số thì kẹt.')
    draw_board(d, X, Y, g, S, dist, eye=e, exit_nums=True, exit_label='hàng LỐI RA (dist = 0)')
    lines(d, 520, 90, [('Có mắt: chọn được', GREEN, True), ('Không mắt: bị kẹt', RED, True)])
    v.hold(img, 4.5)

    low = [rc for rc in e if rc[0] == len(g) - 1]
    img, d = frame(T, cap='Xe xanh dương góc dưới không kề ô trống nào, nhưng kề hàng lối ra (0) '
                          'nên vẫn có mắt. Vì vậy cần hàng lối ra trong bảng dist.')
    draw_board(d, X, Y, g, S, dist, eye=e, exit_nums=True, exit_label='hàng LỐI RA (dist = 0)',
               marks={**{rc: ORANGE for rc in low}, **{(rc[0] + 1, rc[1]): ORANGE for rc in low}})
    lines(d, 520, 90, [('Có mắt: chọn được', GREEN, True), ('Không mắt: bị kẹt', RED, True)])
    v.hold(img, 5)

    pick = (1, 1)
    g2 = [row[:] for row in g]
    g2[pick[0]][pick[1]] = '.'
    img, d = frame(T, 'lấy xe', f'Lấy xe {NAME[g[1][1]]} (hàng 2) → ô đó thành đường trống. '
                                'Bảng dist cũ không còn đúng.')
    draw_board(d, X, Y, g2, S, dist, eye=e - {pick}, exit_nums=True, exit_label='hàng LỐI RA (dist = 0)',
               marks={pick: ORANGE})
    v.hold(img, 3.5)

    dist2 = bfs(g2)
    e2 = eyes(g2, dist2)
    new = e2 - e
    img, d = frame(T, 'loang lại', f'Loang lại từ hàng lối ra → ô đó = {dist2[pick]}. Thêm {len(new)} xe có mắt '
                                   '(viền xanh). Chạy lại sau mỗi lần lấy xe.')
    draw_board(d, X, Y, g2, S, dist2, eye=e2, exit_nums=True, exit_label='hàng LỐI RA (dist = 0)',
               marks={rc: GREEN for rc in new})
    lines(d, 520, 90, [('Có mắt: chọn được', GREEN, True), ('Không mắt: bị kẹt', RED, True)])
    v.hold(img, 5)
    v.close()


# ---------- A2 ----------

def video_a2():
    v = Video('2_bfs_duong_ngan_nhat.mp4')
    T = 'A2 · Đi xuống theo dist: xe chạy đường nào?'
    intro(v, [('t38.5.jpg', '0:38.5 xe quay đầu, rẽ theo đường trống'),
              ('t64.jpg', '1:04 xe vàng chạy qua ô trống ra khay')],
          'CÓ CĂN CỨ TỪ VIDEO', GREEN,
          'Video cho thấy xe chạy theo một đường cụ thể. Cách tìm đường (đi xuống theo dist) là lựa chọn của ta.')
    g = [list(r) for r in A1_G]
    dist = bfs(g)
    e = eyes(g, dist)
    X, Y, S = 120, 76, 56
    R = len(g)
    car = (1, 3)
    kw = dict(exit_nums=True, exit_label='hàng LỐI RA (dist = 0)')

    img, d = frame(T, cap=f'Dùng lại bảng dist của A1: không loang thêm lần nào. Chạm xe {NAME[g[1][3]]} (hàng 2).')
    draw_board(d, X, Y, g, S, dist, eye=e, marks={car: ORANGE}, **kw)
    lines(d, 520, 90, [('Như xuống dốc:', INK, True), ('mỗi ô ghi số bước tới lối ra.', MUTE),
                       ('Cứ bước sang ô có số nhỏ hơn là về lối ra theo đường ngắn nhất.', MUTE)])
    v.hold(img, 4.5)

    nb = [(car[0] + dr, car[1] + dc) for dr, dc in DIRS]
    first = best_neighbor(g, dist, *car)
    marks = {car: ORANGE}
    side = []
    for nm, rc in zip(('trên', 'dưới', 'trái', 'phải'), nb):
        val = dist.get(rc, -1)
        side.append((f'{nm}: {val}' + ('   ← nhỏ nhất' if rc == first else ''), GREEN if rc == first else MUTE,
                     rc == first))
        marks[rc] = GREEN if rc == first else (148, 163, 184)
    img, d = frame(T, 'bước 1', f'Bước 1: trong các ô kề xe, chọn ô có dist nhỏ nhất (ô −1 là xe, bỏ qua): '
                                f'ô số {dist[first]}.')
    draw_board(d, X, Y, g, S, dist, eye=e, marks=marks, **kw)
    lines(d, 520, 90, [('Ô kề xe vàng', INK, True)] + side)
    v.hold(img, 4.5)

    p = path(g, dist, *car)
    for i in range(1, len(p) + 1):
        seen = p[:i]
        marks = {car: ORANGE, **{rc: GREEN for rc in seen}}
        last = i == len(p)
        if last:
            marks[(R, seen[-1][1])] = YELLOW
        cap = (f'Bước 2: từ ô {dist[seen[-1]] + 1} sang ô kề có dist nhỏ hơn đúng 1: ô {dist[seen[-1]]}.'
               if i > 1 else f'Bắt đầu từ ô {dist[seen[0]]}.')
        if last:
            cap = (f'Ô 1 kề hàng lối ra (0): dừng. path dài {len(p)} ô = dist của ô đầu. '
                   'Không cần lưu "ô cha" cho từng ô.')
        img, d = frame(T, f'{i}/{len(p)}', cap)
        draw_board(d, X, Y, g, S, dist, eye=e, marks=marks, **kw)
        lines(d, 520, 90, [('path', INK, True)] + [(f'{k + 1}. hàng {rc[0] + 1}, cột {rc[1] + 1}  (dist {dist[rc]})',
                                                     GREEN) for k, rc in enumerate(seen)])
        v.hold(img, 3.5 if not last else 5)

    # xe chạy theo path
    pts = [car] + p + [(R, p[-1][1])]
    g2 = [row[:] for row in g]
    g2[car[0]][car[1]] = '.'
    steps = 6
    for a, b in zip(pts, pts[1:]):
        for k in range(steps):
            t = k / steps
            rr, cc = a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t
            img, d = frame(T, cap='Xe chạy theo đúng path ra lối ra, rồi vào khay. Mọi ô xe đi qua đều trống.')
            draw_board(d, X, Y, g2, S, dist, eye=e - {car}, marks={rc: GREEN for rc in p}, **kw)
            draw_car(d, X + cc * S, Y + rr * S, S, g[car[0]][car[1]], True)
            v.hold(img, 0.1)
    v.hold(img, 1)

    # thứ tự khi bằng nhau
    gt = [list('.B.'), list('.#.'), list('...')]
    dt = bfs(gt)
    Xt = 200
    ct = (0, 1)
    img, d = frame(T, 'bằng nhau', 'Hai ô kề cùng dist nhỏ nhất (3 và 3). Code xét theo thứ tự trên → dưới → '
                                   'trái → phải và chỉ đổi khi gặp số NHỎ HƠN, nên lấy ô gặp trước.')
    draw_board(d, Xt, Y, gt, 70, dt, eye=eyes(gt, dt), marks={ct: ORANGE, (0, 0): GREEN, (0, 2): GREEN}, **kw)
    lines(d, 520, 90, [('Thứ tự xét', INK, True), ('trên: ngoài bãi', MUTE), ('dưới: tường', MUTE),
                       ('trái: 3  ← gặp trước, chọn', GREEN, True), ('phải: 3  (không nhỏ hơn)', MUTE)])
    v.hold(img, 6)
    pt = path(gt, dt, *ct)
    img, d = frame(T, 'bằng nhau', 'Đi xuống: 3 → 2 → 1 → lối ra. Cùng một bãi thì luôn ra cùng một đường, '
                                   'nên test và hoạt hình lặp lại được.')
    draw_board(d, Xt, Y, gt, 70, dt, eye=eyes(gt, dt), marks={ct: ORANGE, **{rc: GREEN for rc in pt},
                                                             (3, pt[-1][1]): YELLOW}, **kw)
    v.hold(img, 5)

    low = (4, 4)
    img, d = frame(T, cap='Xe hàng dưới cùng kề hàng lối ra (0): ô kề nhỏ nhất là 0, path rỗng, '
                          'xe chạy thẳng ra.')
    draw_board(d, X, Y, g, S, dist, eye=e, marks={low: ORANGE, (5, 4): YELLOW}, **kw)
    v.hold(img, 4.5)
    v.close()


# ---------- B1 ----------

def tray_row(d, x, y, cars, n, s=40, label=None):
    if label:
        d.text((x, y - 26), label, font=FB[16], fill=INK)
    for i in range(n):
        xx = x + i * (s + 6)
        d.rounded_rectangle((xx, y, xx + s, y + s), radius=7, fill=WHITE, outline=(148, 163, 184), width=2)
        if i < len(cars):
            draw_car(d, xx, y, s, cars[i])


def video_b1():
    v = Video('8_dem_kiem_tra_bfs_bo_vat_can.mp4')
    intro(v, [('t61.jpg', '1:01 hầm có số 3, xe vàng vừa ra khỏi miệng hầm'),
              ('t64.jpg', '1:04 hầm còn 0, xe xanh cuối cùng đang ra')],
          'MỘT PHẦN SUY RA', (217, 119, 6),
          'Thấy rõ: hầm nhả xe ra ô trước miệng. Các bước kiểm tra dưới đây là biện pháp của ta.')
    T = 'B1 · Kiểm tra dữ liệu màn'

    img, d = frame(T, cap='B1 chạy khi đọc file màn. Mỗi lỗi ghi hàng, cột, lý do. Gặp lỗi: Editor liệt kê hết '
                          'và không cho tô màu.')
    lines(d, 60, 80, [('1. Hình: hàng dài bằng nhau, ký tự hợp lệ, có xe', INK),
                      ('2. Hầm: có TunnelData, có xe, ô trước miệng nằm trong bãi, không chung miệng', INK),
                      ('3. Đường ra: bỏ hết xe và hộp, loang A1 từ hàng lối ra', INK, True),
                      ('4. Hộp: nối tới một xe qua chuỗi hộp kề nhau (sửa 18/12)', INK, True),
                      ('5. Đếm: tổng xe chia hết cho 3, tối đa 128; mỗi màu chia hết cho 3', INK, True),
                      ('6. Lấy hết (lưới an toàn): chơi thử với khay không bao giờ đầy', INK, True),
                      ('Thắng được hay không: để D1.', MUTE)], size=20, gap=14)
    v.hold(img, 7)

    T3 = 'B1 · Kiểm tra 3: mọi xe tới được lối ra?'
    X, Y, S = 150, 80, 62
    for gs, ok in ((['.T.', 'RRB', 'G#G', 'BR.'], True), (['.T.', 'RRB', '###', 'B.G'], False)):
        g = [list(r) for r in gs]
        mouth = (1, 1)
        img, d = frame(T3, 'kiểm tra 3', 'Hầm T chĩa xuống, sẽ nhả xe vào ô viền cam (ô trước miệng hầm).')
        draw_board(d, X, Y, g, S, marks={mouth: ORANGE})
        v.hold(img, 3)
        cars = {(r, c) for r in range(len(g)) for c in range(3) if g[r][c] in CAR}
        e_ = [row[:] for row in g]
        for r, c in cars:
            e_[r][c] = '.'
        img, d = frame(T3, 'kiểm tra 3', 'Bỏ hết xe và hộp (thành ô trống). Giữ tường và hầm: chỉ chúng chặn '
                                         'được mãi mãi.')
        draw_board(d, X, Y, e_, S, marks={mouth: ORANGE, **{rc: (148, 163, 184) for rc in cars}})
        v.hold(img, 3.5)
        dist = bfs(e_)
        top = max(x for x in dist.values())
        for L in range(1, top + 1):
            img, d = frame(T3, f'loang {L}/{top}', 'Loang đúng như A1, xuất phát từ hàng lối ra (0).')
            draw_board(d, X, Y, e_, S, dist, L, exit_nums=True, exit_label='hàng LỐI RA (dist = 0)',
                       marks={mouth: ORANGE})
            v.hold(img, 1.6)
        check = sorted(cars | {mouth})
        bad = [rc for rc in check if best_neighbor(e_, dist, *rc) is None and rc not in dist]
        marks = {rc: (RED if rc in bad else GREEN) for rc in check}
        if ok:
            cap = 'Mọi ô xe cũ và ô trước miệng hầm đều có số → tới được lối ra. Qua.'
        else:
            cap = (f'Tường chắn: {len(bad)} ô (viền đỏ) không có số và không kề ô có số → lỗi tại từng ô '
                   '"không tới được lối ra".')
        img, d = frame(T3, 'kết quả', cap)
        draw_board(d, X, Y, e_, S, dist, exit_nums=True, exit_label='hàng LỐI RA (dist = 0)', marks=marks)
        lines(d, 520, 90, [('Viền xanh: tới được', GREEN, True), ('Viền đỏ: lỗi', RED, True)])
        v.hold(img, 5)

    T4 = 'B1 · Kiểm tra 4: hộp có lúc nào mở không? (sửa 18/12)'
    X4, Y4, S4 = 150, 120, 70
    img, d = frame(T4, 'kiểm tra 4', 'Hộp "?" chỉ mở khi xe KỀ nó bị lấy. Mở ra nó thành xe, nên lấy nó lại mở '
                                     'tiếp hộp kề: các hộp mở theo CHUỖI.')
    lines(d, 60, 100, [('Luật: mỗi hộp phải nối tới một xe (hoặc ô trước miệng hầm)', INK, True),
                       ('qua một chuỗi hộp kề nhau.', INK, True),
                       ('Cách kiểm: loang từ mọi xe qua các ô hộp kề nhau.', MUTE),
                       ('Hộp nào loang không tới là lỗi tại ô đó.', MUTE)], size=20, gap=12)
    v.hold(img, 6)
    for gs, ok in (('RRR???', True), ('RRR#???', False)):
        g = [list(gs)]
        boxes = [k for k, ch in enumerate(gs) if ch == '?']
        reached, front = [], [k for k, ch in enumerate(gs) if ch in CAR]
        steps = []
        while True:
            nxt = [k for k in boxes if k not in reached and any(abs(k - f) == 1 for f in front)]
            if not nxt:
                break
            reached += nxt
            front = nxt
            steps.append(list(reached))
        img, d = frame(T4, gs, 'Bắt đầu từ các xe (viền xanh).')
        draw_board(d, X4, Y4, g, S4, marks={(0, k): GREEN for k, ch in enumerate(gs) if ch in CAR})
        v.hold(img, 2.5)
        for st in steps:
            img, d = frame(T4, gs, 'Hộp kề xe hoặc kề hộp đã tới được → tới được (viền xanh).')
            draw_board(d, X4, Y4, g, S4, marks={**{(0, k): GREEN for k, ch in enumerate(gs) if ch in CAR},
                                                **{(0, k): GREEN for k in st}})
            v.hold(img, 1.5)
        bad = [k for k in boxes if k not in reached]
        marks = {**{(0, k): GREEN for k, ch in enumerate(gs) if ch in CAR}, **{(0, k): GREEN for k in reached},
                 **{(0, k): RED for k in bad}}
        cap = ('Mọi hộp đều nối tới xe đỏ qua chuỗi hộp → mở được lần lượt. Qua.' if ok else
               'Tường chắn: 3 hộp chỉ nối với nhau, không nối tới xe nào → không bao giờ mở. '
               'Lỗi tại (0,4), (0,5), (0,6).')
        img, d = frame(T4, 'kết quả', cap)
        draw_board(d, X4, Y4, g, S4, marks=marks)
        v.hold(img, 5)

    T5 = 'B1 · Kiểm tra 5: đếm xe'
    counts = [('R', 6), ('B', 4), ('G', 3)]
    for show in (False, True):
        img, d = frame(T5, 'kiểm tra 5',
                       'Mỗi bộ cần đúng 3 xe cùng màu.' if not show else
                       'Xanh dương 4: 4 không chia hết cho 3, xe thừa nằm trong khay mãi → không bao giờ thắng. Lỗi.')
        y = 90
        for ch, n in counts:
            d.text((60, y + 8), NAME[ch].capitalize(), font=FB[20], fill=INK)
            if show:
                okk = n % 3 == 0
                d.text((60, y + 36), f'{n} xe → {"OK" if okk else "LỖI"}', font=FB[15], fill=GREEN if okk else RED)
            for i in range(n):
                draw_car(d, 220 + i * 52, y, 50, ch)
            y += 80
        lines(d, 60, 340, [('Tổng số xe (cả xe trong hộp, trong hầm) chia hết cho 3 và tối đa 128,', INK),
                           ('vì khóa trạng thái của Solver (D1) dài 128 bit: mỗi xe một bit.', MUTE)])
        v.hold(img, 4.5)

    T6 = 'B1 · Kiểm tra 6: lấy hết (lưới an toàn)'
    img, d = frame(T6, 'kiểm tra 6', 'Chỉ chạy khi 5 kiểm tra trên không lỗi: bắt những kiểu kẹt có thể còn sót.')
    lines(d, 60, 90, [('Chơi thử một ván với khay KHÔNG BAO GIỜ ĐẦY:', INK, True),
                      ('lấy xe có mắt bất kỳ tới khi không lấy được nữa.', INK),
                      ('Xe, hộp hay xe trong hầm còn sót là lỗi tại ô đó.', MUTE),
                      ('Thử một ván là đủ: lấy xe chỉ làm bãi thoáng thêm, không chặn xe khác,', MUTE),
                      ('nên thứ tự nào cũng sót đúng những xe đó.', MUTE)], size=20, gap=12)
    v.hold(img, 7)
    v.close()


# ---------- E2 ----------

def video_e2():
    v = Video('6_monte_carlo.mp4')
    intro(v, [], 'DO TA THÊM', GREY,
          'Video gốc KHÔNG cho thấy cách đo độ khó. Monte Carlo là công cụ do ta thêm.', 4)
    T = 'E2 · Monte Carlo simulation (1000 ván chơi thử)'

    img, d = frame(T, cap='Đọc bãi MỘT lần. Mỗi ván chép trạng thái ban đầu (Clone), bot chọn xe tới khi '
                          'thắng hoặc thua.')
    d.rounded_rectangle((60, 190, 250, 260), radius=12, fill=WHITE, outline=BLUE, width=3)
    text_c(d, 155, 210, 'Đọc bãi 1 lần', FB[19], BLUE)
    for i, s in enumerate(('ván 1 (Clone)', 'ván 2 (Clone)', '…', 'ván 1000 (Clone)')):
        y = 100 + i * 75
        d.line((250, 225, 420, y + 25), fill=LINE, width=3)
        d.rounded_rectangle((420, y, 640, y + 50), radius=10, fill=WHITE, outline=LINE, width=2)
        text_c(d, 530, y + 12, s, F[18], INK)
    lines(d, 670, 150, [('Ván i dùng seed + i', INK, True), ('cùng seed → cùng kết quả', MUTE)])
    v.hold(img, 5)

    def mix_bar(d, hl=None):
        x, y = 60, 90
        parts = [(0.7, (22, 163, 74), 'G1 · 70%'), (0.2, BLUE, 'G2 · 20%'), (0.1, GREY, 'bừa · 10%')]
        for f, col, s in parts:
            w = 840 * f
            d.rectangle((x, y, x + w, y + 44), fill=col if hl in (None, s[:2]) else (229, 231, 235))
            text_c(d, x + w / 2, y + 10, s, FB[18], WHITE if hl in (None, s[:2]) else MUTE)
            x += w

    img, d = frame(T, 'bot trộn 70/20/10', 'Bot trộn: mỗi lượt tung xúc xắc chọn một cách chơi. '
                                           'Ba cách khác nhau ở thứ tự ưu tiên xe.')
    mix_bar(d)
    lines(d, 60, 170, [('G1: chốt bộ 3  >  thành đôi  >  màu mới', INK, True),
                       ('G2: chốt bộ 3 trước; thành đôi = màu mới, trừ khi khay còn ≤ 3 ô trống', INK, True),
                       ('bừa: chọn ngẫu nhiên trong các xe có mắt (giả lập người sơ ý)', INK, True),
                       ('Cùng hạng thì chọn ngẫu nhiên trong hạng đó.', MUTE)], size=19, gap=14)
    v.hold(img, 7)

    tray = ['R', 'B']
    cands = ['B', 'G']

    def turn(hl, cap, ranks):
        img, d = frame(T, 'một lượt', cap)
        mix_bar(d, hl)
        tray_row(d, 60, 200, tray, 7, 46, 'Khay (còn 5 ô trống)')
        d.text((520, 174), 'Xe có mắt trên bãi', font=FB[16], fill=INK)
        for i, ch in enumerate(cands):
            x = 520 + i * 170
            draw_car(d, x, 200, 56, ch, True)
            col, s = ranks[i]
            d.text((x + 66, 214), s, font=FB[17], fill=col)
        v.hold(img, 6)

    turn('G1', 'Xúc xắc ra G1: xanh dương thành đôi (khay có 1 xanh dương) xếp trên màu mới → chọn xanh dương.',
         [(GREEN, 'thành đôi\n← chọn'), (MUTE, 'màu mới')])
    turn('G2', 'Xúc xắc ra G2: khay còn 5 ô trống (> 3) nên thành đôi và màu mới ngang nhau → chọn ngẫu nhiên '
               'một trong hai.', [(BLUE, 'ngang\nnhau'), (BLUE, 'ngang\nnhau')])
    turn('bừ', 'Xúc xắc ra bừa: chọn ngẫu nhiên trong mọi xe có mắt, không nhìn khay.',
         [(GREY, 'ngẫu\nnhiên'), (GREY, 'ngẫu\nnhiên')])

    def dots(rate, seed, label):
        rng = random.Random(seed)
        res = [rng.random() < rate for _ in range(1000)]
        for upto in range(100, 1001, 100):
            wins = sum(res[:upto])
            img, d = frame(T, f'{upto}/1000 ván', 'Mỗi chấm = 1 ván. Xanh = thắng, đỏ = thua. (số minh họa)'
                           if upto < 1000 else f'{label}: thắng {wins}/1000 = {wins / 10:.1f}%. (số minh họa)')
            for i in range(upto):
                x, y = 60 + (i % 50) * 17, 80 + (i // 50) * 16
                d.ellipse((x, y, x + 12, y + 12), fill=(34, 197, 94) if res[i] else (239, 68, 68))
            d.text((60, 410), f'{label} · đã chơi {upto} ván · thắng {wins} · tỉ lệ {wins / upto * 100:.0f}%',
                   font=FB[17], fill=INK)
            v.hold(img, 0.5 if upto < 1000 else 3.5)
        return sum(res) / 10

    a = dots(0.85, 7, 'Bot trộn 70/20/10')
    b = dots(0.40, 3, 'Bot bừa (mốc so sánh)')

    img, d = frame(T, 'kết quả', 'Tỉ lệ thắng của bot trộn là con số chính để xếp thang. Tỉ lệ càng thấp, '
                                 'màn càng khó. (số minh họa)')
    for i, (s, val, col) in enumerate((('Bot trộn 70/20/10', a, (22, 163, 74)), ('Bot bừa (mốc)', b, GREY))):
        y = 110 + i * 90
        d.text((60, y + 10), s, font=FB[19], fill=INK)
        d.rectangle((280, y, 280 + 560 * val / 100, y + 48), fill=col)
        d.text((290 + 560 * val / 100, y + 10), f'{val:.1f}%', font=FB[19], fill=INK)
    lines(d, 60, 310, [('Bot không phải người: chỉ tin THỨ TỰ khó dễ giữa các màn,', INK, True),
                       ('không tin con số % tuyệt đối. Người chơi thử dùng để hiệu chỉnh.', MUTE)])
    v.hold(img, 6)
    v.close()


# ---------- D1: khóa trạng thái ----------

def video_key():
    v = Video('9_d1_khoa_bitmask.mp4')
    intro(v, [], 'DO TA THÊM', GREY,
          'Video gốc KHÔNG cho thấy cách máy tìm lời giải. Khóa trạng thái là công cụ do ta thêm cho D1.', 4)
    cars = 'RGRBGR'

    def scene(title, taken, cap, side, hl=None, sec=4.5, outline_id=None):
        img, d = frame(title, cap=cap)
        d.text((40, 70), 'Bãi', font=FB[16], fill=INK)
        for i, ch in enumerate(cars):
            x = 40 + i * 62
            if i in taken:
                d.rounded_rectangle((x + 4, 98, x + 56, 150), radius=10, fill=(226, 232, 240))
                text_c(d, x + 30, 112, f'#{i}', FB[14], MUTE)
            else:
                draw_car(d, x, 94, 60, ch, True, i)
            if i == outline_id:
                outline(d, x, 94, 60, ORANGE)
        d.text((40, 180), 'CarSetKey: mỗi xe một bit, vị trí bit = car.id', font=FB[16], fill=INK)
        for b in range(6):
            i = 5 - b
            x = 40 + b * 58
            on = i in taken
            d.text((x + 8, 208), f'bit {i}', font=F[13], fill=BLUE)
            d.rounded_rectangle((x, 228, x + 50, 272), radius=6, fill=(254, 215, 170) if on else WHITE,
                                outline=ORANGE if i == hl else LINE, width=3 if i == hl else 1)
            text_c(d, x + 25, 234, '1' if on else '0', FB[22], ORANGE if on else MUTE)
        ids = ', '.join(f'#{i}' for i in sorted(taken)) or 'chưa lấy xe nào'
        d.text((40, 290), f'khóa = {{{ids}}}', font=FB[20], fill=INK)
        lines(d, 430, 70, side, size=17, gap=8)
        v.hold(img, sec)

    T = 'D1 · Khóa trạng thái: "xe nào đã lấy" thành một khóa'
    scene(T, set(), 'Solver thử rất nhiều thứ tự lấy xe. Nhiều thứ tự dẫn tới CÙNG một ván. Cần một KHÓA cho mỗi ván.',
          [('D1 = DFS + quay lui + bảng ghi nhớ', INK, True), ('Bảng ghi nhớ deadStates lưu các khóa', MUTE),
           ('"ván này đã thử với khay k ô, thua".', MUTE)], sec=5)
    scene(T, set(), 'Ván mới: chưa lấy xe nào, mọi bit bằng 0.',
          [('Mỗi xe một bit', INK, True), ('bit = 1: xe đó đã lấy', MUTE), ('bit = 0: xe còn trên bãi', MUTE),
           ('car.id là số 0..n−1 nên dùng làm vị trí bit.', MUTE)])
    scene(T, {1}, 'Lấy xe #1 → childKey = key.With(1): bật bit 1, các bit khác giữ nguyên.',
          [('Lấy xe #1', INK, True), ('childKey = key.With(car.id);', BLUE)], hl=1, outline_id=1)
    scene(T, {1, 3}, 'Lấy tiếp xe #3 → bật bit 3. Khóa {#1, #3} nghĩa là đã lấy #1 và #3.',
          [('Lấy tiếp xe #3', INK, True), ('childKey = key.With(3);', BLUE)], hl=3, outline_id=3)
    T2 = 'Hai thứ tự khác nhau → cùng một khóa'
    scene(T2, {1, 3}, 'Bật bit không quan tâm thứ tự: cùng tập xe đã lấy thì cùng một khóa.',
          [('Đường A: lấy #1 rồi #3', INK, True), ('Đường B: lấy #3 rồi #1', INK, True),
           ('Cùng khóa {#1, #3} → cùng một ván', GREEN, True),
           ('(khay, hộp đã mở, hầm đã nhả mấy xe đều suy ra được từ tập xe đã lấy)', MUTE)], sec=5.5)
    scene('Đường A thua → ghi khóa vào deadStates', {1, 3}, 'Quay lui, nhưng nhớ lại: "khóa {#1, #3}, khay k ô: thua".',
          [('Mọi nhánh sau {#1, #3} đều đầy khay', INK), ('deadStates.Add(childKey);', BLUE),
           ('deadStates = { {#1, #3} }', INK, True)], sec=5)
    scene('Đường B tới cùng khóa → tra bảng, bỏ qua', {1, 3}, 'Không giải lại phần đã biết là thua: cắt bỏ cả cây con.',
          [('if (deadStates.Contains(childKey))', BLUE), ('    continue;   // bỏ qua cả nhánh', BLUE),
           ('Tra HashSet: O(1) trung bình.', MUTE), ('Tra khóa TRƯỚC khi chép ván (Clone).', MUTE)], sec=5.5)

    # 128 bit
    T3 = 'Vì sao tối đa 128 xe: khóa là hai ulong'
    for step in range(3):
        img, d = frame(T3, cap=['Một ulong chỉ có 64 bit, chỉ đủ cho 64 xe.',
                                'CarSetKey ghép hai ulong: lo giữ xe #0..#63, hi giữ xe #64..#127.',
                                'Xe #70 → bit 70 − 64 = 6 của hi. Hết 128 bit nên B1 giới hạn 128 xe một màn.'][step])
        for k, (nm, on) in enumerate((('lo  (xe #0..#63)', {1, 3}), ('hi  (xe #64..#127)', {6} if step == 2 else set()))):
            if step == 0 and k == 1:
                continue
            y = 110 + k * 110
            d.text((40, y - 30), nm, font=FB[17], fill=INK)
            for b in range(64):
                i = 63 - b
                x = 40 + b * 13.5
                d.rectangle((x, y, x + 11, y + 40), fill=(251, 146, 60) if i in on else WHITE, outline=LINE)
            for i in (63, 32, 0):
                d.text((40 + (63 - i) * 13.5 - 2, y + 46), f'bit {i}', font=F[12], fill=MUTE)
        if step == 2:
            d.text((40, 360), 'key.With(id): id < 64 → bật bit id của lo; còn lại → bật bit id − 64 của hi',
                   font=F[17], fill=BLUE)
        v.hold(img, 5)

    img, d = frame('Tóm lại', cap='Tên chuẩn: bitmask state encoding cho transposition table (bảng ghi nhớ).')
    lines(d, 60, 90, [('Bước tạo khóa trong D1 (Solver)', INK, True),
                      ('1. Lấy xe → childKey = key.With(car.id)', INK),
                      ('2. childKey có trong deadStates → bỏ qua', INK),
                      ('3. Nhánh thua hết → deadStates.Add(childKey)', INK),
                      ('CarSetKey 128 bit = hai ulong → tối đa 128 xe (B1 kiểm tra).', MUTE)], size=20, gap=14)
    v.hold(img, 6)
    v.close()


ALL = {'a1': video_a1, 'a2': video_a2, 'b1': video_b1, 'e2': video_e2, 'key': video_key}

if __name__ == '__main__':
    for k in (sys.argv[1:] or ALL):
        ALL[k]()
        print('xong', k)
