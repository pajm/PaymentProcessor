using PaymentProcessor.Core.Interfaces;
using PaymentProcessor.Core.Models;

namespace PaymentProcessor.Core.Services
{
    public class BankTransferProcessor : PaymentProcessor
    {
        public BankTransferProcessor(ILogger logger) : base(logger)
        {
        }

        public override Result<string> ExecutePayment(string recipient, decimal amount)
        {
            return Result<string>.Ok($"Success: BANK-TRANSFER confirmed £{amount} to {recipient}");
        }
    }
}
