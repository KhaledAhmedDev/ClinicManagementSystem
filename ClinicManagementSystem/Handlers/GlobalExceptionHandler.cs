using ClinicManagementSystem.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace ClinicManagementSystem.Handlers
{
    //Why
    //1-Asp.net core know that is the class that we handle in it globally all our exceptions
    //2-To Handle exception returned in any response we must implement method Try Handle Async
    public class GlobalExceptionHandler : IExceptionHandler
    {
        //1-httpContext : object reprsenet single operation of request and response
        //2- Exception :Exception that happened to be handled
        // return true => if ex handled
        //return false => pass to next handler
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            //IResult result;
            //if(exception is AppException ex)
            //{
            // result=  Results.Problem(statusCode: ex.StatusCode,
            //                     detail: ex.Message,
            //                     instance:httpContext.Request.Path);

            //}
            //else
            //{
            //    result = Results.Problem(statusCode: StatusCodes.Status500InternalServerError,
            //                             detail: "Unexpected error happen",
            //                              instance: httpContext.Request.Path);


            //}

            var result = exception is AppException ex ? Results.Problem(statusCode: ex.StatusCode,
                detail: ex.Message,
                instance: httpContext.Request.Path)
                : Results.Problem(statusCode: StatusCodes.Status500InternalServerError
                , detail: "An unexpected error happen", instance: httpContext.Request.Path);

            await result.ExecuteAsync(httpContext);
            //set Status Code of network equal status code of problem details Object
            //2-Set Response Content Type /application/json [problem]
            //3-Serialize problem details object into json
            //4-write json in response [catch http context]
            return true;

        }
    }
}
