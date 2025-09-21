namespace Sportify.WebMVC.Models
{
    public sealed class AssignCoachVm
    {
        public int ClassId { get; set; }
        public Guid? CurrentCoachId { get; set; }
        public Guid? SelectedCoachId { get; set; }
        public List<AccountListItemVm> Coaches { get; set; } = new();
    }
}