using domain.Common;
using domain.Students.Errors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Students.BusinessRules
{
    public class StudentCannotPassMoreThanOneYearAtTheSameTime(
        int currentYear,
        int newYear)
        : IBusinessRule
    {
        public Result Check()
        {
            if (currentYear + 1 < newYear)
                return Result.WithError(
                    StudentErrors.UpdateMoreThanOneYear);
            return Result.Success();
        }
    }
}
