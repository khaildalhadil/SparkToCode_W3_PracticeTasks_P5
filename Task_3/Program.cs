using System;
using System.Collections.Generic;

Stack<string> history = new Stack<string>();

for (int i = 0; i < 3; i++)
{
    Console.Write("Enter website URL: ");
    string url = Console.ReadLine();

    history.Push(url);
}

Console.WriteLine("\nPressing Back...");

history.Pop();

Console.WriteLine("You landed on: " + history.Peek());