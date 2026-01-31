
using domain.Common;
using System.Numerics;

namespace domain.Students
{
    public class IdNumber : ValueObject
    {
        public string Id { get; private set; } = string.Empty;

        public IdNumber(string id)
        {
            Id = id;
        }

        public int GetAge()
        {
            // Tomamos los primeros 6 dígitos
            string fechaStr = Id.Substring(0, 6);

            // Extraemos año, mes y día
            int year = int.Parse(fechaStr.Substring(0, 2));
            int month = int.Parse(fechaStr.Substring(2, 2));
            int day = int.Parse(fechaStr.Substring(4, 2));

            // Ajustamos el año: si es mayor que el año actual % 100, asumimos siglo XX (1900s), si no, siglo XXI (2000s)
            int currentYear = DateTime.Now.Year % 100; int century = (year > currentYear) ? 1900 : 2000; year += century;

            // Creamos la fecha de nacimiento
            DateTime birthDate = new DateTime(year, month, day);

            // Calculamos la edad
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;

            // Ajustamos si aún no ha cumplido años este año
            if (birthDate > today.AddYears(-age))
                age--;


            return age;
        }
        public override IEnumerable<object> GetEqualityComponents()
        {
            yield return Id;
        }

    }
}