namespace Utulek.Web.Models;

public class MyAdoptionViewModel
{
    public int AdoptionId { get; set; }
    public int AnimalId { get; set; }
    public string AnimalName { get; set; } = "";
    public string? ImageSrc { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

