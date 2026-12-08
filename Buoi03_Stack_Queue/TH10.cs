using System;
using System.Collections.Generic;

namespace Buoi3_Stack_Queue
{
    // Ôn tập - Bài 10: Kiểm tra tính hợp lệ của biểu thức trung tố
    internal class TH10
    {
        static bool IsMo(char c) { return c == '(' || c == '[' || c == '{'; }
        static bool IsDong(char c) { return c == ')' || c == ']' || c == '}'; }
        static bool IsToanTu(char c) { return c == '+' || c == '-' || c == '*' || c == '/'; }
        static bool IsToanHang(char c) { return char.IsLetterOrDigit(c) || c == '.'; }

        static bool KhopNgoac(char mo, char dong)
        {
            return (mo == '(' && dong == ')') ||
                   (mo == '[' && dong == ']') ||
                   (mo == '{' && dong == '}');
        }

        // Trả về true nếu hợp lệ; nếu sai thì loi cho biết lý do
        static bool KiemTraHopLe(string e, out string loi)
        {
            loi = "";
            Stack<char> stack = new Stack<char>(); // Stack kiểm tra ngoặc
            bool canToanHang = true;               // true: đang cần toán hạng hoặc ngoặc mở

            for (int i = 0; i < e.Length; i++)
            {
                char c = e[i];
                if (c == ' ') continue;

                if (IsToanHang(c))
                {
                    if (!canToanHang) { loi = "Thiếu toán tử giữa hai toán hạng (hoặc sau dấu ngoặc đóng)"; return false; }
                    while (i + 1 < e.Length && IsToanHang(e[i + 1])) i++; // đọc hết số nhiều chữ số
                    canToanHang = false;
                }
                else if (IsToanTu(c))
                {
                    if (canToanHang) { loi = "Toán tử '" + c + "' sai vị trí (đầu biểu thức, sau toán tử hoặc sau ngoặc mở)"; return false; }
                    canToanHang = true;
                }
                else if (IsMo(c))
                {
                    if (!canToanHang) { loi = "Thiếu toán tử trước dấu ngoặc mở '" + c + "'"; return false; }
                    stack.Push(c); // ngoặc mở -> đưa vào Stack
                }
                else if (IsDong(c))
                {
                    if (canToanHang) { loi = "Thiếu toán hạng trước dấu ngoặc đóng '" + c + "'"; return false; }
                    if (stack.Count == 0) { loi = "Có ngoặc đóng '" + c + "' mà không có ngoặc mở"; return false; }
                    char mo = stack.Pop();
                    if (!KhopNgoac(mo, c)) { loi = "Ngoặc '" + mo + "' không khớp với '" + c + "'"; return false; }
                }
                else
                {
                    loi = "Ký tự không hợp lệ: '" + c + "'";
                    return false;
                }
            }

            if (canToanHang) { loi = "Biểu thức rỗng hoặc kết thúc bằng toán tử"; return false; }
            if (stack.Count > 0) { loi = "Còn ngoặc mở chưa được đóng"; return false; }
            return true;
        }

        public static void Run()
        {
            Console.Clear();
            Console.WriteLine("=== BÀI 10: KIỂM TRA TÍNH HỢP LỆ CỦA BIỂU THỨC TRUNG TỐ ===");
            Console.WriteLine("Ví dụ hợp lệ: {[(1+2)*3]-4}/5 | Ví dụ sai: (1++2) hoặc [(1+2])");

            while (true)
            {
                Console.Write("\nNhập biểu thức (Enter để thoát): ");
                string s = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(s)) break;

                string loi;
                if (KiemTraHopLe(s, out loi)) Console.WriteLine("=> Biểu thức hợp lệ");
                else Console.WriteLine("=> Biểu thức không hợp lệ (" + loi + ")");
            }
            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
