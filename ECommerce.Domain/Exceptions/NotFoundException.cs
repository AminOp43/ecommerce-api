
namespace ECommerce.Domain.Exceptions
{
    // معادل 404 
    public class NotFoundException : DomainException
    {
        public NotFoundException(string message) : base(message) { }
    }
}
