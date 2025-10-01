using Dependency_Injection.Models;

namespace Dependency_Injection.Service
{
    public interface IValidationChecker
    {
        bool ValidatorLogic(CreditApplicaton model);
        string ErrorMessage {  get; }
    }
}
