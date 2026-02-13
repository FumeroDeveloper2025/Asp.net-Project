using domain.Common;
using domain.Students.Errors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace domain.Students.BusinessRules
{
    public class StudentCannotGoBackAScholarYear(
        int currentYear,
        int newYear)
        : IBusinessRule
    {
        public Result Check()
        {
            if (currentYear > newYear)
                return Result.WithError(
                    StudentErrors.UpdateToPreviousYear);
            return Result.Success();
        }
    }
}
}
