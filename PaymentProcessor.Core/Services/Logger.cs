using PaymentProcessor.Core.Interfaces;

namespace PaymentProcessor.Core.Services
{
    public class Logger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[Log]: {message}");
        }
    }
}
