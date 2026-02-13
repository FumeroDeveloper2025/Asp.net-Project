using domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Teacher
{
    public class Teacher : Entity
    {
        public string Name { get; private set; } = string.Empty;
        public string subject { get;  private set; } = string.Empty;
        public IdNumberTeacher Id { get; private set; }
        public Category category { get; private set; } 

        Teacher(IdNumberTeacher Id, Category category ) 
        { 
            this.Id = Id;
            this.category = category; 
        }


    }
}
