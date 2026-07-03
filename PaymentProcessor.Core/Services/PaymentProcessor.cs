using PaymentProcessor.Core.Interfaces;
using PaymentProcessor.Core.Models;

namespace PaymentProcessor.Core.Services
{
    public abstract class PaymentProcessor
    {
        private readonly ILogger _logger;
        protected PaymentProcessor(ILogger logger)
        {
            _logger = logger;
        }

        public void ProcessPayment(string recipient, decimal amount)
        {
            _logger.Log($"Processing payment of £{amount} to {recipient}");
            if (amount <= 0)
            {
                _logger.Log($"Failed: Amount must be positive");
            }
            else
            {
                var result = ExecutePayment(recipient, amount);

                if (!result.IsSuccess) Result<string>.Fail("Failed: Payment Failed");
                _logger.Log(result.Value);
            }
        }

        protected abstract Result<string> ExecutePayment(string recipient, decimal amount);
    }
}
