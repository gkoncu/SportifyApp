namespace Sportify.Api.DTOs.Payment;

public sealed class PaymentListDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime DateUtc { get; set; }
    public string? Description { get; set; }
}

public sealed class PaymentDetailDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime DateUtc { get; set; }
    public string? Description { get; set; }
}

public sealed class PaymentCreateDto
{
    public int StudentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime DateUtc { get; set; }
    public string? Description { get; set; }
}

public sealed class PaymentUpdateDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime DateUtc { get; set; }
    public string? Description { get; set; }
}

public sealed class PaymentMonthlyListItemDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime DateUtc { get; set; }
    public string? Description { get; set; }
}

public sealed class PaymentMonthlyListDto
{
    public int StudentId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal Total { get; set; }
    public List<PaymentMonthlyListItemDto> Items { get; set; } = new();
}
