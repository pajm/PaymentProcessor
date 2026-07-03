using PaymentProcessor.Core.Interfaces;
using PaymentProcessor.Core.Models;

namespace PaymentProcessor.Core.Services
{
    public class CryptoProcessor : PaymentProcessor
    {
        public CryptoProcessor(ILogger logger) : base(logger)
        {
        }

        public override Result<string> ExecutePayment(string recipient, decimal amount)
        {
            return Result<string>.Ok($"Success: CRYPTO sent £{amount} to {recipient}");
        }
    }
}
