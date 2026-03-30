namespace Contas.Domain.SeedWork
{
    public interface IDomainEvent
    {
        public DateTime OccurredOn { get; }
    }
}
