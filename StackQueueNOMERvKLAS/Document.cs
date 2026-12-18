using System;
using System.Collections.Generic;
using System.Text;

namespace StackQueueNOMERvKLAS
{

     internal class Document
    {
        private string fileName;
        private int pages;

        public string FileName
        {
            get { return fileName; }
            set { fileName = value; }
        }

        public int Pages
        {
            get { return pages; }
            set
            {
                if (value > 0)
                    pages = value;
            }
        }

        public Document(string fileName, int pages)
        {
            this.fileName = fileName;
            Pages = pages;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"{FileName} - {Pages} pages");
        }
    }

}
