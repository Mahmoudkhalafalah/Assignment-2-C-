using System;

namespace Assignment2
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //double d = 9.99;
            //int y = (int)d;
            //Console.WriteLine(y);
            // output 9 
            // (int) casts the variable to int which will remove the decimal part
            #endregion

            #region Question 2
            //int n = 5;
            //double d2 = n / 2.0;
            //Console.WriteLine(d2);

            // n / 2 result will be integer changing 2 to 2.0 changes the result to double
            #endregion

            #region Question 3
            //int age = 0;
            //int.TryParse(Console.ReadLine(), out age);
            #endregion

            #region Question 4
            //string s = "12a";
            //int x = int.Parse(s);
            //Console.WriteLine(x);

            // will throw an exception because "12a" is not a number
            #endregion

            #region Question 5
            //string s = "12a";

            //try
            //{
            //    int x = int.Parse(s);
            //    Console.WriteLine(x);
            //} catch {
            //    Console.WriteLine("Cannot Convert letters to integer");
            //}

            #endregion

            #region Question 6
            //object o = 10; // boxing 
            //int a = (int)o; // unboxing
            //Console.WriteLine(a + 1);
            // 11 
            #endregion

            #region Question 7
            //object o = 10; // boxing as int
            ////long x = (long)o; // Invalid Cast 
            //long x = (long)(int)o; // unbox to int then convert to long
            //Console.WriteLine(x);
            #endregion

            #region Question 8
            //object o = 10;
            //int? res = (int?)o;
            //long x= res.HasValue ? res.Value : -1;

            //Console.WriteLine(x);
            #endregion

            #region Question 9
            string? name = null;
            Console.WriteLine(name?.Length);

            // nothing beacause the ?. opeartor will return null when the string is null
            #endregion

            #region Question 10
            //string? name2 = null;
            //int length = name2?.Length ?? 0;
            //Console.WriteLine(length);

            // 0 beacause of the ?? operator that will take the value on the right if the expression on the left is null
            #endregion

            #region Question 11
            // string? s = null;
            // int x;
            // // null coalesing operator ?? will only return "0" if s is null but if it is " " or "text1" will return that text
            // // and int.Parse will throw an error
            //if (!int.TryParse(s, out x))
            // { 
            //     x=0;
            // }
            //Console.WriteLine(x);
            #endregion

            #region Question 12
            //string? s = null;
            //Console.WriteLine(s!.Length);
            // throws an exception because s is null we should use ?. null conditional operator instead
            #endregion

            #region Question 13
            string? s = null;
            int x = Convert.ToInt32(s);
            Console.WriteLine(x);
            // 0 bcacuse Convert handles null values
            #endregion

            #region Question 14
            //Q14: Compare results and explain each result :

            //string? s = null;
            // A
            // int a = int.Parse(s);
            // B
            //int b = Convert.ToInt32(s);
            //Console.WriteLine(b);

            // int.Parse Will throw an errror while Convert class handles null values
            #endregion

            #region Question 15
            string? user = null ;
            Console.WriteLine(user?.ToUpper() ?? "Guest") ;
            #endregion
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}