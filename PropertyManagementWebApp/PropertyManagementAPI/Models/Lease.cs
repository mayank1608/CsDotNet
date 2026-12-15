using System.ComponentModel.DataAnnotations;

namespace PropertyManagementAPI.Models;

public class Lease
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string TenantName { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int PropertyId { get; set; }

    public Property Property { get; set; }
}
