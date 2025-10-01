using Dependency_Injection.Models;

namespace Dependency_Injection.Service
{
    public class CreditValidator : ICreditValidator
    {
        private readonly IEnumerable<IValidationChecker> _validations;

        public CreditValidator(IEnumerable<IValidationChecker> validations)
        {
            _validations = validations;
        }
        public async Task<(bool, IEnumerable<string>)> PassAllValidations(CreditApplicaton model)
        {
            bool validationsPassed=true;

            List<string> errorsMessages=new List<string>();

            foreach(var validation in _validations)
            {
                if(!validation.ValidatorLogic(model))
                {
                    //Error
                    errorsMessages.Add(validation.ErrorMessage);
                    validationsPassed = false;
                }
            }

            return (validationsPassed, errorsMessages);
        }
    }
}
