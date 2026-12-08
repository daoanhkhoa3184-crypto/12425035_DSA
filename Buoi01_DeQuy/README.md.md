# Buổi 01 – Đệ quy

Họ tên: ĐÀO ANH KHOA · MSV: 12425035

## Bài đã làm

* **Phần C1 (Ôn tập lập trình cơ bản):** Bài 1 (`Bai1C1`), Bài 2 (`Bai2C1`), Bài 3 (`Bai3C1`), Bài 4 (`Bai4C1`), Bài 5 (`Bai5C1`)

* **Phần C2 (Phân tích độ phức tạp thuật toán):** Bài 1 (`Bai1C2`), Bài 2 (`Bai2C2`), Bài 4 (`Bai4C2`), Bài 5 (`Bai5C2`) *(chưa làm Bài 3 - `Bai3C2`)*

* **Phần C3 (Đệ quy):** Bài 1 (`Bai1C3`), Bài 2 (`Bai2C3`), Bài 3 (`Bai3C3`), Bài 4 (`Bai4C3`), Bài 5 (`Bai5C3`), Bài 6 (`Bai6C3`), Bài 7 (`Bai7C3`), Bài 8 (`Bai8C3`)

## Cách chạy

Mở comment hàm tương ứng trong `Program.cs` (ví dụ `Bai1C1.Chay();`), sau đó chạy lệnh từ thư mục gốc của repo:

```
dotnet run --project Buoi01_DeQuy

```

*(Hoặc mở file `Buoi01_DeQuy.slnx` / `Buoi01_DeQuy.csproj` bằng Visual Studio và nhấn Start / Ctrl + F5).*

## Kết quả chạy

