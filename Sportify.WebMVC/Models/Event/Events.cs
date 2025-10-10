using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sportify.Shared.Constants;
using System.ComponentModel.DataAnnotations;

namespace Sportify.WebMVC.Models.Event;

public sealed class EventListItemVm
{
    public int Id { get; set; }
    public int? ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public EventType Type { get; set; }
    public bool IsMandatory { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime? EndAt { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
}

public sealed class EventListPageVm
{
    public List<ClassViewModel> Classes { get; set; } = new();
    public int? SelectedClassId { get; set; }
    public DateTime RangeStartUtc { get; set; }
    public DateTime RangeEndUtc { get; set; }
    public List<EventListItemVm> Events { get; set; } = new();
}

public sealed class EventFormVm
{
    public int? Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Başlık")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Sınıf")]
    public int? ClassId { get; set; }

    [Display(Name = "Etkinlik Türü")]
    public EventType Type { get; set; } = EventType.Training;

    [Display(Name = "Zorunlu Katılım")]
    public bool IsMandatory { get; set; }

    [Display(Name = "Tarih"), DataType(DataType.Date)]
    public DateTime EventDate { get; set; } = DateTime.Today;

    [Display(Name = "Başlangıç Saati"), DataType(DataType.Time)]
    public TimeSpan StartTimeOfDay { get; set; } = new(18, 0, 0);

    [Display(Name = "Bitiş Saati"), DataType(DataType.Time)]
    public TimeSpan? EndTimeOfDay { get; set; }

    [StringLength(512)]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [StringLength(512)]
    [Display(Name = "Notlar")]
    public string? Notes { get; set; }

    public List<SelectListItem> ClassOptions { get; set; } = new();
}
