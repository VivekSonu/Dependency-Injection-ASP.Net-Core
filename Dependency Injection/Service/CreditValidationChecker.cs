using Dependency_Injection.Models;

namespace Dependency_Injection.Service
{
    public class CreditValidationChecker : IValidationChecker
    {
        public string ErrorMessage => "You did not meet Age/Salary/Credit requirements.";

        public bool ValidatorLogic(CreditApplicaton model)
        {
            if(DateTime.Now.AddYears(-18)<model.DOB)
            {
                return false;
            }
            if(model.Salary<10000)
            {
                return false;
            }
            return true;
        }
    }
}
