using domain.Common;
using domain.Students.Errors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Students.BusinessRules
{
    internal class StudentMustBeYoungerThan65(
        long Age)
        : IBusinessRule
    {
        public Result Check()
        {
            if (Age > 65)
                return Result.WithError(
                    StudentErrors.OverAge);
            return Result.Success();
        }
    }
}
