using System;
using System.Collections.Generic;

namespace Buoi3_Stack_Queue
{
    // Ôn tập - Bài 6: Mô phỏng hệ thống in (Queue - FIFO)
    internal class TH06
    {
        static Queue<string> hangDoi = new Queue<string>();

        // Thêm yêu cầu in: nhập tên tài liệu và đưa vào hàng đợi
        static void ThemYeuCauIn()
        {
            Console.Write("Nhập tên tài liệu: ");
            string ten = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ten)) { Console.WriteLine("Tên tài liệu không được để trống!"); return; }
            hangDoi.Enqueue(ten.Trim());
            Console.WriteLine("Đã thêm vào hàng đợi: " + ten.Trim());
        }

        // Xử lý yêu cầu in: lấy phần tử đầu tiên ra và xử lý
        static void XuLyYeuCauIn()
        {
            if (hangDoi.Count > 0)
                Console.WriteLine("Đang in: " + hangDoi.Dequeue());
            else
                Console.WriteLine("Không có yêu cầu in nào!");
        }

        // Hiển thị danh sách hàng đợi
        static void HienThiDanhSach()
        {
            if (hangDoi.Count == 0) { Console.WriteLine("Hàng đợi trống."); return; }
            Console.WriteLine("Danh sách yêu cầu in còn lại:");
            int stt = 1;
            foreach (string tl in hangDoi) Console.WriteLine("  " + (stt++) + ". " + tl);
        }

        public static void Run()
        {
            hangDoi.Clear();
            Console.Clear();

            while (true)
            {
                Console.WriteLine("\n=== BÀI 6: MÔ PHỎNG HỆ THỐNG IN ===");
                Console.WriteLine("1. Thêm yêu cầu in");
                Console.WriteLine("2. Xử lý yêu cầu in");
                Console.WriteLine("3. Hiển thị danh sách hàng đợi");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine();
                if (chon == "0") break;

                switch (chon)
                {
                    case "1": ThemYeuCauIn(); break;
                    case "2": XuLyYeuCauIn(); break;
                    case "3": HienThiDanhSach(); break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
                }
            }
            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
