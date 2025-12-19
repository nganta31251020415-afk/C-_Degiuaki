using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Degiuaki
{
    internal class Program
    {
        static int n;
        static void input ()
        {
            Console.WriteLine("Nhập n:");
            n = int.Parse(Console.ReadLine());
        }
        static void Tong()
        {
            double Tong = 0;
            for (int i = 1; i <= n; i++)
            {
                Tong += 1.0 / (i + Mu(i)*(i+1));
            }
            Console.WriteLine(Tong);
        }
        static int Mu(int n)
        {
            int giatrimu= 0;
            for (int i = 1; i <= n; i++)
            {
                if (i%2==0)
                    giatrimu = -1;
                else
                    giatrimu = 1;
            }    
            return giatrimu;
        }
        static int[] A;
        static void NhapMang (int n)
        {
            A = new int[n];
            Console.WriteLine("Nhập vào Mảng A: ");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"A[{i}] = ");
                A[i] = int.Parse(Console.ReadLine());
            }
        }
        static double tinhtrungbinh(int n)
        {
            int tong = 0;
            double trungbinh = 0;
            for ( int i = 0; i < A.Length;i++)
            {
                tong += A[i];
            }
            trungbinh = (double)tong / n;
            return trungbinh;
        }
        static void phuongsai(int n)
        {
            double tb = tinhtrungbinh(n);
            double phuongsai = 0;
            double tu = 0;
            for (int i = 0; i < n; i++)
            {
                tu += Math.Pow(A[i] - tb, 2);
            }    
            phuongsai = tu / n;
            Console.WriteLine("Phương sai = " + phuongsai);
        }
        static double tilediem()
        {
            double tilediem = 0;
            int count = 0;
            Random rd = new Random();

            for (int i = 0; i < 100000; i++)
            {
                double x = rd.Next(0, 20001) / 10000.0;
                double y = rd.Next(0, 20001) / 10000.0;
                if (Math.Pow(x-1,2) + Math.Pow(y-1,2) <= 1)
                    count++;
            }
            tilediem = count / 100000.0;
            return tilediem;
        }
        static double tiledientich()
        {
            int R = 1;
            double S_tron = Math.PI * R * R;
            int S_hv = 4;
            double tiledientich = S_tron / S_hv;
            return tiledientich;
        }
        static void sosanhtile()
        {
            double tile1 = Math.Round(tilediem(), 2);
            Console.WriteLine("Tỉ lệ điểm: " + tile1);
            double tile2 = Math.Round(tiledientich(),2);
            Console.WriteLine("Tỉ lệ diện tích: " + tile2);
            if (tile1 > tile2)
                Console.WriteLine("Tỉ lệ điểm lớn hơn tỉ lệ diện tích.");
            else if (tile1 < tile2)
                Console.WriteLine("Tỉ lệ điểm bé hơn tỉ lệ diện tích.");
            else
                Console.WriteLine("Tỉ lệ điểm bằng tỉ lệ diện tích.");
        }
        static int x;
        static void inputx()
        {
            Console.WriteLine("Nhập x:");
            x = int.Parse(Console.ReadLine());
        }
        static double TinhTong()
        {
            double S = 2025;
            for (int i = 1; i <= n; i++)
            {
                S += Math.Pow(-1, i - 1) * (Math.Pow(x, i) / giaithua(i));
            }
            return S;
        }
        static float giaithua(int k)
        {
            int giaithua = 1;
            for (int i = 2; i <= k; i++)
            {
                giaithua *= i;
            }    
            return giaithua;
        }
        static int[,] B;
        static void Nhapvaomatran()
        {
            B = new int[n,n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.WriteLine($"Nhập vào phần tử B[{i},{j}]: ");
                    B[i,j] = int.Parse(Console.ReadLine());
                }    
            }    
        }
        static int TinhTongNguyenTo ()
        {
            int Tong = 0;
            for (int i = 0;i < n; i++)
            {
                for(int j = 0;j < n; j++)
                {
                    if ( i >= j)
                    {
                        if (Songuyento(B[i,j]))
                            Tong += B[i, j];
                    }    
                }    
            }  
            return Tong;
        }
        static bool Songuyento(int x)
        {
            if (x < 2) return false;
            for (int i = 2; i <= Math.Sqrt(x); i++)
                if (x % i == 0)
                    return false;
            return true;
        }
        static bool matrandoixung()
        {
            for (int i = 0;i<n;i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (B[i,j] != B[j,i])
                    {
                        return false;
                    }    
                }    
            } 
            return true;
        }
        static string Mang;
        static void Nhapchuoi()
        {
            Console.WriteLine("Nhập vào 1 chuỗi: ");
            Mang = Console.ReadLine();
        }
        static string Xoaspace()
        {
            int batdau = Xacdinhdau();
            int ketthuc = Xacdinhduoi();
            string Mang_tam = "";
            for (int i = batdau; i <= ketthuc; i++)
            {
                // vd:    Ta    Ngoc Bao Ngan    .
                if (Mang[i] == ' ' && Mang[i + 1] == ' ')
                    continue;
                else
                    Mang_tam += Mang[i];
            }
            return Mang_tam;
        }
        static string Mang_Tam;
        static int Xacdinhdau()
        {
            int batdau = 0;
            for (int i = 0; i < Mang.Length - 1; i++)
            {
                if (Mang[i] != ' ')
                {
                    batdau = i;
                    break;
                }    
            }
            return batdau;
        }
        static int Xacdinhduoi()
        {
            int ketthuc = 0;
            for (int i = Mang.Length - 1; i >= 0; i--)
            {
                if (Mang[i] != ' ')
                {
                    ketthuc = i;
                    break;
                }
            }
            return ketthuc;
        }
        static string VietHoa()
        {
            string Mang = Xoaspace();
            string Mang_Tam = "";
            for (int i = 0; i < Mang.Length; i++)
            {
                if (i == 0)
                    Mang_Tam += char.ToUpper(Mang[i]);
                else if (Mang[i] == ' ')
                    Mang_Tam += ' ';
                else if (Mang[i - 1] == ' ')
                    Mang_Tam += char.ToUpper(Mang[i]);
                else
                    Mang_Tam += char.ToLower(Mang[i]);
            }
            return Mang_Tam;
        }
        static int DemTieng()
        {
            string Mang = Xoaspace();
            int count = 0;
            for ( int i = 0; i < Mang.Length; i++)
            {
                if (i == 0)
                    count++;
                else if (Mang[i] == ' ')
                    count++;
                else
                    continue;
            }   
            return count;
        }
        static void Tachten()
        {
            string Mang = VietHoa();
            int end = 0;
            string Tach_Ten = "";
            for (int i = Mang.Length - 1; i >= 0; i--)
            {
                if (Mang[i] == ' ')
                {
                    end = i;
                    break;
                }    
                
            } 
            for (int i = end + 1; i < Mang.Length; i++)
            {
                Tach_Ten += Mang[i];
            }
            Console.WriteLine("Tên: " + Tach_Ten);
        }
        static void Demkitu()
        {
            for (int i = 0; i < Mang.Length; i++)
            {
                int count = 0;
                {
                    for (int j = 0; j < Mang.Length; j++)
                    {
                        if (Mang[i] == Mang[j])
                            count++;
                    }    
                }
                Console.WriteLine($"Chuỗi có {count} kí tự {Mang[i]}.");
            }    
        }

            static void Main(string[] args)
        {
            // >> ĐỀ 1 <<
            //// >> 1 <<
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            //input();
            //Tong();
            //// >> 2 <<
            //input();
            //NhapMang(n);
            //phuongsai(n);
            // >> 3 << 
            //sosanhtile();

            // >> ĐỀ 2 <<
            // >> 1 <<
            //input();
            //inputx();
            //Console.WriteLine("Tổng = " + TinhTong());
            // >> 2 <<
            //input();
            //Nhapvaomatran();
            //Console.WriteLine("Tổng số nguyên tố tam giác dưới là: " + TinhTongNguyenTo());
            //if (matrandoixung())
            //    Console.WriteLine("Đây là ma trận đối xứng.");
            //else
            //    Console.WriteLine("Không phải ma trận đối xứng.");

            //// >> 3 <<
            //Nhapchuoi();
            //Console.WriteLine("Chuỗi sau khi đã xóa space thừa: " + Xoaspace());
            //Console.WriteLine("Chuỗi sau khi đã định dạng lại:" + VietHoa());
            //Console.WriteLine("Số từ trong chuỗi là: " + DemTieng());
            //Tachten();


            // >> LUYỆN TẬP CHUỖI <<
            // Đếm kí tự
            Nhapchuoi();
            Demkitu();
        }
    }
}
