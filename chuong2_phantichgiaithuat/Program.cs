using System;
using System.Text;

namespace Buoi02_DanhSach
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8; // Hiển thị tiếng Việt có dấu trên Console

            Console.WriteLine("=== BÀI 1: THÁP HÀ NỘI ===");
            Bai1.Chay();

            Console.WriteLine("\n=== BÀI 2: TÌM KIẾM NHỊ PHÂN ===");
            Bai2.Chay();

            Console.WriteLine("\n=== BÀI 3: KIỂM TRA SỐ NGUYÊN TỐ ===");
            Bai3.Chay();

            Console.WriteLine("\n=== BÀI 4: LIỆT KÊ SỐ HOÀN HẢO ===");
            Bai4.Chay();

            Console.WriteLine("\n=== BÀI 5: SỐ FIBONACCI THỨ N ===");
            Bai5.Chay();

            Console.WriteLine("\n=== BÀI 6: SẮP XẾP DÃY SỐ THỰC ===");
            Bai6.Chay();
        }
    }
}