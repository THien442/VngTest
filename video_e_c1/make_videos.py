import json, subprocess, sys, os
from PIL import Image, ImageDraw, ImageFont

W, H, FPS = 1280, 720, 20
HERE = os.path.dirname(os.path.abspath(__file__))
D = json.load(open(os.path.join(HERE, 'data_man3.json'), encoding='utf-8'))

BG = (246, 247, 249); INK = (29, 34, 48); MUTE = (107, 114, 128); LINE = (229, 231, 235)
RED = (220, 38, 38); GREEN = (22, 163, 74); BLUE = (37, 99, 235); WHITE = (255, 255, 255)
CAR = {'R': (239, 68, 68), 'G': (34, 197, 94), 'B': (59, 130, 246), 'Y': (234, 179, 8),
       'O': (249, 115, 22), 'P': (168, 85, 247)}
NAME = {'R': 'đỏ', 'G': 'xanh lá', 'B': 'xanh dương', 'Y': 'vàng'}


def font(size, bold=False):
    return ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf' if bold else 'C:/Windows/Fonts/segoeui.ttf', size)


F = {s: font(s) for s in (16, 18, 20, 22, 24, 28, 32)}
FB = {s: font(s, True) for s in (16, 18, 20, 22, 24, 28, 32, 40, 48, 64)}


class Video:
    def __init__(self, name):
        self.p = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24',
                                   '-s', f'{W}x{H}', '-r', str(FPS), '-i', '-', '-c:v', 'libx264',
                                   '-pix_fmt', 'yuv420p', '-crf', '20', os.path.join(HERE, name)],
                                  stdin=subprocess.PIPE)

    def hold(self, img, sec):
        b = img.tobytes()
        for _ in range(max(1, int(sec * FPS))):
            self.p.stdin.write(b)

    def close(self):
        self.p.stdin.close()
        self.p.wait()


def canvas(title=None, sub=None):
    img = Image.new('RGB', (W, H), BG)
    d = ImageDraw.Draw(img)
    if title:
        d.text((40, 24), title, font=FB[32], fill=INK)
    if sub:
        d.text((40, 70), sub, font=F[22], fill=MUTE)
    return img, d


def text_c(d, xy, s, f, fill=INK):
    w = d.textlength(s, font=f)
    d.text((xy[0] - w / 2, xy[1]), s, font=f, fill=fill)


def car(d, x, y, s, ch, outline=None):
    if ch in CAR:
        d.rounded_rectangle((x + 3, y + 3, x + s - 3, y + s - 3), radius=s // 5, fill=CAR[ch],
                            outline=outline or (255, 255, 255), width=4 if outline else 2)
    elif ch == 'W':
        d.rounded_rectangle((x + 3, y + 3, x + s - 3, y + s - 3), radius=s // 5, fill=WHITE,
                            outline=(148, 163, 184), width=2)
    elif ch == '?':
        d.rounded_rectangle((x + 3, y + 3, x + s - 3, y + s - 3), radius=s // 5, fill=(148, 163, 184),
                            outline=outline or WHITE, width=4 if outline else 2)
        text_c(d, (x + s / 2, y + s / 2 - 17), '?', FB[28], WHITE)


def board(d, x0, y0, snap, s=56, hi=None, label=True):
    rows = snap.split('|') if isinstance(snap, str) else snap
    for r, row in enumerate(rows):
        for c, ch in enumerate(row):
            x, y = x0 + c * s, y0 + r * s
            if ch == '#':
                d.rectangle((x, y, x + s, y + s), fill=(71, 85, 105))
            else:
                d.rectangle((x, y, x + s, y + s), fill=(226, 232, 240), outline=(203, 213, 225))
                car(d, x, y, s, ch, RED if hi == (r, c) else None)
    ey = y0 + len(rows) * s
    cols = len(rows[0])
    d.rectangle((x0, ey + 4, x0 + cols * s, ey + 34), fill=(148, 163, 184))
    if label:
        text_c(d, (x0 + cols * s / 2, ey + 6), 'LỐI RA', FB[18], WHITE)
    return ey + 34


