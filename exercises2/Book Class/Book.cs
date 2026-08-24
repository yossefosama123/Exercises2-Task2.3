using System;
using System.Collections.Generic;
using System.Text;

namespace exercises2.Book_Class
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public bool IsAvailable { get; set; } = true;
        public DateTime CheckOutTime { get; set; }
        public DateTime ReturnTime { get; set; }



        

    }
}
