using System.ComponentModel;

namespace Memory_Playground
{


    struct employee
    {
        public int id { get; set; }
        public int number { get; set; }






    }
    class student
    {
        public int id { get; set; } 
        public int number { get; set; } 
    }
    internal class Program
    {
        public static void swapvalue  (int x ,int t)
        {
            // update 
            int temp = x;
            x = t;
            t = temp;
            Console.WriteLine($"x value swap in function is {x} , y value swap in function {t}");
        }
        public static void swapref(ref int x, ref int y)
        {
            int temp = x;
            x = y;
            y = temp;
            Console.WriteLine($"x ref swap in function is {x} , y ref swap in function {y}");
        }
        public static void swapstruct(employee e)
        {
            int temp = e.id;
            e.id = e.number;
            e.number = temp;
            Console.WriteLine($"id swap struct  in function is {e.id} , number swap struct in function {e.number}");
        }
        public static void swapclass(student s)
        {
            int temp = s.id;
            s.id = s.number;
            s.number = temp;
            Console.WriteLine($"id swap class  in function is {s.id} , number swap class in function {s.number}");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            int x = 8;
            int y = 5;
            
            Console.WriteLine("pass by value \n");
            Console.WriteLine($"x before swap value {x} -- y before swap value {y}");
            Program.swapvalue(x, y);
            Console.WriteLine($"x after swap value {x} -- y after swap value {y}");

            Console.WriteLine("------------------------------------");

            Console.WriteLine("\npass by reference ");
            Console.WriteLine($"x before swap ref {x} -- y before swap ref {y}");
            Program.swapref(ref x,ref y);
            Console.WriteLine($"x after swap ref{x} -- y after swap ref {y}\n");

            Console.WriteLine("------------------------------------");

            employee e1 = new employee();
            e1.id = 5;
            e1.number = 10;

            Console.WriteLine("pass by value struct  \n");
            Console.WriteLine($"id before swap value {e1.id} -- number before swap value {e1.number}");
            Program.swapstruct(e1);
            Console.WriteLine($"id after swap value {e1.id} -- number after swap value {e1.number}");

            Console.WriteLine("------------------------------------");


            student s1 = new student();
            s1.id = 5;
            s1.number = 10;

            Console.WriteLine("pass by ref in class  \n");
            Console.WriteLine($"id before swap ref {s1.id} -- number before swap ref {s1.number}");
            Program.swapclass(s1);
            Console.WriteLine($"id after swap ref {s1.id} -- number after swap ref {s1.number}");

            Console.WriteLine("------------------------------------\n");

            employee e2 = e1;
            e2.id = 20;
            Console.WriteLine(e1.id);//5
            Console.WriteLine(e2.id);//20

            Console.WriteLine("------------------------------------\n");

            student s2 = new student();
            s2 = s1;
            s2.id = 20;
            Console.WriteLine(s1.id);//20
            Console.WriteLine(s2.id);//20

        }
    }
}