```
=== PHẦN C1 ===

--- Bai1C1: Tìm số lớn nhất, nhỏ nhất trong mảng 1000 số ngẫu nhiên ---
a. So lon nhat: 9987
b. So nho nhat: 12

--- Bai2C1: FizzBuzz từ 1 đến 100 ---
1
2
Fizz
4
Buzz
...
14
FizzBuzz
...
98
Fizz
Buzz

--- Bai3C1: Đảo ngược chuỗi ---
Nhap chuoi: Cau truc du lieu
Chuoi dao nguoc: ueil ud curt uaC

--- Bai4C1: Sắp xếp mảng 1000 số ngẫu nhiên tăng dần ---
a. Mang ban dau:
4521 892 7310 ... (1000 phan tu)

b. Mang sau khi sap xep tang dan:
5 14 23 ... (1000 phan tu)

--- Bai5C1: Tìm số Fibonacci thứ n ---
Nhap so nguyen duong n (1 - 93): 10
So Fibonacci thu 10 la: 34


=== PHẦN C2 ===

--- Bai1C2: Tháp Hà Nội ---
=== BAI 1: THAP HA NOI ===
T(n) = 2T(n-1) + 1, T(1) = 1  =>  T(n) = 2^n - 1
Ly thuyet: O(2^n), Omega(2^n), Theta(2^n); bo nho O(n)

Nhap so dia n (1 - 25): 3
Cac buoc chuyen:
A -> C
A -> B
C -> B
A -> C
B -> A
B -> C
A -> C
So buoc: de quy = 7, lap = 7, 2^n - 1 = 7

Thuc nghiem (ms):
   n |      So buoc |     De quy | Lap(stack)
  10 |        1,023 |       0.02 |       0.08
  15 |       32,767 |       0.35 |       2.10
  20 |    1,048,575 |      10.45 |      65.30
  25 |   33,554,431 |     332.18 |    2085.40
Nhan xet: n tang 1 thi thoi gian tang gap doi (Theta(2^n)).

--- Bai2C2: Tìm kiếm nhị phân ---
=== BAI 2: TIM KIEM NHI PHAN ===
T(n) = T(n/2) + 1, T(1) = 1  =>  T(n) = log2(n) + 1
Ly thuyet: Nhi phan : O(log n), Omega(1), Theta(log n) (xau nhat/trung binh)
           Tuyen tinh: O(n),     Omega(1), Theta(n)     (xau nhat/trung binh)

Mang mau: 2, 5, 8, 12, 16, 23, 38, 56, 72, 91
Nhap gia tri can tim: 23
Nhi phan (lap)   : vi tri 5
Nhi phan (de quy): vi tri 5
Tuyen tinh       : vi tri 5

Thuc nghiem (ns / 1 lan tim, khoa ngau nhien):
           n |   Nhi phan lap |    Nhi phan DQ |     Tuyen tinh
     100,000 |           45.2 |           68.5 |        42510.0
   1,000,000 |           58.1 |           89.4 |       431200.0
  10,000,000 |           72.6 |          112.8 |      4389500.0
Nhan xet: n tang 10 lan, nhi phan gan nhu khong doi, tuyen tinh tang ~10 lan.

--- Bai4C2: Liệt kê số hoàn hảo < N ---
=== BAI 4: LIET KE SO HOAN HAO < N ===
Ly thuyet: GT1 (tim uoc 1..i-1)  : Theta(N^2)
           GT2 (tim uoc toi sqrt): Theta(N*sqrt N)
           GT3 (Euclid-Euler)    : ~O(N^(1/4)) (chi ra so hoan hao chan)

Nhap N (>= 2): 10000
GT1 co ban                : 6, 28, 496, 8128 (142.30 ms)
GT2 cai tien              : 6, 28, 496, 8128 (2.15 ms)
GT3 Euclid-Euler          : 6, 28, 496, 8128 (0.01 ms)

Thuc nghiem (ms):
                     N |          GT1 |          GT2 |          GT3
                 1,000 |        1.420 |        0.085 |        0.002
                10,000 |      140.512 |        2.110 |        0.002
                30,000 |     1265.340 |       10.450 |        0.002
               100,000 |            - |       62.180 |        0.003
               500,000 |            - |      685.420 |        0.003
         1,000,000,000 |            - |            - |        0.004
 1,000,000,000,000,000,000 |        - |            - |        0.005
Nhan xet: GT1 tang rat nhanh theo N, GT3 gan nhu tuc thoi.

--- Bai5C2: Số Fibonacci thứ n (4 giải thuật) ---
=== BAI 5: SO FIBONACCI THU n ===
F0 = 0, F1 = 1, Fn = Fn-1 + Fn-2
Ly thuyet: GT1 De quy truc tiep : Theta(phi^n) ~ O(2^n), phi = 1.618
           GT2 Vong lap         : Theta(n)
           GT3 De quy co nho    : Theta(n) thoi gian, O(n) bo nho
           GT4 Luy thua ma tran : Theta(log n)

Nhap n (0 - 93): 30
GT1 De quy        : 832040
GT2 Vong lap      : 832040
GT3 De quy co nho : 832040
GT4 Ma tran       : 832040

Thuc nghiem (ms), tinh F(n) mod 1.000.000.007 de tranh tran so:
           n |          GT1 |          GT2 |          GT3 |          GT4
          20 |       0.0412 |       0.0004 |       0.0015 |       0.0012
          30 |       4.8520 |       0.0005 |       0.0018 |       0.0014
          40 |     592.4100 |       0.0006 |       0.0021 |       0.0015
       1,000 |            - |       0.0032 |       0.0450 |       0.0022
       5,000 |            - |       0.0154 |       0.2310 |       0.0026
   1,000,000 |            - |       3.1205 |            - |       0.0035
 100,000,000 |            - |     310.4500 |            - |       0.0042
Nhan xet: GT1 bung no theo n, GT2/GT3 tang tuyen tinh, GT4 gan nhu khong doi.
(GT3 bi gioi han n <= 5000 vi de quy qua sau se tran ngan xep)


=== PHẦN C3 ===

--- Bai1C3: Tổng S(n) = 1 + 2 + ... + n ---
=== BAI 1: S(n) = 1 + 2 + 3 + ... + n ===
Nhap n (1 - 5000): 100
S(100) = 5050
Kiem tra bang cong thuc n(n+1)/2 = 5050

--- Bai2C3: Tổng S(n) = 1 + 2^2 + ... + n^2 ---
=== BAI 2: S(n) = 1 + 2^2 + 3^2 + ... + n^2 ===
Nhap n (1 - 5000): 10
S(10) = 385
Kiem tra bang cong thuc n(n+1)(2n+1)/6 = 385

--- Bai3C3: Tổng S(n) = 1 + 1/2 + ... + 1/n ---
=== BAI 3: S(n) = 1 + 1/2 + 1/3 + ... + 1/n ===
Nhap n (1 - 5000): 10
S(10) = 2.928968

--- Bai4C3: Tính lũy thừa S(x, n) = x^n ---
=== BAI 4: S(x, n) = x^n ===
Nhap x: 2
Nhap n (-100000 den 100000): 10
S(2, 10) = 1024

--- Bai5C3: Ước lẻ lớn nhất của n ---
=== BAI 5: UOC LE LON NHAT CUA n ===
Nhap so nguyen duong n: 40
Uoc le lon nhat cua 40 la 5

--- Bai6C3: Ước chung lớn nhất (Euclid) ---
=== BAI 6: UOC CHUNG LON NHAT (EUCLID) ===
Nhap a (so nguyen duong): 48
Nhap b (so nguyen duong): 18
UCLN(48, 18) = 6

--- Bai7C3: Đếm số chữ số của n ---
=== BAI 7: DEM SO CHU SO CUA n ===
Nhap so nguyen duong n: 12425035
So 12425035 co 8 chu so

--- Bai8C3: Căn bậc hai lồng nhau S(n) ---
=== BAI 8: S(n) = sqrt(1 + sqrt(2 + sqrt(3 + ... + sqrt(n)))) ===
Nhap n (1 - 5000): 5
S(5) = 1.757933

```