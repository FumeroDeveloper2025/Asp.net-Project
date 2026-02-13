

namespace domain.Common
{
    public abstract class Entity:CheckableObjects
    {
        public Guid Id { get; }
        protected Entity() { }

        protected Entity(Guid id) 
        {
            Id = id;
        }
        
    }
}
