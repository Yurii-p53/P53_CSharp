using System.Text;
using System.Linq;
namespace P53_CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "P53_CSharp";


            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Blue;
            //Console.SetWindowSize(30, 15);
            //Console.SetBufferSize(30, 15);

            Console.Clear();
            //            Console.WriteLine("Hello, World!");

            ////            int d = 10;
            //            string s = "mama";

            ////            Console.WriteLine($"{d}, {s}");

            //              float t = 1.25f;
            //            double o = t;
            //            //var a = Convert.ToInt32(Console.ReadLine());
            //            //var b = Int32.Parse(Console.ReadLine());
            //            //Console.WriteLine(a+b);

            //            Console.WriteLine(@"Hello, World!
            //fdsfdsfdsfsd
            //fffsdfdsfds
            //fdfdsfdsfdssfd
            //sdffsfsddfsdfs
            //sdffdsfdsfsd
            //");

            //int a = 5;
            //if (a == 5)
            //{
            //    Console.WriteLine("a is true");
            //}

            //else
            //{
            //    Console.WriteLine(0);
            //}

            //switch (t)
            //{
            //    case 1.34f:
            //        Console.WriteLine("f is 1.34");
            //        break;
            //    default:
            //        Console.WriteLine("f is not 1.34");
            //        break;
            //}

            //for (int i = 0; i < 5; i++)
            //{
            //    Console.WriteLine("mama");
            //}

            //while (a == 0)
            //{
            //    Console.WriteLine("mama");
            //}

            //do
            //{
            //    Console.WriteLine("mama");
            //} while (a == 9);

            //int a = 1;
            //int b = 2;
            //int c = 3;
            //int d = 4;
            //int e = 5;

            //if (a > b && a > c && a > d && a > e)
            //{
            //    Console.WriteLine("a");
            //}
            //else if (b > c && b > d && b > e)
            //{
            //    Console.WriteLine("b");
            //}
            //else if (c > d && c > e)
            //{
            //    Console.WriteLine("c");
            //}
            //else if (d > e)
            //{
            //    Console.WriteLine("d");
            //}
            //else
            //{
            //    Console.WriteLine("e");
            //}


            //int a = 4;
            //int b = 10;

            //for (int i = 0; i < b; i++)
            //{
            //    for (int j = 0; j < i; j++)
            //    {
            //        Console.Write($"{i} ");
            //    }
            //    Console.WriteLine(" ");
            //}

















            //int[] arr1 = new int[] { 1, 2, 3, 4, 5 };
            //int[] arr2 = { 1, 2, 3, 4, 5 };

            //arr1[2] = 10;
            //Console.WriteLine(arr1[2]);
            //int[][] arr5 = new int[3][];
            //arr5[0] = new int[] { 1, 2, 3 };
            //arr5[1] = new int[] { 1, 2, 3, 4, 5, 6, 7 };
            //arr5[2] = new int[] { 1, 2 };


            //for (int i = 0; i < arr5.Length; i++)
            //{
            //    for (int j = 0; j < arr5[i].Length; j++)
            //    {
            //        Console.Write($"{arr5[i][j]} ");
            //    }
            //    Console.WriteLine();
            //}




            //Random rnd = new Random();
            //int[] t1 = new int[10];
            //for (int i = 0; i < t1.Length; i++)
            //{
            //    t1[i] = rnd.Next(1, 10);
            //}

            //foreach (var item in t1)
            //{
            //    Console.Write($"{item} ");
            //}
            //Console.WriteLine();


            //int even = 0;
            //int odd = 0;
            //int ynikal = 0;    
            //for (int i = 0; i < t1.Length; i++)
            //{
            //    if (t1[i] % 2 == 0)
            //    {
            //        even++;
            //    }
            //}

            //Console.WriteLine($"{t1}");
            //Console.WriteLine($"Количество парных: {even}");

            //for (int i = 0; i < t1.Length; i++)
            //{
            //    if (t1[i] % 2 != 0)
            //    {
            //        odd++;
            //    }
            //}
            //Console.WriteLine($"Количество непарных: {odd}");

            //var ynika = t1.Distinct().Count();

            //Console.WriteLine($"Количество уникальных: {ynikal}");




            //var m = Int32.Parse(Console.ReadLine());

            //Random rnd = new Random();
            //int[] m1 = new int[m];
            //for (int i = 0; i < m1.Length; i++)
            //{
            //    m1[i] = rnd.Next(1, m+1);
            //}

            //foreach (var item in m1)
            //{
            //    Console.Write($"{item} ");
            //}
            //Console.WriteLine();





            //var n = Int32.Parse(Console.ReadLine());

            //Random rnd2 = new Random();
            //int[] n1 = new int[n];
            //for (int i = 0; i < n1.Length; i++)
            //{
            //    n1[i] = rnd2.Next(1, n + 1);
            //}

            //foreach (var item in n1)
            //{
            //    Console.Write($"{item} ");
            //}
            //Console.WriteLine();




            //var ynik1 = m1.Distinct();
            //var ynik2 = n1.Distinct();
            //int[] onearr = ynik1.Concat(ynik2).Distinct().ToArray();

            //foreach (var item in onearr)
            //{
            //    Console.Write($"{item} ");
            //}
            //Console.WriteLine();






            //int m = Int32.MaxValue;

            //int[,] arr = new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            //var rows = arr.GetLength(0);
            //var cols = arr.GetLength(1);

            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < cols; j++)
            //    {
            //        Console.Write($"{arr[i, j]} ");


            //    }
            //    Console.WriteLine();
            //}

            //int minValue = arr[0, 0];
            //foreach (int item in arr)
            //{
            //    m = item < m ? item : m;
            //}
            //Console.WriteLine(m);
            //Console.WriteLine(arr.Length);



            //string s = "mama";
            //Console.WriteLine(s.PadLeft(10, '.'));
            //Console.WriteLine(s.PadRight(10, '.'));
            //Console.WriteLine($"{s:-10}");
            //var t = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            //foreach (var item in t)
            //{
            //    Console.WriteLine(item);
            //}

            //StringBuilder sb = new StringBuilder(s.ToString().ToUpper());
            //Console.WriteLine(sb);

            
            string txt = Console.ReadLine();

            int wordCnt = txt.Split(new char[]{ ' ', '?', '!' , '.', ','}, StringSplitOptions.RemoveEmptyEntries).Length;
          
            Console.WriteLine(wordCnt);

            



            Console.Read();

        }
    }
}
