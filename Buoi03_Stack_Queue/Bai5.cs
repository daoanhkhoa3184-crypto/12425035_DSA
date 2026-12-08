using System;
using System.Collections.Generic;
using System.Threading;

namespace Buoi3_Stack_Queue
{
    // Bài 5: Mô phỏng đường truyền dữ liệu (Queue), có tùy chọn độ trễ và mất gói
    internal class Bai5
    {
        class GoiTin
        {
            public int Id;
            public string DuLieu;
        }

        static Queue<GoiTin> duongTruyen = new Queue<GoiTin>();
        static Random rnd = new Random();
        static int demId = 0;
        static bool cheDoLoi = false; // bật: mất gói 30% khi gửi, có độ trễ khi nhận

        static void Gui(string duLieu)
        {
            demId++;
            GoiTin g = new GoiTin();
            g.Id = demId;
            g.DuLieu = duLieu;

            if (cheDoLoi && rnd.Next(100) < 30)
            {
                Console.WriteLine("Gói #" + g.Id + " bị mất trên đường truyền!");
                return;
            }
            duongTruyen.Enqueue(g);
            Console.WriteLine("Đã gửi gói #" + g.Id + ": " + g.DuLieu);
        }

        static void Nhan()
        {
            if (duongTruyen.Count == 0)
            {
                Console.WriteLine("Không có gói tin nào để nhận!");
                return;
            }
            if (cheDoLoi)
            {
                Console.Write("Đang truyền");
                for (int i = 0; i < 3; i++) { Thread.Sleep(300); Console.Write("."); }
                Console.WriteLine();
            }
            GoiTin g = duongTruyen.Dequeue(); // lấy gói đến trước
            Console.WriteLine("Đã nhận gói #" + g.Id + ": " + g.DuLieu);
        }

        static void HienThi()
        {
            if (duongTruyen.Count == 0) { Console.WriteLine("Đường truyền đang trống."); return; }
            Console.WriteLine("Các gói tin đang chờ (" + duongTruyen.Count + "):");
            foreach (GoiTin g in duongTruyen)
                Console.WriteLine("  Gói #" + g.Id + ": " + g.DuLieu);
        }

        public static void Run()
        {
            duongTruyen.Clear();
            demId = 0;
            cheDoLoi = false;
            Console.Clear();

            while (true)
            {
                Console.WriteLine("\n=== BÀI 5: MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU ===");
                Console.WriteLine("1. Gửi gói tin");
                Console.WriteLine("2. Nhận gói tin");
                Console.WriteLine("3. Hiển thị các gói tin đang chờ");
                Console.WriteLine("4. Bật/tắt lỗi và độ trễ đường truyền (hiện: " + (cheDoLoi ? "BẬT" : "TẮT") + ")");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine();
                if (chon == "0") break;

                switch (chon)
                {
                    case "1":
                        Console.Write("Nhập dữ liệu gói tin (chuỗi hoặc số): ");
                        string dl = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(dl)) Console.WriteLine("Dữ liệu không được để trống!");
                        else Gui(dl.Trim());
                        break;
                    case "2": Nhan(); break;
                    case "3": HienThi(); break;
                    case "4":
                        cheDoLoi = !cheDoLoi;
                        Console.WriteLine("Đã " + (cheDoLoi ? "bật" : "tắt") + " chế độ lỗi/độ trễ.");
                        break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
                }
            }
            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
