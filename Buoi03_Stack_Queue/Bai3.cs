using System;
using System.Collections.Generic;

namespace Buoi3_Stack_Queue
{
    // Bài 3: Mô phỏng quá trình thực thi chương trình (Function Call Stack)
    internal class Bai3
    {
        // Khung ngăn xếp: thông tin của một lần gọi hàm
        class KhungNganXep
        {
            public string TenHam;
            public string ThamSo;
            public string DiaChiTraVe; // hàm đã gọi nó -> quay về đó khi kết thúc
        }

        static Stack<KhungNganXep> callStack = new Stack<KhungNganXep>();

        // Gọi hàm: đẩy khung mới vào Stack
        static void GoiHam(string tenHam, string thamSo)
        {
            KhungNganXep khung = new KhungNganXep();
            khung.TenHam = tenHam;
            khung.ThamSo = thamSo;
            khung.DiaChiTraVe = callStack.Count > 0 ? callStack.Peek().TenHam : "(hệ điều hành)";
            callStack.Push(khung);
            Console.WriteLine("-> Gọi hàm " + tenHam + "(" + thamSo + "), sẽ trả về " + khung.DiaChiTraVe);
        }

        // Kết thúc hàm: lấy khung ở đỉnh ra khỏi Stack (Main luôn ở đáy)
        static void TraVe()
        {
            if (callStack.Count <= 1)
            {
                Console.WriteLine("Đang ở Main, không còn hàm nào để trả về!");
                return;
            }
            KhungNganXep khung = callStack.Pop();
            Console.WriteLine("<- Hàm " + khung.TenHam + " kết thúc, quay về " + khung.DiaChiTraVe);
        }

        static void HienThi()
        {
            Console.WriteLine("=== CALL STACK (trên cùng là hàm đang chạy) ===");
            foreach (KhungNganXep k in callStack)
                Console.WriteLine("| " + k.TenHam + "(" + k.ThamSo + ")  -> trả về " + k.DiaChiTraVe);
            Console.WriteLine("Độ sâu Stack: " + callStack.Count);
        }

        // Demo đệ quy tính giai thừa để thấy Stack tăng rồi giảm
        static void DemoGiaiThua()
        {
            Console.Write("Nhập n (1-15): ");
            int n;
            if (!int.TryParse(Console.ReadLine(), out n) || n < 1 || n > 15)
            {
                Console.WriteLine("n không hợp lệ!");
                return;
            }

            for (int i = n; i >= 1; i--) GoiHam("GiaiThua", "n=" + i); // giai đoạn gọi
            HienThi();

            long kq = 1;
            for (int i = 1; i <= n; i++)                                // giai đoạn trả về
            {
                kq *= i;
                Console.WriteLine("GiaiThua(" + i + ") = " + kq);
                TraVe();
            }
            Console.WriteLine("Kết quả: " + n + "! = " + kq);
        }

        public static void Run()
        {
            callStack.Clear();
            KhungNganXep main = new KhungNganXep();
            main.TenHam = "Main";
            main.ThamSo = "";
            main.DiaChiTraVe = "(hệ điều hành)";
            callStack.Push(main);

            Console.Clear();
            while (true)
            {
                Console.WriteLine("\n=== BÀI 3: MÔ PHỎNG FUNCTION CALL STACK ===");
                Console.WriteLine("1. Gọi hàm");
                Console.WriteLine("2. Trả về từ hàm (kết thúc hàm)");
                Console.WriteLine("3. Hiển thị Call Stack");
                Console.WriteLine("4. Demo đệ quy tính giai thừa");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine();
                if (chon == "0") break;

                switch (chon)
                {
                    case "1":
                        Console.Write("Tên hàm: ");
                        string ten = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(ten)) { Console.WriteLine("Tên hàm không được để trống!"); break; }
                        Console.Write("Tham số (có thể để trống): ");
                        string ts = Console.ReadLine();
                        GoiHam(ten.Trim(), ts == null ? "" : ts.Trim());
                        break;
                    case "2": TraVe(); break;
                    case "3": HienThi(); break;
                    case "4": DemoGiaiThua(); break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
                }
            }
            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
