using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Open_Library.Services
{
    public class OperationResult
    {
        public bool Success { get; set; }
        public string Error { get; set; }

        public static OperationResult Ok()
        {
            return new OperationResult { Success = true };
        }

        public static OperationResult Fail(string error)
        {
            return new OperationResult { Success = false, Error = error };
        }
    }
}