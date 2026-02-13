using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Common
{
    public enum ErrorType
    {
        NotFound,
        Validation,
        Unauthorized,
        Forbidden,
        Conflict,
        InternalServerError
    }
}
