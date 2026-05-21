using System.ComponentModel.DataAnnotations;

namespace PC.Entities;

public class ComponentType
{
    public int Id { get; set; }
    [MaxLength(30)]
    public string Abbrevation { get; set; } = null!;
    [MaxLength(150)]
    public string Name { get; set; } = null!;
    public ICollection<Component> Components { get; set; } = new List<Component>();
}