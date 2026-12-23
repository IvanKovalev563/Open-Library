using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Open_Library.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}