def tray(d, x0, y0, cars, cap, s=52, hot=False, label=None):
    for i in range(cap):
        x = x0 + i * (s + 6)
        last = i == cap - 1 and len(cars) >= cap - 1
        d.rounded_rectangle((x, y0, x + s, y0 + s), radius=8, fill=WHITE,
                            outline=RED if (hot and last) else (148, 163, 184), width=3)
        if i < len(cars):
            car(d, x, y0, s, cars[i])
    for i in range(cap, len(cars)):
        x = x0 + i * (s + 6)
        d.rounded_rectangle((x, y0, x + s, y0 + s), radius=8, outline=RED, width=3)
        car(d, x, y0, s, cars[i])
    if label:
        d.text((x0, y0 - 30), label, font=FB[20], fill=INK)


def insert_group(t, ch):
    i = t.rfind(ch)
    return t + ch if i < 0 else t[:i + 1] + ch + t[i + 1:]


def chip(d, x, y, s, on, color):
    w = d.textlength(s, font=FB[22]) + 28
    d.rounded_rectangle((x, y, x + w, y + 40), radius=10, fill=color if on else WHITE,
                        outline=color, width=3)
    d.text((x + 14, y + 6), s, font=FB[22], fill=WHITE if on else color)
    return x + w + 12


def title_card(v, big, line2, sec=3.5):
    img, d = canvas()
    text_c(d, (W / 2, 260), big, FB[48])
    text_c(d, (W / 2, 340), line2, F[28], MUTE)
    v.hold(img, sec)


