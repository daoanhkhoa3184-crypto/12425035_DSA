using System;
using System.Collections.Generic;

namespace Buoi3_Stack_Queue
{
    // Bài 4: Mô phỏng hệ thống in ấn (Queue - FIFO)
    internal class Bai4
    {
        static Queue<string> hangDoi = new Queue<string>();
        static int soThuTu = 0;

        public static void Run()
        {
            hangDoi.Clear();
            soThuTu = 0;
            Console.Clear();

            while (true)
            {
                Console.WriteLine("\n=== BÀI 4: MÔ PHỎNG HỆ THỐNG IN ẤN ===");
                Console.WriteLine("1. Thêm yêu cầu in (Enqueue)");
                Console.WriteLine("2. Xử lý yêu cầu in (Dequeue)");
                Console.WriteLine("3. Hiển thị hàng đợi in");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine();
                if (chon == "0") break;

                switch (chon)
                {
                    case "1":
                        Console.Write("Nhập tên tài liệu cần in: ");
                        string ten = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(ten)) { Console.WriteLine("Tên tài liệu không được để trống!"); break; }
                        soThuTu++;
                        hangDoi.Enqueue("#" + soThuTu + " - " + ten.Trim()); // thêm vào cuối hàng đợi
                        Console.WriteLine("Đã thêm yêu cầu in: " + ten.Trim());
                        break;
                    case "2":
                        if (hangDoi.Count > 0)
                            Console.WriteLine("Đang in: " + hangDoi.Dequeue());      // lấy từ đầu hàng đợi
                        else
                            Console.WriteLine("Không có yêu cầu in nào!");
                        break;
                    case "3":
                        if (hangDoi.Count == 0) Console.WriteLine("Hàng đợi in đang trống.");
                        else
                        {
                            Console.WriteLine("Các yêu cầu đang chờ (" + hangDoi.Count + "):");
                            int stt = 1;
                            foreach (string yc in hangDoi) Console.WriteLine("  " + (stt++) + ". " + yc);
                        }
                        break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
                }
            }
            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
