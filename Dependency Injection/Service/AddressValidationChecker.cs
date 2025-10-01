using Dependency_Injection.Models;

namespace Dependency_Injection.Service
{
    public class AddressValidationChecker : IValidationChecker
    {
        public string ErrorMessage => "Location validation failed";
        public bool ValidatorLogic(CreditApplicaton model)
        {
            if(model.PostalCode<=0 || model.PostalCode>=99999)
            {
                return false;
            }
            return true;
        }
    }
}
