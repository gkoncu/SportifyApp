using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Sportify.WebMVC.Models
{
    public class MatchViewModel
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime MatchDate { get; set; }

        [Required, StringLength(100)]
        public string Opponent { get; set; } = string.Empty;

        [StringLength(50)]
        [DefaultValue("0-0")]
        public string Score { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Team { get; set; } = string.Empty;

        [Url, Display(Name = "Bizim Logo URL")]
        public string? LogoOurTeam { get; set; }

        [Url, Display(Name = "Rakip Logo URL")]
        public string? LogoOpponent { get; set; }
    }
}
