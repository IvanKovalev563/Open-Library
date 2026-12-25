using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Open_Library.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Select a client")]
        [Display(Name = "Client")]
        public int? ClientId { get; set; }

        [Required(ErrorMessage = "Select a book")]
        [Display(Name = "Book")]
        public int? BookId { get; set; }

        public IEnumerable<SelectListItem> Clients { get; set; }
        public IEnumerable<SelectListItem> Books { get; set; }
    }
}