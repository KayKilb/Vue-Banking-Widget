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
            new { Id = "chk-01", Type = "deposit", Name = "Bills & Expenses (Classic Checking)", Number = "x1042", Balance = 15825.50m, RateLabel = "0.15% APY" },
            new { Id = "chk-02", Type = "deposit", Name = "Entertainment (Free Checking)", Number = "x1088", Balance = 5000.00m, RateLabel = "0.00% APY" },
            new { Id = "sav-03", Type = "deposit", Name = "CC Payoff Fund (Share Savings)", Number = "x1001", Balance = 10250.00m, RateLabel = "0.30% APY" },
            new { Id = "sav-04", Type = "deposit", Name = "TTCU LevelUp Savings", Number = "x2045", Balance = 40620.00m, RateLabel = "3.00% APY" },
            new { Id = "loan-05", Type = "loan", Name = "TTCU Auto Loan", Number = "x4410", Balance = 20587.00m, RateLabel = "3.00% APR" },
            new { Id = "cc-06", Type = "credit", Name = "TTCU Visa Platinum", Number = "x8831", Balance = 1420.75m, RateLabel = "14.99% APR" },
            new { Id = "cc-07", Type = "credit", Name = "TTCU Visa CashBack", Number = "x9104", Balance = 485.20m, RateLabel = "17.49% APR" }
        };

        return Ok(new { MemberId = memberId, Accounts = accounts });
    }

    [HttpPost("transfer")]
    public IActionResult ExecuteInternalTransfer([FromBody] TransferRequest request)
    {
        if (request.Amount <= 0)
            return BadRequest(new { Error = "Transfer amount must be greater than zero." });

        if (request.FromAccountId == request.ToAccountId)
            return BadRequest(new { Error = "Source and destination accounts must be different." });

        bool isCardPayment = request.ToAccountId.StartsWith("cc-", StringComparison.OrdinalIgnoreCase);
        bool isLoanPayment = request.ToAccountId.StartsWith("loan-", StringComparison.OrdinalIgnoreCase);
        string transactionType = isLoanPayment ? "Loan Payment" : isCardPayment ? "Card Payment" : "Internal Transfer";
        bool requiresBsaAudit = request.Amount >= 10000m;

        if (requiresBsaAudit)
        {
            _logger.LogInformation("BSA Compliance Flag: {Type} of {Amount} from {From} to {To}",
                transactionType, request.Amount, request.FromAccountId, request.ToAccountId);
        }

        return Ok(new
        {
            TransactionId = Guid.NewGuid(),
            TransactionType = transactionType,
            Status = requiresBsaAudit ? "BSA Review Logged" : "Completed",
            TimestampUtc = DateTime.UtcNow
        });
    }
}

public record TransferRequest(string FromAccountId, string ToAccountId, decimal Amount);
