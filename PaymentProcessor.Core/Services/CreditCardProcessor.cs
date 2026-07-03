using PaymentProcessor.Core.Interfaces;
using PaymentProcessor.Core.Models;

namespace PaymentProcessor.Core.Services
{
    public class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(ILogger logger) : base(logger)
        {
        }

        public override Result<string> ExecutePayment(string recipient, decimal amount)
        {
            return Result<string>.Ok($"Success: CARD charged £{amount} to {recipient}");
        }
    }
}
