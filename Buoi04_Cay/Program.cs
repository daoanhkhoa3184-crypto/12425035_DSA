using System;
using System.Text;

namespace Buoi04_Cay
{
    // Cấu trúc nút của cây nhị phân và hàm tạo cây mẫu
    public class Node
    {
        public int info;
        public Node left;
        public Node right;

        public Node(int x)
        {
            info = x;
            left = null;
            right = null;
        }
    }

    public class TreeHelper
    {
        public static Node InsertBST(Node root, int x)
        {
            if (root == null)
                return new Node(x);

            if (x < root.info)
                root.left = InsertBST(root.left, x);
            else if (x > root.info)
                root.right = InsertBST(root.right, x);

            return root;
        }

        public static Node CreateSampleTree()
        {
            int[] values = { 50, 30, 70, 20, 40, 60, 80, 24, 35 };
            Node root = null;
            foreach (int v in values)
            {
                root = InsertBST(root, v);
            }
            return root;
        }
    }

    // =========================================================================
    // PHẦN 1: 6.7.2. BÀI TẬP ÁP DỤNG (BÀI 1 - BÀI 8)
    // =========================================================================

    // Bài 1: Đếm số nút trên cây nhị phân
    public class Bai1_DemSoNut
    {
        public static int DemSoNut(Node root)
        {
            if (root == null) return 0;
            return 1 + DemSoNut(root.left) + DemSoNut(root.right);
        }
    }

    // Bài 2: Tính tổng giá trị các nút trên cây nhị phân
    public class Bai2_TinhTongNut
    {
        public static long TinhTong(Node root)
        {
            if (root == null) return 0;
            return root.info + TinhTong(root.left) + TinhTong(root.right);
        }
    }

    // Bài 3: Hiển thị giá trị các nút trên cây nhị phân
    public class Bai3_HienThiNut
    {
        public static void HienThi(Node root)
        {
            if (root == null) return;
            Console.Write(root.info + " ");
            HienThi(root.left);
            HienThi(root.right);
        }
    }

    // Bài 4: Hiển thị giá trị các nút có giá trị chẵn trên cây nhị phân
    public class Bai4_HienThiNutChan
    {
        public static void HienThiChan(Node root)
        {
            if (root == null) return;
            if (root.info % 2 == 0)
                Console.Write(root.info + " ");
            HienThiChan(root.left);
            HienThiChan(root.right);
        }
    }

    // Bài 5: Đếm số nút có giá trị chẵn trên cây nhị phân
    public class Bai5_DemNutChan
    {
        public static int DemChan(Node root)
        {
            if (root == null) return 0;
            int dem = (root.info % 2 == 0) ? 1 : 0;
            return dem + DemChan(root.left) + DemChan(root.right);
        }
    }

    // Bài 6: Đếm số con của một nút trên cây nhị phân (0, 1 hoặc 2 con)
    public class Bai6_DemSoConCuaNut
    {
        public static Node TimNut(Node root, int x)
        {
            if (root == null || root.info == x) return root;
            if (x < root.info) return TimNut(root.left, x);
            return TimNut(root.right, x);
        }

        public static int DemSoCon(Node p)
        {
            if (p == null) return -1; // Không tìm thấy nút
            int soCon = 0;
            if (p.left != null) soCon++;
            if (p.right != null) soCon++;
            return soCon;
        }
    }

    // Bài 7: Hiển thị giá trị các nút trên cây con trái của cây nhị phân
    public class Bai7_HienThiCayConTrai
    {
        public static void HienThiCayConTrai(Node root)
        {
            if (root == null || root.left == null)
            {
                Console.Write("Cây con trái rỗng");
                return;
            }
            Bai3_HienThiNut.HienThi(root.left);
        }
    }

    // Bài 8: Duyệt cây nhị phân theo các thứ tự (NLR, LNR, LRN)
    public class Bai8_DuyetCacThuTu
    {
        public static void DuyetNLR(Node root)
        {
            if (root == null) return;
            Console.Write(root.info + " ");
            DuyetNLR(root.left);
            DuyetNLR(root.right);
        }

        public static void DuyetLNR(Node root)
        {
            if (root == null) return;
            DuyetLNR(root.left);
            Console.Write(root.info + " ");
            DuyetLNR(root.right);
        }

        public static void DuyetLRN(Node root)
        {
            if (root == null) return;
            DuyetLRN(root.left);
            DuyetLRN(root.right);
            Console.Write(root.info + " ");
        }
    }

    // =========================================================================
    // PHẦN 2: 4.3. BÀI TẬP TỰ THỰC HÀNH (TH3 - TH8)
    // =========================================================================

    // TH3 (Bài 3): Viết hàm Count(T) trả về tổng số nút của cây
    public class TH3_Count
    {
        public static int Count(Node T)
        {
            if (T == null) return 0;
            return Count(T.left) + Count(T.right) + 1;
        }
    }

    // TH4 (Bài 4): Hiển thị giá trị các nút theo NLR, LNR, LRN
    public class TH4_Traversal
    {
        public static void NLR(Node T)
        {
            if (T == null) return;
            Console.Write(T.info + " ");
            NLR(T.left);
            NLR(T.right);
        }

        public static void LNR(Node T)
        {
            if (T == null) return;
            LNR(T.left);
            Console.Write(T.info + " ");
            LNR(T.right);
        }

        public static void LRN(Node T)
        {
            if (T == null) return;
            LRN(T.left);
            LRN(T.right);
            Console.Write(T.info + " ");
        }
    }

