using System;
using System.Collections.Generic;
using System.Text;

namespace StackQueueNOMERvKLAS
{
    internal class Ex8
    {
        //static void Main(string[] args)
        //{
        //    Queue<string> normalRequests = new Queue<string>();
        //    Stack<string> urgentRequests = new Stack<string>();


        //    Console.WriteLine("\n===== ТЕХНИЧЕСКА ПОДДРЪЖКА =====");
        //    Console.WriteLine("1. Добавяне на обикновена заявка");
        //    Console.WriteLine("2. Добавяне на спешна заявка");
        //    Console.WriteLine("3. Обслужване на заявка");
        //    Console.WriteLine("4. Показване на всички заявки");
        //    Console.WriteLine("5. Брой чакащи заявки");
        //    Console.WriteLine("6. Изход");

        //    Console.Write("Изберете опция: ");
        //    int choice = int.Parse(Console.ReadLine());

        //    if (choice == 1)
        //    {
        //        Console.Write("Описание на заявката: ");
        //        string request = Console.ReadLine();

        //        normalRequests.Enqueue(request);

        //        Console.WriteLine("Добавена обикновена заявка.");
        //    }
        //    else if (choice == 2)
        //    {
        //        Console.Write("Описание на спешната заявка: ");
        //        string request = Console.ReadLine();

        //        urgentRequests.Push(request);

        //        Console.WriteLine("Добавена спешна заявка!");
        //    }
        //    else if (choice == 3)
        //    {
        //        if (urgentRequests.Count > 0)
        //        {
        //            string request = urgentRequests.Pop();

        //            Console.WriteLine("Обслужва се СПЕШНА заявка:");
        //            Console.WriteLine(request);
        //        }
        //        else if (normalRequests.Count > 0)
        //        {
        //            string request = normalRequests.Dequeue();

        //            Console.WriteLine("Обслужва се обикновена заявка:");
        //            Console.WriteLine(request);
        //        }
        //        else
        //        {
        //            Console.WriteLine("Няма чакащи заявки.");
        //        }
        //    }
        //    else if (choice == 4)
        //    {
        //        Console.WriteLine("\nСпешни заявки:");

        //        if (urgentRequests.Count > 0)
        //        {
        //            foreach (string request in urgentRequests)
        //            {
        //                Console.WriteLine(request);
        //            }
        //        }
        //        else
        //        {
        //            Console.WriteLine("Няма спешни заявки.");
        //        }

        //        Console.WriteLine("\nОбикновени заявки:");

        //        if (normalRequests.Count > 0)
        //        {
        //            foreach (string request in normalRequests)
        //            {
        //                Console.WriteLine(request);
        //            }
        //        }
        //        else
        //        {
        //            Console.WriteLine("Няма обикновени заявки.");
        //        }
        //    }
        //    else if (choice == 5)
        //    {
        //        int total = urgentRequests.Count + normalRequests.Count;

        //        Console.WriteLine("Спешни заявки: " + urgentRequests.Count);
        //        Console.WriteLine("Обикновени заявки: " + normalRequests.Count);
        //        Console.WriteLine("Общо чакащи заявки: " + total);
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
