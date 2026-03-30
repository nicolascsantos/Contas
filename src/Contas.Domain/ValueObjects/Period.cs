namespace Contas.Domain.ValueObjects
{
    public record Period(DateOnly Start, DateOnly End)
    {
        public static Period CurrentMonth()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var start = new DateOnly(today.Year, today.Month, 1);
            var end = start.AddMonths(1).AddDays(-1);
            return new Period(start, end);
        }

        public bool Contains(DateOnly date) => date >= Start && date <= End;
    }
}
