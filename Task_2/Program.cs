using System;
using System.Collections.Generic;

List<string> tasks = new List<string>();

for (int i = 0; i < 5; i++)
{
    Console.Write("Enter task " + (i + 1) + ": ");
    string task = Console.ReadLine();

    tasks.Add(task);
}

Console.WriteLine("\nTo-Do List:");

int number = 1;

foreach (string task in tasks)
{
    Console.WriteLine(number + ". " + task);
    number++;
}