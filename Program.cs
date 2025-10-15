using System.Drawing;
using commonn;

namespace oop3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Calculator c1 = new Calculator();

            //Console.WriteLine(c1.sum(10, 20));
            //Console.WriteLine(c1.sum(10, 20,40));
            //Console.WriteLine(c1.sum(10.5, 20.3));

            //Rectangular r1 = new Rectangular(10,20);
            //r1.print();

            //Complex c1 = new Complex(5,2);
            //Complex c2 = new Complex(10, 3);
            //Console.WriteLine(c1+c2);
            //Console.WriteLine(c1-c2);

            //Employee emp = new Employee();
            //emp.Print();
            //Manager manger=new Manager();
            //manger.Print();

            //Base b =new Base();
            //b.Print();
            //derived1 d1=new derived1();
            //d1.Print();
            //derived2 d2=new derived2(); 
            //d2.Print();

            Duration d1 = new Duration(1,40,3600);
            Duration d2 = new Duration(2, 45, 300);
            //Duration d3 = d1 + d2;
            //Duration d3 = d1 + 7800;
            Duration d3 = d1++;
            Console.WriteLine(d3);
        }
    }
}
