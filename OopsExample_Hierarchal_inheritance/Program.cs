using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsExample_Hierarchal_inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            branch1 obj = new branch1();
            obj.displaybranch1();

            Console.WriteLine(obj.headlocation);
            Console.WriteLine(obj.headofficenum);

            branch2 obj1 = new branch2();
            obj1.displaybranch2();
            Console.ReadLine();
        }
    }
}
