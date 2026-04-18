using MediatR;

namespace LoanMeri.Application.Queries.Ping;

/// <summary>
/// Handler que procesa PingQuery.
/// IRequestHandler&lt;PingQuery, string&gt; significa:
///   - Recibe PingQuery como input
///   - Retorna string como output
/// </summary>
public class PingHandler : IRequestHandler<PingQuery, string>
{
    public Task<string> Handle(PingQuery request, CancellationToken cancellationToken)
    {
        // La lógica va aquí. En este caso, solo retornamos un string.
        return Task.FromResult("Pong from LoanMeri!");
    }
}