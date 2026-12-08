# Buoi04_Cay – Bài tập Cây nhị phân (C#)
- **Họ tên:** ĐÀO ANH KHOA
- **MSV:** 12425035 
 các bài đã làm 

Bài thực hành về **cây nhị phân tìm kiếm (BST)** bằng C# (Console App, .NET Framework 4.7.2).
Gồm 2 phần: Bài tập áp dụng (Bài 1 – 8) và Bài tập tự thực hành (TH3 – TH8).

## Cấu trúc cây mẫu

Cây được tạo bằng cách chèn lần lượt các giá trị: `50, 30, 70, 20, 40, 60, 80, 24, 35`

```
              50
            /    \
          30      70
         /  \    /  \
       20   40  60   80
         \  /
         24 35
```

## Cấu trúc dự án

```
Buoi04_Cay/
├── Buoi04_Cay.slnx
├── Buoi04_Cay.csproj
├── App.config
├── Program.cs
└── Properties/
    └── AssemblyInfo.cs
```

## Cách chạy

1. Mở `Buoi04_Cay.slnx` bằng Visual Studio.
2. Nhấn `F5` (hoặc `Ctrl + F5`) để chạy.

## Kết quả chạy

```
================ PHẦN 1: BÀI TẬP ÁP DỤNG (1 - 8) ================

--- Bài 1: Đếm số nút trên cây nhị phân ---
Số nút: 9

--- Bài 2: Tính tổng giá trị các nút ---
Tổng giá trị: 409

--- Bài 3: Hiển thị giá trị các nút ---
Các nút: 50 30 20 24 40 35 70 60 80 

--- Bài 4: Hiển thị giá trị các nút chẵn ---
Các nút chẵn: 50 30 20 24 40 70 60 80 

--- Bài 5: Đếm số nút có giá trị chẵn ---
Số nút chẵn: 8

--- Bài 6: Đếm số con của một nút (ví dụ nút 30 và nút 20) ---
Số con của nút 30: 2
Số con của nút 20: 1

--- Bài 7: Hiển thị các nút trên cây con trái ---
Cây con trái: 30 20 24 40 35 

--- Bài 8: Duyệt cây nhị phân theo các thứ tự ---
NLR: 50 30 20 24 40 35 70 60 80 
LNR: 20 24 30 35 40 50 60 70 80 
LRN: 24 20 35 40 30 60 80 70 50 

================ PHẦN 2: BÀI TẬP TỰ THỰC HÀNH (TH3 - TH8) ================

--- TH3: Count(T) - Đếm tổng số nút ---
Tổng số nút: 9

--- TH4: Duyệt cây NLR, LNR, LRN ---
NLR (Pre-order):  50 30 20 24 40 35 70 60 80 
LNR (In-order):   20 24 30 35 40 50 60 70 80 
LRN (Post-order): 24 20 35 40 30 60 80 70 50 

--- TH5: Sum(T) - Tính tổng giá trị các nút ---
Tổng giá trị: 409

--- TH6: PrintEven(T) - In các giá trị chẵn (NLR) ---
Các giá trị chẵn: 50 30 20 24 40 70 60 80 

--- TH7: CountEven(T) - Đếm số nút có giá trị chẵn ---
Số nút chẵn: 8

--- TH8: PrintLeftSubtree(T) - In cây con trái của gốc (LNR) ---
Cây con trái (LNR): 20 24 30 35 40 

Nhấn phím bất kỳ để thoát...
```

## Tóm tắt các bài

| Bài | Chức năng | Kết quả |
|-----|-----------|---------|
| Bài 1 / TH3 | Đếm số nút | 9 |
| Bài 2 / TH5 | Tổng giá trị các nút | 409 |
| Bài 3 | Hiển thị các nút (NLR) | `50 30 20 24 40 35 70 60 80` |
| Bài 4 / TH6 | Hiển thị các nút chẵn | `50 30 20 24 40 70 60 80` |
| Bài 5 / TH7 | Đếm số nút chẵn | 8 |
| Bài 6 | Số con của nút 30 / nút 20 | 2 / 1 |
| Bài 7 | Cây con trái (NLR) | `30 20 24 40 35` |
| Bài 8 / TH4 | Duyệt NLR, LNR, LRN | xem kết quả ở trên |
| TH8 | Cây con trái (LNR) | `20 24 30 35 40` |

## Ghi chú

- **NLR** (Pre-order): Nút → Trái → Phải
- **LNR** (In-order): Trái → Nút → Phải (với BST cho ra dãy tăng dần)
- **LRN** (Post-order): Trái → Phải → Nút
