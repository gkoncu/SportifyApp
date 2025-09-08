namespace Sportify.WebMVC.Models
{
    public sealed class PaymentListItemVm
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime DateUtc { get; set; }
        public string? Description { get; set; }
    }

    public sealed class PaymentListVm
    {
        public int StudentId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Total { get; set; }
        public List<PaymentListItemVm> Items { get; set; } = new();
    }

    public sealed class PaymentCreateVm
    {
        public int StudentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime? DateUtc { get; set; }
        public string? Description { get; set; }
    }
}
