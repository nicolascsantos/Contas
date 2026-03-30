namespace Contas.Domain.SeedWork
{
    public abstract class Entity
    {
        public Guid Id { get; private set; }

        private readonly List<IDomainEvent> _events = [];

        public IReadOnlyList<IDomainEvent> DomainEvents => _events.AsReadOnly();

        protected void Raise(IDomainEvent @event) => _events.Add(@event);

        public void ClearEvents() => _events.Clear();

        protected Entity()
            => Id = Guid.NewGuid();
        
    }
}
