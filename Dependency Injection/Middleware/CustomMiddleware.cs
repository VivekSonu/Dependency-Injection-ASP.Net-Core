using Dependency_Injection.Service.LifeTimeExample;

namespace Dependency_Injection.Middleware
{
    public class CustomMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly TransientService _transientService;

        public CustomMiddleware(RequestDelegate next, TransientService transientService)
        {
            _next = next;

            //when you inject dependency in cunstructor , all types of injection will behave like singleton injection
            //this is because the middleware object is created once when the application runs
            _transientService = transientService;
        }

        public async Task InvokeAsync(HttpContext content,TransientService transientService,
            ScopedService scopedService,SingletonService singletonService)
        {
            //content.Items.Add("CustomMiddlewareTransient","Transient Middleware - "+transientService.GetGuid());
            content.Items.Add("CustomMiddlewareTransient","Transient Middleware - "+_transientService.GetGuid());

            //This is to illustrate that when you inject dependency in Middleware it will work differently for cunstructor injection and action injection 

            content.Items.Add("CustomMiddlewareScoped", "Scoped Middleware - " + scopedService.GetGuid());
            content.Items.Add("CustomMiddlewareSingleton", "Singleton Middleware - " + singletonService.GetGuid());

            await _next(content);
        }
    }
}
