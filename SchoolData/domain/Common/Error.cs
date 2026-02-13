using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Common
{
    public class Error
    {
        private string v1;
        private ErrorType conflict;
        private string v2;

        public string Code { get; }
        public string Message { get; }

        public ErrorType Type { get; } 
        public Error(string code, string message, ErrorType type)
        {
            Code = code;
            Message = message;
            Type = type;
        }

        public Error(string v1, ErrorType conflict, string v2)
        {
            this.v1 = v1;
            this.conflict = conflict;
            this.v2 = v2;
        }
    }
}
