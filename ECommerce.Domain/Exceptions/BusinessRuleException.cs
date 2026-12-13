
namespace ECommerce.Domain.Exceptions
{
    // معادل 409
    public class BusinessRuleException:DomainException
    {
        public BusinessRuleException(string message) : base(message) { }
    }
}
