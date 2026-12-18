using System;
using System.Collections.Generic;
using System.Text;

namespace StackQueueNOMERvKLAS
{
    internal class Ex7
    {
        //static void Main(string[] args)
        //{
        //    Stack<string> backStack = new Stack<string>();
        //    Stack<string> forwardStack = new Stack<string>();

        //    string currentPage = "Начална страница";

        //    int choice = 0;

        //    while (choice != 5)
        //    {
        //        Console.WriteLine("\n===== МЕНЮ УЕББРАУЗЪР=====");
        //        Console.WriteLine("1. Посещение на нова страница");
        //        Console.WriteLine("2. Back");
        //        Console.WriteLine("3. Forward");
        //        Console.WriteLine("4. Текуща страница");
        //        Console.WriteLine("5. Изход");

        //        Console.Write("Изберете опция: ");
        //        choice = int.Parse(Console.ReadLine());

        //        if (choice == 1)
        //        {
        //            Console.Write("Въведете адрес: ");
        //            string newPage = Console.ReadLine();

        //            backStack.Push(currentPage);
        //            currentPage = newPage;

        //            forwardStack.Clear();

        //            Console.WriteLine("Посетена страница: " + currentPage);
        //        }
        //        else if (choice == 2)
        //        {
        //            if (backStack.Count > 0)
        //            {
        //                forwardStack.Push(currentPage);

        //                currentPage = backStack.Pop();

        //                Console.WriteLine("Back: " + currentPage);
        //            }
        //            else
        //            {
        //                Console.WriteLine("Няма предишна страница!");
        //            }
        //        }
        //        else if (choice == 3)
        //        {
        //            if (forwardStack.Count > 0)
        //            {
        //                backStack.Push(currentPage);

        //                currentPage = forwardStack.Pop();

        //                Console.WriteLine("Forward: " + currentPage);
        //            }
        //            else
        //            {
        //                Console.WriteLine("Няма следваща страница!");
        //            }
        //        }
        //        else if (choice == 4)
        //        {
        //            Console.WriteLine("Текуща страница: " + currentPage);
        //        }
        //        else if (choice == 5)
        //        {
        //            Console.WriteLine("Изход от браузъра.");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Невалидна опция!");
        //        }
        //    }
        //}
    }
}
