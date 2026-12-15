namespace PropertyManagementAPI.DTOs;

public class LeaseCreateDto
{
    [Required(ErrorMessage = "Tenant Name is required")]
    [StringLength(100)]
    public string TenantName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int PropertyId { get; set; }

    // [Required]
    // [Range(1, 100000, ErrorMessage = "Price must be greater than 0")]
    // public decimal Price { get; set; }

    // [EmailAddress]
    // public string Email { get; set; }

    // [Phone]
    // public string Mobile { get; set; }
    
    // [RegularExpression(@"^[A-Z]{3}[0-9]{4}$", ErrorMessage = "Pattern must match")] // ABC1234 ✅ abc1234 ❌
    // public string ProductCode { get; set; }
}