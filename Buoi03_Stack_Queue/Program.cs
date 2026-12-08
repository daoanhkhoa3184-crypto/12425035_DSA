using System;
using System.Text;

namespace Buoi3_Stack_Queue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Hiển thị và nhập tiếng Việt có dấu
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("============ BUỔI 3: STACK & QUEUE ============");
                Console.WriteLine("--- Bài tập áp dụng ---");
                Console.WriteLine(" 1. Bài 1: Kiểm tra tính đúng đắn của biểu thức");
                Console.WriteLine(" 2. Bài 2: Mô phỏng lịch sử trình duyệt web");
                Console.WriteLine(" 3. Bài 3: Mô phỏng Function Call Stack");
                Console.WriteLine(" 4. Bài 4: Mô phỏng hệ thống in ấn");
                Console.WriteLine(" 5. Bài 5: Mô phỏng đường truyền dữ liệu");
                Console.WriteLine(" 6. Bài 6: Quản lý hàng đợi tại Trung tâm Dịch vụ Khách hàng");
                Console.WriteLine("--- Ôn tập cuối chương ---");
                Console.WriteLine(" 7. Bài 4: Mô phỏng lịch sử trình duyệt web");
                Console.WriteLine(" 8. Bài 5: Kiểm tra chuỗi ngoặc ( ) đúng");
                Console.WriteLine(" 9. Bài 6: Mô phỏng hệ thống in");
                Console.WriteLine("10. Bài 7: Mô phỏng đường truyền dữ liệu");
                Console.WriteLine("11. Bài 8: Mô phỏng dịch vụ khách hàng");
                Console.WriteLine("12. Bài 9: Tính giá trị biểu thức hậu tố");
                Console.WriteLine("13. Bài 10: Kiểm tra tính hợp lệ của biểu thức trung tố");
                Console.WriteLine(" 0. Thoát");
                Console.Write("Chọn: ");

                string chon = (Console.ReadLine() ?? "").Trim();
                if (chon == "0") break;

                switch (chon)
                {
                    case "1": Bai1.Run(); break;
                    case "2": Bai2.Run(); break;
                    case "3": Bai3.Run(); break;
                    case "4": Bai4.Run(); break;
                    case "5": Bai5.Run(); break;
                    case "6": Bai6.Run(); break;
                    case "7": TH04.Run(); break;
                    case "8": TH05.Run(); break;
                    case "9": TH06.Run(); break;
                    case "10": TH07.Run(); break;
                    case "11": TH08.Run(); break;
                    case "12": TH09.Run(); break;
                    case "13": TH10.Run(); break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ! Nhấn phím bất kỳ để chọn lại...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
