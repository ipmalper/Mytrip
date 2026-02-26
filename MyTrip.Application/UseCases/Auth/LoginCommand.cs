using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTrip.Application.UseCases.Auth
{
    
        public record LoginCommand(string Email, string Password);
    
}
