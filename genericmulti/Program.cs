using genericmulti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace genericmulti
{

    
    
    
        class Myclass
        {
            internal void Show(int a, int b)
            {
                Console.WriteLine("value of a is:" + a);
                Console.WriteLine("value of b is:" + b);
            }
            internal void Shows<T, K>(T a, K b)
            {
                Console.WriteLine("value of a is:" + a);
                Console.WriteLine("value of b is:" + b);
            }
            internal static void Show1<T, K>(T a, K b)
             {
   Console.WriteLine("value of a is:" +a);
   Console.WriteLine("value of b is:" +b);
  }
    }
    class program
    {
        static void Main(string[] args)
        {
        Myclass c = new Myclass();
            c.Show(10, 20);
            c.Shows<int, string>(12, "abc");
            c.Shows<string, double>("ghn", 10.2);
            Myclass.Show1<int, string>(200, "hi");
        }
    }
}
