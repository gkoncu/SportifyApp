namespace Sportify.Api.DTOs.Payment;

public sealed class PaymentListDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TRY"; // ISO 4217, 3 harf
    public DateTime PaidAt { get; set; }
    public string Status { get; set; } = "Paid";  // Pending/Failed/Paid
}

public sealed class PaymentDetailDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TRY";
    public DateTime PaidAt { get; set; }
    public string Status { get; set; } = "Paid";
    public string? Reference { get; set; }
    public string? Method { get; set; }
}

public sealed class PaymentCreateDto
{
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TRY";
    public DateTime PaidAt { get; set; }
    public string? Reference { get; set; }
    public string? Method { get; set; }
}

public sealed class PaymentUpdateDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TRY";
    public DateTime PaidAt { get; set; }
    public string Status { get; set; } = "Paid";
    public string? Reference { get; set; }
    public string? Method { get; set; }
}
