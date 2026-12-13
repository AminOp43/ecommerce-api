namespace ECommerce.Domain.Exceptions
{
    // بهتره abstract باشه تا کسی مستقیم new DomainException() نزنه
    public abstract class DomainException : Exception
    {
        public DomainException( string message) : base(message) { }

    }
}
