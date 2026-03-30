namespace Contas.Domain.ValueObjects
{
    public record Money(decimal amount, string currency = "BRL")
    {
        public static Money Zero => new(0);

        public Money Add(Money other)
        {
            if (currency != other.currency)
                throw new InvalidOperationException("Different currencies.");
            return this with { amount = amount + other.amount };
        }
    }
}
