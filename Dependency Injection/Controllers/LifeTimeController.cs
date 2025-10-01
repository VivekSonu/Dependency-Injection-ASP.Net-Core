using Dependency_Injection.Service.LifeTimeExample;
using Microsoft.AspNetCore.Mvc;

namespace Dependency_Injection.Controllers
{
    public class LifeTimeController : Controller
    {
        private readonly TransientService _transientService;
        private readonly ScopedService    _scopedService;
        private readonly SingletonService _singletonService;

        public LifeTimeController(TransientService transientService,ScopedService scopedService,SingletonService singletonService)
        {
            _transientService = transientService;
            _scopedService = scopedService;
            _singletonService = singletonService;
        }
        public IActionResult Index()
        {
            var messages = new List<string>
            {
                HttpContext.Items["CustomMiddlewareTransient"].ToString(),
                $"Transient Controller - {_transientService.GetGuid()}",
                HttpContext.Items["CustomMiddlewareScoped"  ].ToString(),
                $"Scoped Controler - {_scopedService.GetGuid()}",
                HttpContext.Items["CustomMiddlewareSingleton"].ToString(),
                $"Scoped Controler - {_singletonService.GetGuid()}"
            };

            return View(messages);
        }
    }
}
