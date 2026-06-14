using System;
namespace HelloWorld 
{
    class Program{
    static void Main(string[] args){
        // introduction
        // Console.WriteLine("Hello World!!");

        // variable and const

        // int a = 12;
        // int b = 43;
        Console.WriteLine("Result +"+(a+b));
        Console.WriteLine("Result -"+(a-b));
        Console.WriteLine("Result *"+(a*b));
        Console.WriteLine("Result "+(a/b));

        // const int myNum = 14;
        myNum = 23;
        Console.Write(myNum);

        // multi variable 
        int a, b, c;
        a = b = c = 2003;
        Console.Write(a-b/c);
    }
}
}