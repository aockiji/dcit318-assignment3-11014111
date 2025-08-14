using FinanceManagementSystem.Models;
using FinanceManagementSystem.Processors;

namespace FinanceManagementSystem
{
    internal class FinanceApp
    {
        private List<Transaction> _transactions = new List<Transaction>();
        public void Run()
        {
            var account = new SavingsAccount("001", 1000);

            var transaction1 = new Transaction(1, DateTime.Now, 150m, "Groceries");
            var transaction2 = new Transaction(2, DateTime.Now, 200m, "Utilities");
            var transaction3 = new Transaction(3, DateTime.Now, 50m, "Entertainment");

            var mobileProcessor = new MobileMoneyProcessor();
            var bankProcessor = new BankTransferProcessor();
            var cryptoProcessor = new CryptoWalletProcessor();

            mobileProcessor.Process(transaction1);
            account.ApplyTransaction(transaction1);
            _transactions.Add(transaction1);

            bankProcessor.Process(transaction2);
            account.ApplyTransaction(transaction2);
            _transactions.Add(transaction2);

            cryptoProcessor.Process(transaction3);
            account.ApplyTransaction(transaction3);
            _transactions.Add(transaction3);

        }
    }
}
