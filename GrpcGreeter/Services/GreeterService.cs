using Grpc.Core;

namespace GrpcGreeter.Services
{
    public class GreeterService(ILogger<GreeterService> logger) : 
        Greeter.GreeterBase
    {
        public override Task<HelloReply> SayHello(
            HelloRequest request, ServerCallContext context)
        {
            logger.LogInformation("The message is received from {Name}", request.Name);
            var httpContext = context.GetHttpContext();
            var clientCertificate = httpContext.Connection.ClientCertificate;

            return Task.FromResult(new HelloReply
            {
                Message = $"Hello {request.Name} from {clientCertificate?.Issuer ?? "Unknown"}"
            });
        }
    }
}
