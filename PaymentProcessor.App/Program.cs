using PaymentProcessor.Core.Services;

new BankTransferProcessor(new Logger()).ProcessPayment("John Smith", 250.00m);
new CreditCardProcessor(new Logger()).ProcessPayment("Jane Doe", 99.99m);
new CryptoProcessor(new Logger()).ProcessPayment("Bob Jones", 0.05m);
new BankTransferProcessor(new Logger()).ProcessPayment("Alice Brown", -50.00m);