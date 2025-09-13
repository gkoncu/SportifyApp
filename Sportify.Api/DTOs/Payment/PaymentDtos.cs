namespace Sportify.Api.DTOs.Payment;

public sealed record PaymentListDto(int Id, int UserId, decimal Amount, string Currency, DateTime PaidAt, string Status);
public sealed record PaymentDetailDto(int Id, int UserId, decimal Amount, string Currency, DateTime PaidAt, string Status, string? Reference, string? Method);
public sealed record PaymentCreateDto(int UserId, decimal Amount, string Currency, DateTime PaidAt, string? Reference, string? Method);
public sealed record PaymentUpdateDto(int Id, int UserId, decimal Amount, string Currency, DateTime PaidAt, string Status, string? Reference, string? Method);
