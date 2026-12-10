using System;

namespace MyConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            Console.WriteLine("usage: app_name [options] required_input");
            Console.WriteLine("  options: ");
            Console.WriteLine("    -a, --argument    Does something");
            Console.WriteLine("    -b required       Does something with required");
            Console.WriteLine("    -c, --command required");
            Console.WriteLine("    -d [optlistitem1 optlistitem2]");
            Console.ReadKey();
        }
    }
}
