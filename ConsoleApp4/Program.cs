using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Max1(5, 3));
            Console.WriteLine(Max2(3, 10));
            Console.WriteLine(Max3(7, 7));
            
        }
        static int Max1(int a, int b)
        {


            if (a > b)
            {

                return a;

            }
            else
            {
                return b;
            }

        }
        static int Max2(int a, int b)
        {
            if(a > b)
            {
                return a;
            }
               
            return b;
        }
        static int Max3(int a, int b)
        {
            return (a > b) ? a : b;
        }
       

    }

}
