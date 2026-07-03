# Payment Processor

Processes various payment types (bank transfers, credit cards, cryptocurrency) with asynchronous completion tracking and transaction result reporting.

## Key Components
- **Models**: `Result` (payment operation outcome)
- **Interfaces**: `ILogger` (system logging interface)
- **Services**: `BankTransferProcessor`, `CreditCardProcessor`, `CryptoProcessor`, `PaymentProcessor` (orchestrator)

## Functionality
- Processes payments through different payment gateways
- Handles processing completion with success/failure status
- Calculates transaction totals with weighted multipliers
- Provides comprehensive payment result reporting
- Supports multiple payment channels and routing

## Usage
1. Create PaymentProcessor with requisite payment services
2. Process transactions through specific payment types
3. Monitor processing completion and results
4. Retrieve transaction totals from processed operations