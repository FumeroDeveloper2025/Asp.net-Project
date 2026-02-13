using domain.Common;

namespace domain.Students
{
    public class Student : Entity
    {
        public string Names { get; private set; } = string.Empty;

        public string LastNames { get; private set; } = string.Empty;

        public IdNumberStudent Id { get; private set; } = new IdNumberStudent(string.Empty);

        public int ScholarYear { get; private set; }

        private Student()
        {

        }


    }
}