def video_e1():
    v = Video('1_e1_dinh_khay.mp4')
    title_card(v, 'E1 · Đỉnh khay', 'Câu hỏi: khay cần ÍT NHẤT bao nhiêu ô thì màn này còn thắng được?')

    def order_scene(order, tag, best_note):
        t, counts = '', []
        for step in range(len(order) + 1):
            for phase in ((0,) if step == 0 else (0, 1)):
                img, d = canvas('Đếm xe trong khay theo một thứ tự lấy xe',
                                'Đếm lúc xe VỪA VÀO, trước khi bộ 3 biến mất')
                d.text((40, 130), tag, font=FB[24], fill=INK)
                for i, ch in enumerate(order):
                    car(d, 60 + i * 64, 175, 56, ch, RED if i == step - 1 else None)
                    text_c(d, (88 + i * 64, 236), f'lượt {i + 1}', F[16], MUTE)
                if step > 0 and phase == 0:
                    cur = insert_group(t, order[step - 1])
                    shown = cur
                    counts_now = counts + [len(cur)]
                else:
                    shown = t
                    counts_now = counts
                tray(d, 60, 320, shown, 7, label='Khay')
                gx, gy = 600, 500
                d.text((gx, 130), 'Số xe lúc vừa vào', font=FB[22], fill=INK)
                for i, n in enumerate(counts_now):
                    peak = n == max(counts_now)
                    d.rectangle((gx + i * 70, gy - n * 70, gx + i * 70 + 50, gy), fill=RED if peak else BLUE)
                    text_c(d, (gx + i * 70 + 25, gy - n * 70 - 30), str(n), FB[22], INK)
                    text_c(d, (gx + i * 70 + 25, gy + 6), f'{i + 1}', F[16], MUTE)
                d.line((gx - 10, gy, gx + 430, gy), fill=INK, width=2)
                if step == len(order) and phase == 1:
                    d.text((60, 430), f'Đỉnh của thứ tự này = {max(counts)}', font=FB[32], fill=RED)
                    d.text((60, 480), best_note, font=F[24], fill=MUTE)
                v.hold(img, 1.0 if phase == 0 else 0.7)
                if step > 0 and phase == 0:
                    cur = insert_group(t, order[step - 1])
                    counts.append(len(cur))
                    for ch in set(cur):
                        if cur.count(ch) >= 3:
                            cur = cur.replace(ch, '')
                    t = cur
        v.hold(img, 2.5)

    order_scene('RGRRGG', 'Thứ tự A: đỏ, xanh, đỏ, đỏ, xanh, xanh', 'Lượt 4 có 4 xe cùng lúc')
    order_scene('RRRGGG', 'Thứ tự B: đỏ, đỏ, đỏ, xanh, xanh, xanh', 'Thứ tự B tốt hơn A')
    img, d = canvas('Đỉnh khay = mức THẤP NHẤT trên mọi thứ tự lấy xe')
    d.text((60, 160), 'Thứ tự A → đỉnh 4', font=F[32], fill=INK)
    d.text((60, 210), 'Thứ tự B → đỉnh 3', font=F[32], fill=INK)
    d.text((60, 280), 'Đỉnh khay của bãi này = 3', font=FB[40], fill=RED)
    d.text((60, 360), 'Bãi thật có rất nhiều thứ tự. Không thể thử tay hết,', font=F[28], fill=MUTE)
    d.text((60, 400), 'nên để Solver (D1) trả lời câu hỏi có/không.', font=F[28], fill=MUTE)
    v.hold(img, 5)

    solve = D['solve']
    start = D['order'][0][0]
    for upto in range(len(solve) + 1):
        img, d = canvas('Màn 3 thật: hỏi Solver lần lượt k = 3, 4, 5…',
                        '"Khay k ô có cách nào thắng không?" — k đầu tiên trả lời CÓ là đỉnh khay')
        board(d, 60, 130, start)
        for i, (k, out, states) in enumerate(solve[:upto]):
            y = 160 + i * 90
            won = out == 'Won'
            d.text((440, y), f'Khay {k} ô?', font=FB[32], fill=INK)
            d.text((640, y), 'CÓ, thắng được' if won else 'KHÔNG', font=FB[32], fill=GREEN if won else RED)
            d.text((640, y + 44), f'Solver thử {states} nước', font=F[20], fill=MUTE)
        if upto == len(solve):
            d.text((440, 460), 'Đỉnh khay màn 3 = 5', font=FB[40], fill=RED)
            d.text((440, 520), 'Giờ xem cách thắng Solver tìm được với khay 5 ô', font=F[24], fill=MUTE)
        v.hold(img, 2.2 if upto < len(solve) else 4)

    steps = D['order']
    t, counts = '', []
    for i in range(1, len(steps)):
        prev = steps[i - 1][0]
        snap, r, c, after, entered, color = steps[i]
        cur = insert_group(t, color)
        for phase, (bsnap, hi, shown) in enumerate(((prev, (r, c), t), (prev, (r, c), cur), (snap, None, after))):
            img, d = canvas('Cách thắng với khay 5 ô (Solver tìm ra)',
                            f'Lượt {i}/{len(steps) - 1}: lấy xe {NAME[color]}')
            board(d, 60, 130, bsnap, hi=hi)
            tray(d, 440, 170, shown, 5, label='Khay 5 ô')
            cn = counts + ([entered] if phase >= 1 else [])
            gx, gy = 440, 600
            d.text((gx, 290), 'Số xe lúc vừa vào, từng lượt', font=FB[20], fill=INK)
            d.line((gx, gy - 5 * 50, gx + 18 * 42, gy - 5 * 50), fill=RED, width=1)
            d.text((gx + 18 * 42 + 8, gy - 5 * 50 - 14), '5', font=FB[20], fill=RED)
            for j, n in enumerate(cn):
                d.rectangle((gx + j * 42, gy - n * 50, gx + j * 42 + 30, gy), fill=RED if n == 5 else BLUE)
            d.line((gx - 6, gy, gx + 18 * 42, gy), fill=INK, width=2)
            v.hold(img, (0.35, 0.45, 0.35)[phase])
        counts.append(entered)
        t = after
    d.text((440, 640), 'Lên tới 5 nhưng không vượt 5 → khay 5 ô là đủ', font=FB[24], fill=RED)
    v.hold(img, 4)
    v.close()


