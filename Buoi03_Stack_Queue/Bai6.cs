using System;
using System.Collections.Generic;

namespace Buoi3_Stack_Queue
{
    // Bài 6: Mô phỏng quản lý hàng đợi tại Trung tâm Dịch vụ Khách hàng / ngân hàng
    internal class Bai6
    {
        class KhachHang
        {
            public int Stt;
            public string Ten;
            public string LoaiDichVu;
            public DateTime GioDen;
        }

        static Queue<KhachHang> hangDoi = new Queue<KhachHang>();
        static int soThuTu = 0;
        static string[] dichVu = { "Giao dịch", "Tư vấn", "Khiếu nại" };

        static void KhachDen()
        {
            Console.Write("Tên khách hàng: ");
            string ten = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ten)) { Console.WriteLine("Tên không được để trống!"); return; }

            Console.WriteLine("Loại dịch vụ: 1. Giao dịch  2. Tư vấn  3. Khiếu nại");
            Console.Write("Chọn (mặc định 1): ");
            int loai;
            if (!int.TryParse(Console.ReadLine(), out loai) || loai < 1 || loai > 3) loai = 1;

            soThuTu++;
            KhachHang kh = new KhachHang();
            kh.Stt = soThuTu;
            kh.Ten = ten.Trim();
            kh.LoaiDichVu = dichVu[loai - 1];
            kh.GioDen = DateTime.Now;
            hangDoi.Enqueue(kh); // vào cuối hàng đợi
            Console.WriteLine("Khách " + kh.Ten + " nhận số " + kh.Stt + ". Phía trước còn " + (hangDoi.Count - 1) + " khách.");
        }

        static void PhucVu()
        {
            if (hangDoi.Count == 0)
            {
                Console.WriteLine("Không có khách hàng nào trong hàng đợi!");
                return;
            }
            KhachHang kh = hangDoi.Dequeue(); // khách ở đầu hàng
            double giayCho = (DateTime.Now - kh.GioDen).TotalSeconds;
            Console.WriteLine("Đang phục vụ: số " + kh.Stt + " - " + kh.Ten + " (" + kh.LoaiDichVu + "), đã chờ " + Math.Round(giayCho) + " giây.");
        }

        static void HienThi()
        {
            Console.WriteLine("Trạng thái hàng đợi: " + hangDoi.Count + " khách đang chờ.");
            int vt = 1;
            foreach (KhachHang kh in hangDoi)
                Console.WriteLine("  " + (vt++) + ". Số " + kh.Stt + " - " + kh.Ten + " | " + kh.LoaiDichVu + " | đến lúc " + kh.GioDen.ToString("HH:mm:ss"));
        }

        public static void Run()
        {
            hangDoi.Clear();
            soThuTu = 0;
            Console.Clear();

            while (true)
            {
                Console.WriteLine("\n=== BÀI 6: QUẢN LÝ HÀNG ĐỢI TẠI TRUNG TÂM DỊCH VỤ KHÁCH HÀNG ===");
                Console.WriteLine("1. Khách hàng đến (Enqueue)");
                Console.WriteLine("2. Phục vụ khách hàng (Dequeue)");
                Console.WriteLine("3. Hiển thị trạng thái hàng đợi");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine();
                if (chon == "0") break;

                switch (chon)
                {
                    case "1": KhachDen(); break;
                    case "2": PhucVu(); break;
                    case "3": HienThi(); break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
                }
            }
            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
