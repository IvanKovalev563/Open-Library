using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Open_Library.Models
{
    public class Loan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int ClientId { get; set; }
        public DateTime LoanedAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
    }
}