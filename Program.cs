using System.Diagnostics;
using System.Xml.Linq;

namespace Assegmint_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1:
            //Q1: What will this print and explain what happens ?
            double d = 9.99;
            int x = (int)d;
            Console.WriteLine(x);
            // print : 9
            // why ? => because (int) conversion does not make round to the number 
            #endregion

            #region Q2:
            int n = 5;
            double d2 = (double)n / 2;
            Console.WriteLine(d2);
            // convert n to double
            #endregion

            #region Q3:
            int age = int.Parse(Console.ReadLine());
            #endregion

            #region Q4:
            string s = "12a";
            int x2 = int.Parse(s);
            Console.WriteLine(x);
            // it will make a FormatException
            #endregion

            #region Q5:
            if (int.TryParse(s,out int x3))
            {
                Console.WriteLine(x3);
            }
            else
            {
                Console.WriteLine("Invalid");
            }
            #endregion

            #region Q6:
            object o = 10;
            int a = (int)o;
            Console.WriteLine(a + 1);
            // it will make boxing to the '10' to make it reference type
            // then it make unboxing to the 'o' to make it value type
            // now 'a' holds '10' and we add 1 to it so the result will be 11;
            #endregion

            #region Q7:
            object o2 = 10;
            long x4 = (long)o;
            Console.WriteLine(x);
            // it will make InvalidCastException why? 
            // because the value o is boxing as an integer value and must to cast it to integer value too not to long

            #endregion

            #region Q8:
            // first we must make cast to 'o'
            try
            {
                object o5 = 10;
                long x5 = (long)o;
                Console.WriteLine(x);
            }
            catch (Exception ex)
            {
                Console.WriteLine(-1);
            }
            #endregion

            #region Q9:
            string? name = null;
            Console.WriteLine(name?.Length);
            // It will print nothing 
            // why? => as we add null-conditional operator so it make all exepresion to null instead of  make nullExeption  
            #endregion

            #region Q10:
            
            string ? name2 = null;
            int length = name2?.Length ?? 0;
            // It print 0 => null-conditional operator check if null return 0 ;
            #endregion

            #region Q11:
            string? s11 = null;
            int x11 = int.Parse(s ?? "0");
            Console.WriteLine(x);
            // print => 0 , as the null-conditional operator check if null parse 0
            #endregion

            #region Q12:
            string? s12 = null; 
            Console.WriteLine(s!.Length);
            // It will make nullExeption 
            // can solve it by reblace '!' by '?'
            #endregion

            #region Q13:
            //string? s = null; 
            //int x = Convert.ToInt32(s); 
            //Console.WriteLine(x);
            // it will print '0' => the 'convert.to' handel the null exception
            #endregion

            #region Q14:
            //string? s = null; 

            // A 
            // int a = int.Parse(s); 
            // => ArgumentNullException
            // B 
            //int b = Convert.ToInt32(s); 
            //Console.WriteLine(b);

            //=> '0'
            #endregion

            #region Q15:
            string? user = null;
            if (string.IsNullOrWhiteSpace(user))
            {
                user = "Guest";
            }
            #endregion

        }
    }
}
