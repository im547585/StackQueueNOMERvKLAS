using System;
using System.Collections.Generic;
using System.Text;

namespace StackQueueNOMERvKLAS
{
    internal class Ex
    {
        //static void Main(string[] args)
        //{
        //    Queue<Document> documents = new Queue<Document>();

        //    Console.WriteLine("\n===== МЕНЮ =====");
        //    Console.WriteLine("1. Добавяне на документ");
        //    Console.WriteLine("2. Отпечатване на следващ документ");
        //    Console.WriteLine("3. Показване на следващ документ");
        //    Console.WriteLine("4. Показване на всички документи");
        //    Console.WriteLine("5. Общ брой чакащи страници");
        //    Console.WriteLine("6. Изход");
        //    Console.Write("Изберете опция: ");

        //    int choice = int.Parse(Console.ReadLine());

        //    if (choice == 1)
        //    {
        //        Console.Write("Име на файл: ");
        //        string fileName = Console.ReadLine();

        //        Console.Write("Брой страници: ");
        //        int pages = int.Parse(Console.ReadLine());

        //        if (pages > 0)
        //        {
        //            Document doc = new Document(fileName, pages);
        //            documents.Enqueue(doc);

        //            Console.WriteLine("Документът е добавен успешно!");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Броят страници трябва да е положителен!");
        //        }
        //    }
        //    else if (choice == 2)
        //    {
        //        if (documents.Count > 0)
        //        {
        //            Document doc = documents.Dequeue();

        //            Console.WriteLine("Отпечатване на документ:");
        //            doc.PrintInfo();

        //            Console.WriteLine("Документът е отпечатан успешно!");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Няма документи за печат.");
        //        }
        //    }
        //    else if (choice == 3)
        //    {
        //        if (documents.Count > 0)
        //        {
        //            Console.WriteLine("Следващ документ:");
        //            documents.Peek().PrintInfo();
        //        }
        //        else
        //        {
        //            Console.WriteLine("Няма чакащи документи.");
        //        }
        //    }
        //    else if (choice == 4)
        //    {
        //        if (documents.Count > 0)
        //        {
        //            Console.WriteLine("Чакащи документи:");

        //            foreach (Document doc in documents)
        //            {
        //                doc.PrintInfo();
        //            }
        //        }
        //        else
        //        {
        //            Console.WriteLine("Няма чакащи документи.");
        //        }
        //    }
        //    else if (choice == 5)
        //    {
        //        int totalPages = 0;

        //        foreach (Document doc in documents)
        //        {
        //            totalPages += doc.Pages;
        //        }

        //        Console.WriteLine("Общ брой чакащи страници: " + totalPages);
        //    }
        //    else if (choice == 6)
        //    {
        //        Console.WriteLine("Излизане от програмата...");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Невалидна опция!");
        //    }
        //}
    }
}

