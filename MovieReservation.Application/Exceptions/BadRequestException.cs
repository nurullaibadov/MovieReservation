using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Exceptions
{
    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message)
        {
        }

        public List<string> Errors { get; set; } = new List<string>();

        public BadRequestException(string message, List<string> errors) : base(message)
        {
            Errors = errors;
        }
    }
}
