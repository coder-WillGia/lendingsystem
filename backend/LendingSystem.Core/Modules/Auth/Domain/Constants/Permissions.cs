namespace LendingSystem.Core.Modules.Auth.Domain.Constants
{
    public static class Permissions
    {
        public const string UsersManage = "users.manage";
        public const string CollectorsManage = "collectors.manage";
        
        public const string CustomersRead = "customers.read";
        public const string CustomersCreate = "customers.create";
        public const string CustomersUpdate = "customers.update";
        
        public const string LoansRead = "loans.read";
        public const string LoansReadOwn = "loans.read.own";
        public const string LoansCreate = "loans.create";
        
        public const string PaymentsRead = "payments.read";
        public const string PaymentsReadOwn = "payments.read.own";
        public const string PaymentsCreate = "payments.create";
        
        public const string ExpensesRead = "expenses.read";
        public const string ExpensesReadOwn = "expenses.read.own";
        public const string ExpensesCreate = "expenses.create";
        public const string ExpensesApprove = "expenses.approve";
        
        public const string CashMovementsRead = "cash_movements.read";
        public const string CashMovementsReadOwn = "cash_movements.read.own";
        public const string CashMovementsCreate = "cash_movements.create";
        
        public const string ReportsRead = "reports.read";
    }
}