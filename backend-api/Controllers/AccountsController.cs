using Microsoft.AspNetCore.Mvc;

namespace BankingWidgetApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly ILogger<AccountsController> _logger;

    public AccountsController(ILogger<AccountsController> logger)
    {
        _logger = logger;
    }

    [HttpGet("{memberId}")]
    public IActionResult GetMemberAccounts(string memberId)
    {
        var accounts = new[]
        {
            new { Id = "chk-01", Name = "TTCU Kasasa Cash Checking", Number = "x1042", Balance = 4825.50m, Apy = "3.25% APY" },
            new { Id = "sav-02", Name = "Primary Share Savings", Number = "x1001", Balance = 18450.00m, Apy = "1.15% APY" }
        };

        return Ok(new { MemberId = memberId, Accounts = accounts });
    }

    [HttpPost("transfer")]
    public IActionResult ExecuteInternalTransfer([FromBody] TransferRequest request)
    {
        if (request.Amount <= 0)
            return BadRequest(new { Error = "Transfer amount must be greater than zero." });

        bool requiresBsaAudit = request.Amount >= 10000m;
        if (requiresBsaAudit)
        {
            _logger.LogInformation("BSA Compliance Flag: Transfer of {Amount} from {From} to {To}",
                request.Amount, request.FromAccountId, request.ToAccountId);
        }

        return Ok(new
        {
            TransactionId = Guid.NewGuid(),
            Status = requiresBsaAudit ? "BSA Review Logged" : "Completed",
            TimestampUtc = DateTime.UtcNow
        });
    }
}

public record TransferRequest(string FromAccountId, string ToAccountId, decimal Amount);