    // TH5 (Bài 5): Viết hàm Sum(T) tính tổng info của toàn bộ nút
    public class TH5_Sum
    {
        public static long Sum(Node T)
        {
            if (T == null) return 0;
            return T.info + Sum(T.left) + Sum(T.right);
        }
    }

    // TH6 (Bài 6): In tất cả nút có info chẵn theo duyệt NLR
    public class TH6_PrintEven
    {
        public static void PrintEven(Node T)
        {
            if (T != null)
            {
                if (T.info % 2 == 0)
                    Console.Write(T.info + " ");

                PrintEven(T.left);
                PrintEven(T.right);
            }
        }
    }

    // TH7 (Bài 7): Viết CountEven(T) đếm số nút có giá trị chẵn
    public class TH7_CountEven
    {
        public static int CountEven(Node T)
        {
            if (T == null) return 0;
            return ((T.info % 2 == 0) ? 1 : 0) + CountEven(T.left) + CountEven(T.right);
        }
    }

    // TH8 (Bài 8): In các giá trị thuộc T.left theo thứ tự LNR
    public class TH8_PrintLeftSubtree
    {
        public static void PrintLeftSubtree(Node T)
        {
            if (T == null || T.left == null) return;
            TH4_Traversal.LNR(T.left);
        }
    }

    internal class Buoi04_Cay
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Node root = TreeHelper.CreateSampleTree();

            Console.WriteLine("================ PHẦN 1: BÀI TẬP ÁP DỤNG (1 - 8) ================");

            Console.WriteLine("\n--- Bài 1: Đếm số nút trên cây nhị phân ---");
            Console.WriteLine("Số nút: " + Bai1_DemSoNut.DemSoNut(root));

            Console.WriteLine("\n--- Bài 2: Tính tổng giá trị các nút ---");
            Console.WriteLine("Tổng giá trị: " + Bai2_TinhTongNut.TinhTong(root));

            Console.WriteLine("\n--- Bài 3: Hiển thị giá trị các nút ---");
            Console.Write("Các nút: ");
            Bai3_HienThiNut.HienThi(root);
            Console.WriteLine();

            Console.WriteLine("\n--- Bài 4: Hiển thị giá trị các nút chẵn ---");
            Console.Write("Các nút chẵn: ");
            Bai4_HienThiNutChan.HienThiChan(root);
            Console.WriteLine();

            Console.WriteLine("\n--- Bài 5: Đếm số nút có giá trị chẵn ---");
            Console.WriteLine("Số nút chẵn: " + Bai5_DemNutChan.DemChan(root));

            Console.WriteLine("\n--- Bài 6: Đếm số con của một nút (ví dụ nút 30 và nút 20) ---");
            Node nut30 = Bai6_DemSoConCuaNut.TimNut(root, 30);
            Node nut20 = Bai6_DemSoConCuaNut.TimNut(root, 20);
            Console.WriteLine("Số con của nút 30: " + Bai6_DemSoConCuaNut.DemSoCon(nut30));
            Console.WriteLine("Số con của nút 20: " + Bai6_DemSoConCuaNut.DemSoCon(nut20));

            Console.WriteLine("\n--- Bài 7: Hiển thị các nút trên cây con trái ---");
            Console.Write("Cây con trái: ");
            Bai7_HienThiCayConTrai.HienThiCayConTrai(root);
            Console.WriteLine();

            Console.WriteLine("\n--- Bài 8: Duyệt cây nhị phân theo các thứ tự ---");
            Console.Write("NLR: "); Bai8_DuyetCacThuTu.DuyetNLR(root); Console.WriteLine();
            Console.Write("LNR: "); Bai8_DuyetCacThuTu.DuyetLNR(root); Console.WriteLine();
            Console.Write("LRN: "); Bai8_DuyetCacThuTu.DuyetLRN(root); Console.WriteLine();

            Console.WriteLine("\n================ PHẦN 2: BÀI TẬP TỰ THỰC HÀNH (TH3 - TH8) ================");

            Console.WriteLine("\n--- TH3: Count(T) - Đếm tổng số nút ---");
            Console.WriteLine("Tổng số nút: " + TH3_Count.Count(root));

            Console.WriteLine("\n--- TH4: Duyệt cây NLR, LNR, LRN ---");
            Console.Write("NLR (Pre-order):  "); TH4_Traversal.NLR(root); Console.WriteLine();
            Console.Write("LNR (In-order):   "); TH4_Traversal.LNR(root); Console.WriteLine();
            Console.Write("LRN (Post-order): "); TH4_Traversal.LRN(root); Console.WriteLine();

            Console.WriteLine("\n--- TH5: Sum(T) - Tính tổng giá trị các nút ---");
            Console.WriteLine("Tổng giá trị: " + TH5_Sum.Sum(root));

            Console.WriteLine("\n--- TH6: PrintEven(T) - In các giá trị chẵn (NLR) ---");
            Console.Write("Các giá trị chẵn: ");
            TH6_PrintEven.PrintEven(root);
            Console.WriteLine();

            Console.WriteLine("\n--- TH7: CountEven(T) - Đếm số nút có giá trị chẵn ---");
            Console.WriteLine("Số nút chẵn: " + TH7_CountEven.CountEven(root));

            Console.WriteLine("\n--- TH8: PrintLeftSubtree(T) - In cây con trái của gốc (LNR) ---");
            Console.Write("Cây con trái (LNR): ");
            TH8_PrintLeftSubtree.PrintLeftSubtree(root);
            Console.WriteLine();

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}