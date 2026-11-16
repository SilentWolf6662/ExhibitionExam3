namespace Core.DomainLib.Entities;

public class FactBox
{
    public string Title { get; set; }
    public string Content { get; set; }
    public SubFactBox SubFactBox { get; set; }
}