using System;
using System.Collections.Generic;
using System.Text;

namespace StackQueueNOMERvKLAS
{
    internal class Ex6
    {
        //static void Main(string[] args)
        //{
        //    const int TOTAL_TICKETS = 100;

        //    int remainingTickets = TOTAL_TICKETS;

        //    Queue<string> visitors = new Queue<string>();

        //    Console.WriteLine("\n===== ГИШЕ БИЛЕТИ =====");
        //    Console.WriteLine("1. Добавяне на посетител");
        //    Console.WriteLine("2. Обслужване на посетител");
        //    Console.WriteLine("3. Следващ посетител");
        //    Console.WriteLine("4. Брой чакащи посетители");
        //    Console.WriteLine("5. Проверка дали опашката е празна");
        //    Console.WriteLine("6. Изход");

        //    Console.Write("Изберете опция: ");
        //    int choice = int.Parse(Console.ReadLine());

        //    if (choice == 1)
        //    {
        //        if (remainingTickets > visitors.Count)
        //        {
        //            Console.Write("Име на посетител: ");
        //            string name = Console.ReadLine();

        //            visitors.Enqueue(name);

        //            Console.WriteLine("Added: " + name);
        //        }
        //        else
        //        {
        //            Console.WriteLine("Няма свободни билети!");
        //        }
        //    }
        //    else if (choice == 2)
        //    {
        //        if (visitors.Count > 0 && remainingTickets > 0)
        //        {
        //            string served = visitors.Dequeue();

        //            remainingTickets--;

        //            Console.WriteLine("Served: " + served);
        //            Console.WriteLine("Оставащи билети: " + remainingTickets);
        //        }
        //        else
        //        {
        //            Console.WriteLine("Няма чакащи посетители.");
        //        }
        //    }
        //    else if (choice == 3)
        //    {
        //        if (visitors.Count > 0)
        //        {
        //            Console.WriteLine("Next: " + visitors.Peek());
        //        }
        //        else
        //        {
        //            Console.WriteLine("Няма чакащи посетители.");
        //        }
        //    }
        //    else if (choice == 4)
        //    {
        //        Console.WriteLine("Чакащи посетители: " + visitors.Count);
        //    }
        //    else if (choice == 5)
        //    {
        //        if (visitors.Count == 0)
        //        {
        //            Console.WriteLine("Опашката е празна.");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Опашката не е празна.");
        //        }
        //    }
        //    else if (choice == 6)
        //    {
        //        Console.WriteLine("Изход от програмата.");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Невалидна опция!");
        //    }
        //}
    }
}

