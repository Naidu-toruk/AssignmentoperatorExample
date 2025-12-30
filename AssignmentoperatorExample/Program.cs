using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentoperatorExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 15;
            // it means x = x + 10  //x=15+10(Here you should add  10 + 15)

            x += 10;//x=x+10 //here x=15+10  (internally this will happen background)
            Console.WriteLine("Add Assignment Operator: " + x);
            // initialize variable x again
            x = 20;
            // it means x = x - 5
            x -= 5;//here x=20-5=>15
            Console.WriteLine("Subtract Assignment Operator: " + x);
            // initialize variable x again
            x = 15;
            // it means x = x * 5
            x *= 5;//here x=15*5=>75
            Console.WriteLine("Multiply Assignment Operator: " + x);
            // initialize variable x again
            x = 25;
            // it means x = x / 5
            x /= 5;//here x=x/5=>5
            Console.WriteLine("Division Assignment Operator: " + x);
            // initialize variable x again
            x = 25;
            // it means x = x % 5
            x %= 5;
            Console.WriteLine("Modulo Assignment Operator: " + x);
           
            Console.ReadLine();
        }
    }
}
