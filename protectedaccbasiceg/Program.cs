using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace protectedaccbasiceg
{
    class myclass
    {
        protected int a;
       



        public void method()
        {
            Console.WriteLine("value of a:" + a);
        }
    }
    class newclass:myclass
    {
        public newclass()
        {
            a = 10;
        }
       
        public void method2()
        {
            Console.WriteLine("value of a:" + a);

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            newclass obj=new newclass();
            obj.method();
            obj.method2();
        }
    }
}
