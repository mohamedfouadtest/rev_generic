using System.Runtime.CompilerServices;

namespace Generic_Rev
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region example before using generic
            //int x = 10;
            //int y = 20;
            //Console.WriteLine("before swap");
            //Console.WriteLine( $"x={x}??y={y}");
            //Hleper.Swap(ref x, ref y);
            //Console.WriteLine("afer swap");

            //Console.WriteLine( $"x={x}??y={y}");

            //double x1 = 10.8;
            //double y1 = 20.8;
            //Console.WriteLine("before swap");
            //Console.WriteLine($"x1={x1}??y1={y1}");
            //Hleper.Swap(ref x1, ref y1);
            //Console.WriteLine("afer swap");

            //Console.WriteLine($"x1={x1}??y1={y1}");

            #endregion
            #region example 2
            //int x = 10;
            //int y = 20;
            //string N = "MOHAMED";
            //string N1 = "AHMED";

            //Hleper.Swap<int>(ref x,ref  y);
            //Hleper.Swap<string>(ref N,ref N1);
            //Console.WriteLine( $"x={x}??y={y}");
            //Console.WriteLine( $"x={N}??y={N1}");
            //point point1 = new point() { x=10, y=20 };
            //point point2 = new point() { x=100, y=200 };
            //Hleper.Swap(ref point1,ref point2);
            //Console.WriteLine($"{point1.x}, {point1.y}");
            //لو الـ Generic معمول على مستوى الميثود، المترجم يقدر يحدد نوع T لوحده من البراميترز اللي انت بعتها.
            //ومش لازم تكتب<T> بنفسك.
            #endregion
            #region ex3
            //Employe employe1 = new Employe() { ID = 1, Name = "mohamed", salary = 1000 };
            //Employe employe2 = new Employe() { ID = 2, Name = "AHmed", salary = 200 };
            //if(employe1== employe2)
            //{
            //    Console.WriteLine( "equl");
            //}
            //else
            //{
            //    Console.WriteLine( "not equla");
            //}
            //    Employe[] employes = { employe1, employe2 };
            //int res=Hleper.seaercharr<Employe>(employes, employe1);
            //    Console.WriteLine( res);
            #endregion
            //Employe employe1 = new Employe() { ID = 1, Name = "mohamed", salary = 1000 };
            //Employe employe2 = new Employe() { ID = 1, Name = "mohamed", salary = 1000 };
            //if (employe1.Equals(employe2))
            //{
            //    Console.WriteLine( "equal");
            //}
            //else
            //{
            //    Console.WriteLine( "not equal");
            //}
            int[] arr = { 5, 3, 1 };
            Hleper.BubbleSort(arr);
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);

            }
        }
    }
}
