using System;

class Program
{
    static int Main(string[] args)
    {

        if(args.Length == 0)
        {
            Console.WriteLine("You must provide at least one argument.");
            return 1
        }

        Console.WriteLine("Arguments : " + string.Join(" ", args));
        return 0;
    }
}