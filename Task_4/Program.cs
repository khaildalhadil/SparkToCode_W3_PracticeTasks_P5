using System;
using System.Collections.Generic;

Queue<string> customers = new Queue<string>();

for (int i = 0; i < 3; i++)
{
    Console.Write("Enter customer name: ");
    string name = Console.ReadLine();

    customers.Enqueue(name);
}

string servedCustomer = customers.Dequeue();

Console.WriteLine("\nServing customer: " + servedCustomer);