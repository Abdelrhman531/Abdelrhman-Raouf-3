using System.Drawing;
using System.Text;

namespace Abdelrhman3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region problem1

            //string x=Console.ReadLine();
            //int y=int.Parse(x);
            //int z=Convert.ToInt32(x);

            ////======== Question ============
            ////int.Parse >> throws an ArgumentNullException.
            ////Convert.ToInt32 >> returns 0. 
            #endregion

            #region problem2
            //bool f=int.TryParse(Console.ReadLine(), out int result);
            //if (f)
            //{
            //    Console.WriteLine(result);
            //}
            //else
            //{
            //    Console.WriteLine("error invailed number");
            //} 
            //====================== question =========

            //Because TryParse does not throw an exception when the input is invalid.

            //It returns false, making it safer and easier to validate user input.
            #endregion

            #region problem3 
            //object obj;
            //obj = 10;
            //Console.WriteLine(obj.GetHashCode());

            //obj = "ali";
            //Console.WriteLine(obj.GetHashCode());

            //obj = 14.5;
            //Console.WriteLine(obj.GetHashCode());

            //=============== question ============
            //it returns an integer hash code that represents the object's value

            #endregion

            #region problem4
            //Point p1 = new Point();
            //Point p2 = new Point();
            //p1 = p2;
            //p1.X = 10;
            //Console.WriteLine(p2.X);
            //================= question =========
            //Reference equality checks
            //whether two variables refer to the exact same object in memory

            #endregion

            #region problem5
            //string x = "hi";
            //Console.WriteLine(x.GetHashCode());
            //x += "willy";
            //Console.WriteLine(x.GetHashCode());
            ////============ question =============

            ////Because strings are immutable for safety, performance,
            ////and consistency. Once a string is created, its value cannot be changed;
            ////modifications create a new string object instead.

            #endregion

            #region problem6
            //StringBuilder sb = new StringBuilder();
            //sb.Append("hi");
            //Console.WriteLine(sb.GetHashCode());
            //sb.Append("willy");
            //Console.WriteLine(sb.GetHashCode());
            ////================= question ==========
            ////StringBuilder uses a mutable buffer,
            ////so it can modify the existing string content without creating a new string object after every concatenation

            #endregion

            #region problem7
            //int input1 = int.Parse(Console.ReadLine());
            //int input2 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Sum is " + (input1 + input2));
            //Console.WriteLine(string.Format("Sum is {0}", input1 + input2));
            //Console.WriteLine($"Sum is {input1 + input2}");

            ////=============== question =================
            ////String interpolation ($) is most commonly used because it is simple, readable, and easy to write,
            ////especially when inserting variables or expressions into strings.

            #endregion

            #region problem8
            //StringBuilder sb = new StringBuilder("Hello World");
            //sb.Append("!!");
            //sb.Replace("World", "C#");
            //sb.Insert(5, " .NET");
            //sb.Remove(5, 5);
            //Console.WriteLine(sb);
            ////================ question =============
            ////StringBuilder is designed for frequent modifications because it is mutable.
            ////It modifies the existing buffer instead of creating
            ////a new string object for every Append, Insert, Remove, or Replace,
            ////which improves performance and reduces memory allocations.

            #endregion
        }
    }
}
