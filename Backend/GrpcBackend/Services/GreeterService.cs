using Grpc.Core;
using GrpcBackend.Protos;

namespace GrpcBackend.Services;

public class GreeterService : GrpcBackend.Protos.GreeterService.GreeterServiceBase
{
    private readonly ILogger<GreeterService> _logger;
    public GreeterService(ILogger<GreeterService> logger)
    {
        _logger = logger;
    }

    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        return Task.FromResult(new HelloReply
        {
            Message = "Hello " + request.Name
        });
    }
}
