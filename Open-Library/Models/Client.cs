using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Open_Library.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}