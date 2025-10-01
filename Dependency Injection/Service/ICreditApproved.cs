using Dependency_Injection.Models;

namespace Dependency_Injection.Service
{
    public interface ICreditApproved
    {
        double GetCreditApproved(CreditApplicaton creditApplicaton);
    }
}
