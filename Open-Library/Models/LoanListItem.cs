using System;

namespace Open_Library.Models
{
    public class LoanListItem
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public DateTime LoanedAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
    }
}
