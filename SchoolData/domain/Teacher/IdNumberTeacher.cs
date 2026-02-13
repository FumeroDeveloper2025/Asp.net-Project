using domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace domain.Teacher
{
    public class IdNumberTeacher : IdNumber

    {

        IdNumberTeacher(string id) : base(id)
        {
       
        }

        public override int Get()
        {
            if(Id[0].Equals("0"))
            {
                return (int.Parse(Id.Substring(0, 1))) + 2000;
            }
            else
            {
                return (int.Parse(Id.Substring(0, 1)))+ 1900 ;
            }
                


        }
        public override IEnumerable<object> GetEqualityComponents()
        {
            yield return Id;
        }

    }
}
