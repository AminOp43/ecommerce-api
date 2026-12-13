
namespace ECommerce.Domain.Exceptions
{
    // معادل 400
    public class DomainValidationException : DomainException
    {
        public DomainValidationException(string message) : base(message) { }
    }
}
