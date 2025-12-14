using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Production_Grade_C__Web_API.ProductCatalog.Api.Filters
{
    public class ApiExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var errorResponse = new
            {
                context.Exception.Message,
                Details = context.Exception.StackTrace
            };

            context.Result = new ObjectResult(errorResponse)
            {
                StatusCode = 500
            };
        }
    }
}
