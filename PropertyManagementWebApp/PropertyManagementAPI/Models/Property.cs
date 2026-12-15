using System.ComponentModel.DataAnnotations;

namespace PropertyManagementAPI.Models;

public class Property
{
    [Key]
    public int id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public ICollection<Lease> Leases { get; set; } = new List<Lease>();
}
