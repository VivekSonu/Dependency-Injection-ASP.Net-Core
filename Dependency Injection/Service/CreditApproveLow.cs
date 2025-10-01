using Dependency_Injection.Models;

namespace Dependency_Injection.Service
{
    public class CreditApproveLow : ICreditApproved
    {
        public double GetCreditApproved(CreditApplicaton creditApplicaton)
        {
            // have a different logic to calculate approval limit
            // we will hardcode to 50% of salary
            return creditApplicaton.Salary * .5;
        }
    }
}
