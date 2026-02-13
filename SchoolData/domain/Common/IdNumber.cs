using System.Numerics;

namespace domain.Common
{
    public abstract class IdNumber : ValueObject, IdGet
    {
        public string Id { get; private set; } = string.Empty;

        public IdNumber(string id)
        {
            this.Id = id;
        }

        public abstract int Get(); 


    }
}