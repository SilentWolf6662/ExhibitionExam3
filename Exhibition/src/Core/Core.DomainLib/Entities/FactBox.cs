namespace Core.DomainLib.Entities;

public class FactBox
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public SubFactBox SubFactBox { get; set; }
}