def video_e2():
    v = Video('2_e2_ty_le_thang.mp4')
    title_card(v, 'E2 · Tỉ lệ thắng', 'Cho bot chơi 1000 ván màn 3 (khay 7 ô), đếm số ván thắng')
    img, d = canvas('Mỗi lượt, bot tung xúc xắc chọn cách đi')
    rows = [('70%', 'G1', BLUE, 'Ưu tiên: chốt bộ 3 > thành đôi > màu mới'),
            ('20%', 'G2', (124, 58, 237), 'Chốt bộ 3 trước; còn lại ngang nhau (khay gần đầy thì thành đôi trước)'),
            ('10%', 'Bừa', (234, 88, 12), 'Bốc đại một xe có mắt')]
    for i, (p, n, col, desc) in enumerate(rows):
        y = 160 + i * 110
        d.text((60, y), p, font=FB[48], fill=col)
        chip(d, 200, y + 10, n, True, col)
        d.text((320, y + 14), desc, font=F[24], fill=INK)
    d.text((60, 520), 'Bot chỉ thấy xe có mắt; không biết trước màu trong hộp "?"', font=F[24], fill=MUTE)
    v.hold(img, 7)

    modes = {'G1': BLUE, 'G2': (124, 58, 237), 'R': (234, 88, 12)}
    games = D['botTrace']
    lost = next(g for g in games if not g['won'])
    won = next(g for g in games if g['won'])
    for g, title, speed in ((lost, 'Một ván THUA', 1.0), (won, 'Một ván THẮNG', 0.55)):
        st = g['steps']
        t = ''
        for i in range(1, len(st)):
            prev = st[i - 1][0]
            snap, r, c, after, mode = st[i]
            color = prev.split('|')[r][c]
            cur = insert_group(t, color)
            for phase, (bsnap, hi, shown) in enumerate(((prev, (r, c), t), (prev, (r, c), cur), (snap, None, after))):
                img, d = canvas(f'{title} (khay 7 ô)', f'Lượt {i}: xúc xắc ra {"bừa" if mode == "R" else mode}, lấy xe {NAME[color]}')
                board(d, 60, 130, bsnap, hi=hi)
                x = 440
                for m, lab in (('G1', 'G1 70%'), ('G2', 'G2 20%'), ('R', 'Bừa 10%')):
                    x = chip(d, x, 140, lab, m == mode, modes[m])
                tray(d, 440, 280, shown, 7, hot=True, label='Khay 7 ô')
                if i == len(st) - 1 and phase == 2:
                    if g['won']:
                        d.text((440, 400), 'Bãi trống → THẮNG', font=FB[40], fill=GREEN)
                    else:
                        d.text((440, 400), 'Khay đầy, không có bộ 3 → THUA', font=FB[40], fill=RED)
                v.hold(img, (0.4, 0.5, 0.4)[phase] * speed)
        v.hold(img, 3)

    res = D['games']
    cell, cols = 22, 40
    x0, y0 = 60, 150
    for n in list(range(0, 50, 5)) + list(range(50, 1001, 25)):
        img, d = canvas('Chạy 1000 ván, mỗi ván một seed khác (0, 1, 2, … 999)',
                        'Mỗi ô là một ván: xanh = thắng, đỏ = thua')
        for i in range(n):
            x, y = x0 + (i % cols) * cell, y0 + (i // cols) * cell
            d.rectangle((x, y, x + cell - 3, y + cell - 3), fill=GREEN if res[i] == '1' else RED)
        wins = res[:n].count('1')
        d.text((960, 200), f'Đã chơi: {n}', font=FB[28], fill=INK)
        d.text((960, 250), f'Thắng: {wins}', font=FB[28], fill=GREEN)
        if n:
            d.text((960, 310), f'{wins / n:.1%}'.replace('.', ','), font=FB[64], fill=INK)
        if n == 1000:
            d.text((960, 420), 'Tỉ lệ thắng màn 3', font=F[24], fill=MUTE)
            d.text((960, 455), 'Mục tiêu ~70%', font=F[24], fill=MUTE)
        v.hold(img, 0.12 if n < 1000 else 5)
    v.close()


def video_c1():
    v = Video('3_c1_chon_cach_to.mp4')
    title_card(v, 'C1 · Chọn cách tô màu', 'Cùng một bãi, tô màu khác nhau thì khó dễ khác nhau. Máy thử 200 cách rồi chọn.')
    grid = D['grid']
    pool = list('RRRRRRGGGGGGBBBYYY')
    img, d = canvas('Bước 1: lập túi màu', 'Màn 3 có 18 xe, 4 màu. Mỗi màu phải chia hết cho 3 → chia đều theo bộ 3')
    for i, ch in enumerate(pool):
        car(d, 60 + i * 62, 160, 56, ch)
    d.text((60, 260), '6 bộ 3 cho 4 màu: đỏ 2 bộ, xanh lá 2 bộ, xanh dương 1 bộ, vàng 1 bộ', font=F[24], fill=INK)
    v.hold(img, 5)

    swaps = D['swaps166']
    arr = pool[:]
    for step, j in enumerate(swaps):
        i = len(arr) - 1 - step
        for phase in (0, 1):
            img, d = canvas('Bước 2: xáo túi màu bằng Fisher–Yates, seed = 166',
                            'Từ ô cuối lùi về đầu: bốc ngẫu nhiên một ô j từ đầu tới ô đang xét, đổi chỗ')
            if phase == 1:
                arr[i], arr[j] = arr[j], arr[i]
            for k, ch in enumerate(arr):
                car(d, 60 + k * 62, 200, 56, ch, RED if k in (i, j) else None)
                if k > i:
                    d.line((60 + k * 62 + 6, 266, 60 + k * 62 + 50, 266), fill=GREEN, width=4)
            text_c(d, (60 + i * 62 + 28, 160), 'ô xét', F[18], RED)
            text_c(d, (60 + j * 62 + 28, 280), f'j = {j}', F[18], RED)
            d.text((60, 310), 'Viền đỏ = hai ô đổi chỗ; gạch xanh = ô đã chốt, không đụng lại', font=F[22], fill=INK)
            d.text((60, 350), 'Cùng seed thì xáo ra y hệt → ghi seed là đủ để tái tạo cách tô', font=F[24], fill=MUTE)
            v.hold(img, 0.45 if phase == 0 else 0.35)
    v.hold(img, 1.5)

    cells = [(r, c) for r in range(len(grid)) for c in range(len(grid[0])) if grid[r][c] in 'C?']
    for n in range(len(cells) + 1):
        img, d = canvas('Bước 3: đổ màu vào các ô xe theo thứ tự đọc (trái → phải, trên → dưới)',
                        'Ô hộp "?" cũng nhận màu (xe giấu trong hộp). Có hầm thì xe trong hầm nhận màu sau cùng')
        for idx, ch in enumerate(arr):
            if idx >= n:
                car(d, 60 + idx * 62, 140, 56, ch)
        snap = [''.join(arr[cells.index((r, c))] if (r, c) in cells[:n] else ('W' if ch == 'C' else ch)
                        for c, ch in enumerate(row)) for r, row in enumerate(grid)]
        board(d, 460, 240, snap)
        v.hold(img, 0.3)
    v.hold(img, 2.5)

    img, d = canvas('Seed khác → cách tô khác → độ khó khác', 'Cùng một bãi màn 3')
    for i, (sd, key) in enumerate(((0, 'assign0'), (1, 'assign1'), (166, 'assign166'))):
        x = 80 + i * 400
        text_c(d, (x + 140, 120), f'seed {sd}', FB[28])
        board(d, x, 170, D[key])
        tr = next(t for t in D['trials'] if t[0] == sd)
        s = f'đỉnh khay {tr[1]}' + (f', thắng {tr[2]:.1%}'.replace('.', ',') if tr[2] >= 0 else '')
        text_c(d, (x + 140, 560), s, FB[24], RED if tr[1] == 5 else INK)
    v.hold(img, 6)

    trials = D['trials']
    pc = {3: (148, 163, 184), 4: BLUE, 5: RED}
    for n in list(range(0, 200, 8)) + [200]:
        img, d = canvas('Bước 4: thử 200 seed, mỗi seed đo đỉnh khay (E1, nhanh)',
                        'Mục tiêu màn 3: đỉnh khay 5, tỉ lệ thắng ~70%')
        for i in range(n):
            sd, pk, _ = trials[i]
            x, y = 60 + (i % 25) * 46, 150 + (i // 25) * 46
            d.rounded_rectangle((x, y, x + 40, y + 40), radius=6, fill=pc.get(pk, INK))
            text_c(d, (x + 20, y + 6), str(pk), FB[20], WHITE)
        cnt = {p: sum(1 for t in trials[:n] if t[1] == p) for p in (3, 4, 5)}
        for i, p in enumerate((3, 4, 5)):
            d.text((60 + i * 260, 540), f'đỉnh {p}: {cnt[p]} seed', font=FB[28], fill=pc[p])
        v.hold(img, 0.15 if n < 200 else 3)
    d.text((60, 600), 'Chỉ giữ 35 seed có đúng đỉnh 5. Các seed khác bỏ, không cần đo tiếp.', font=FB[24], fill=RED)
    v.hold(img, 4)

    hits = [t for t in trials if t[1] == 5]
    best = D['best']
    ax0, ax1, ay = 80, 1200, 420
    for n in list(range(0, len(hits) + 1)):
        img, d = canvas('Bước 5: chỉ 35 seed đó mới đo tỉ lệ thắng (E2, 1000 ván mỗi seed)',
                        'Giữ seed có tỉ lệ thắng gần 70% nhất; bằng nhau thì lấy seed nhỏ hơn')
        d.line((ax0, ay, ax1, ay), fill=INK, width=3)
        for p in range(0, 101, 10):
            x = ax0 + (ax1 - ax0) * p / 100
            d.line((x, ay - 6, x, ay + 6), fill=INK, width=2)
            text_c(d, (x, ay + 12), f'{p}%', F[18], MUTE)
        tx = ax0 + (ax1 - ax0) * 0.7
        d.line((tx, 160, tx, ay), fill=GREEN, width=3)
        text_c(d, (tx, 130), 'mục tiêu 70%', FB[22], GREEN)
        stack = {}
        for sd, pk, wr in hits[:n]:
            x = ax0 + (ax1 - ax0) * wr
            b = int(wr * 100) // 3
            lvl = stack.get(b, 0)
            stack[b] = lvl + 1
            y = ay - 26 - lvl * 26
            isbest = n == len(hits) and sd == best
            d.ellipse((x - 10, y - 10, x + 10, y + 10), fill=RED if isbest else BLUE,
                      outline=INK if isbest else None, width=3)
        if n == len(hits):
            bx = ax0 + (ax1 - ax0) * D['bestRate']
            d.text((bx - 260, 520), f'Chọn seed {best}: thắng {D["bestRate"]:.1%}'.replace('.', ','),
                   font=FB[32], fill=RED)
            d.text((80, 590), 'Bước 6: ghi màu của seed này vào file màn (Level03.asset)', font=FB[24], fill=INK)
        v.hold(img, 0.12 if n < len(hits) else 6)
    v.close()


if __name__ == '__main__':
    which = sys.argv[1:] or ['e1', 'e2', 'c1']
    if 'e1' in which: video_e1()
    if 'e2' in which: video_e2()
    if 'c1' in which: video_c1()
