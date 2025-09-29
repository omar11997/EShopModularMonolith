using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Shared.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse>
        (ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull, IRequest<TResponse>
        where TResponse : notnull
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            logger.LogInformation("[Start] handle request= {request} - response= {response} -- {request}", typeof(TRequest).Name, typeof(TResponse).Name,request);

            var timer = new Stopwatch();

            timer.Start();

            var response = await next();

            timer.Stop();

            var timeToken = timer.Elapsed;

            if (timeToken.Seconds > 3)
                logger.LogWarning("[Performance] the request {request} took {taketime} seconds", typeof(TRequest).Name, timeToken.Seconds);

            logger.LogInformation("[End] handled {request} - with {response}", typeof(TRequest).Name, typeof(TResponse).Name);


            return response;
        }
    }
}
