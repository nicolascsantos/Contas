using Contas.Domain.Enums;
using Contas.Domain.SeedWork;
using Contas.Domain.ValueObjects;

namespace Contas.Domain.Entity
{
    public class Account : AggregateRoot
    {
        public Guid UserId { get; private set; }

        public string Name { get; private set; } = default!;

        public AccountType AccountType { get; private set; }

        public Money InitialBalance { get; private set; } = default!;

        public bool IsActive { get; private set; } = true;

        public Account(
            Guid userId,
            string name,
            AccountType accountType,
            Money initialBalance
        )
        {
            UserId = userId;
            Name = name;
            AccountType = accountType;
            InitialBalance = initialBalance;
        }
        
        public Account() {}


        public void Activate()
            => IsActive = true;
        
        public void Deactivate()
            => IsActive = false;
    }
}
