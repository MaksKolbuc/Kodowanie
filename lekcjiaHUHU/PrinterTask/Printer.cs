using System;
using System.Collections.Generic;
using System.Text;

namespace PrinterTask
{
    internal class Printer
    {
        private string name;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
        private int paperCount;
        
        public int PaperCount
        {
            get
            {
                return paperCount;
            }
            set
            {
                if (value >= 0)
                {
                    paperCount = value;
                }
            }
        }

        public Printer(string nameConstruct, int paperCountConstruct)
        {
            name = nameConstruct;
            PaperCount = paperCountConstruct;
        }

        public bool Print(int pageCount)
        {
            if (PaperCount >= pageCount && pageCount >= 0)
            {
                PaperCount -= pageCount;
                return true;
            }
            return false;
        }
    }
}
