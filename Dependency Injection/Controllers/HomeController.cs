using System.Diagnostics;
using Dependency_Injection.Data;
using Dependency_Injection.Models;
using Dependency_Injection.Models.ViewModels;
using Dependency_Injection.Service;
using Dependency_Injection.Utility.AppSettingsClasses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Dependency_Injection.Controllers
{
    public class HomeController : Controller
    {
        public HomeVM homeVM { get; set; }
        private readonly IMarketForecaster _marketForecaster;
        private readonly ICreditValidator _creditValidator;
        private readonly ApplicationDbContext _db;
        private readonly ILogger _logger;
        //private readonly StripeSettings _stripeOptions;
        //private readonly SendGridSettings _sendGridOptions;
        //private readonly TwilioSettings _twilioOptions;
        private readonly WazeForecastSettings _wazeOptions;

        [BindProperty]
        public CreditApplicaton CreditModel { get; set; }

        public HomeController(IMarketForecaster marketForecaster,

            //Constructor Injection moved to Action Injection
            //IOptions<StripeSettings> stripeOptions,
            //IOptions<SendGridSettings> sendGridOptions,
            //IOptions<TwilioSettings> twilioOptions,

            IOptions<WazeForecastSettings> wazeOptions,
            ICreditValidator creditValidator,
            ApplicationDbContext db,
            ILogger<HomeController>logger
            )
        {
            homeVM = new HomeVM();
            _logger = logger;
            _marketForecaster = marketForecaster;

            //Constructor Injection moved to Action Injection
            //_stripeOptions=stripeOptions.Value;
            //_sendGridOptions = sendGridOptions.Value;
            //_twilioOptions = twilioOptions.Value;
            _creditValidator = creditValidator;
            _wazeOptions = wazeOptions.Value;
            _db = db;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("Home Controller Index Action Called");
            MarketResult currentMarket = _marketForecaster.GetMarketPrediction();

            switch(currentMarket.MarketCondition)
            {
                case MarketCondition.StableDown:
                    homeVM.MarketForecast = "Market shows signs to go down in a stable state";
                    break;
                case MarketCondition.StableUp:
                    homeVM.MarketForecast = "Market shows signs to go up in a stable state";
                    break;
                case MarketCondition.Volatile:
                    homeVM.MarketForecast = "Market shows signs of volatility";
                    break;
                default:
                    homeVM.MarketForecast = "Apply for credit card using our application";
                    break;
            }
            _logger.LogInformation("Home Controller Index Action Ended");
            return View(homeVM);
        }

        public IActionResult AllConfigSettings(
            //Example of Injecting Dependency in action
            [FromServices] IOptions<StripeSettings> stripeOptions,
            [FromServices] IOptions<SendGridSettings> sendGridOptions,
            [FromServices] IOptions<TwilioSettings> twilioOptions
            )
        {
            List<string> messages = new List<string>();
            messages.Add($"Waze config - Forecast Tracker: "+_wazeOptions.ForecastTrackerEnabled);

            messages.Add($"Stripe Publishable Key: "+ stripeOptions.Value.PublishableKey);
            messages.Add($"Stripe Secret Key: "+ stripeOptions.Value.SecretKey);
            messages.Add($"Send Grid Key: "+ sendGridOptions.Value.SendGridKey);
            messages.Add($"Twilio Phone: "+ twilioOptions.Value.PhoneNumber);
            messages.Add($"Twilio STD: "+ twilioOptions.Value.AccountSid);
            messages.Add($"Twilio Token: "+ twilioOptions.Value.AuthToken);

            return View(messages);
        }

        public IActionResult CreditApplication()
        {
            CreditModel = new CreditApplicaton();
            return View(CreditModel);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        [ActionName("CreditApplication")]
        public async Task<IActionResult> CreditApplicationPOST(
            CreditApplicaton creditModel,
            [FromServices] Func<CreditApprovedEnum,ICreditApproved> _creditService
        )
        {
            if (ModelState.IsValid)
            {
                var (validationPassed, errorMessage) = await _creditValidator.PassAllValidations(creditModel);

                CreditResult creditResult = new CreditResult()
                {
                    ErrorList = errorMessage,
                    CreditID = 0,
                    Success = validationPassed
                };
                if(validationPassed)
                {
                    creditModel.CreditApproved = _creditService(
                        creditModel.Salary > 50000 ? 
                        CreditApprovedEnum.High : CreditApprovedEnum.Low)
                        .GetCreditApproved(creditModel);

                    //add record to database
                    _db.CreditApplicatonModel.Add(creditModel);
                    _db.SaveChanges();
                    creditResult.CreditID= creditModel.Id;
                    creditResult.CreditApproved= creditModel.CreditApproved;
                    return RedirectToAction(nameof(CreditResult),creditResult);
                }
                else
                {
                    return RedirectToAction(nameof(creditResult),creditResult);
                }
            }
            return View(creditModel);
        }

        public IActionResult CreditResult(CreditResult creditResult)
        {
            return View(creditResult);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
