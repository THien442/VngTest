# Bản đồ: Cấu trúc code Unity (bước 2)

## Đích đến

Chốt project đặt ở đâu, code chia thành những phần/lớp nào, kiểm thử ra sao, việc nào làm bằng CLI, việc nào bằng Coplay.

## Đã chốt

- **V1 – Project Unity đặt ở gốc repo** `S:\VngTest` (người dùng chốt 16/12).
  Unity 6000.0.37f1 tại `S:\Unityz\UnityVersions\6000.0.37f1\Editor\Unity.exe`, đã có Android build support. Thêm `.gitignore` chuẩn Unity; `_nhap_web_cu/` vẫn không vào repo.

- **V4 – Chia việc CLI / Coplay** (người dùng chốt 16/12).

  | Việc | Làm bằng |
  |---|---|
  | Viết code C# | Sửa file trực tiếp |
  | Scene, prefab, giao diện, chụp màn hình kiểm tra | Coplay (cần Unity Editor đang mở) |
  | Chạy test, build APK | Unity CLI chạy nền; phải đóng Editor vì Unity không mở một project hai lần |

  Khi Editor đang mở thì chạy test bằng Test Runner trong Editor.

## Chưa rõ

- V2: chia lớp theo OOP (đang soạn lại theo yêu cầu người dùng).
- V3: cách kiểm thử (người dùng hỏi có cách khác không).
