using MediatR;

namespace LoanMeri.Application.Queries.Ping;

/// <summary>
/// Query simple para verificar que MediatR funciona.
/// IRequest&lt;string&gt; significa: "esta request retorna un string"
/// </summary>
public record PingQuery : IRequest<string>;