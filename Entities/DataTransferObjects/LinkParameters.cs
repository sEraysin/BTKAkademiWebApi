using Microsoft.AspNetCore.Http;

namespace Entities.RequestFeatures
{
    public class LinkParameters
    {
        public BookParameters BookParameters { get; set; }
        public HttpContext HttpContext { get; set; }

        public LinkParameters(
            BookParameters bookParameters,
            HttpContext httpContext)
        {
            BookParameters = bookParameters;
            HttpContext = httpContext;
        }
    }
}