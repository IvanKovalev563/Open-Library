using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Open_Library.Models;

namespace Open_Library.ViewModels
{
    public class LoanDetailsModel
    {
        public Models.Client Client { get; set; }
        public Models.Book Book { get; set; }
        public Models.Loan Loan { get; set; }
    }
}