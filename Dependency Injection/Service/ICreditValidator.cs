using Dependency_Injection.Models;

namespace Dependency_Injection.Service
{
    public interface ICreditValidator
    {
        Task<(bool, IEnumerable<string>)> PassAllValidations(CreditApplicaton model);
    }
}
