namespace PropertyManagementAPI.DTOs;

public class PropertyCreateDto
{
    [Required(ErrorMessage = "Property Name is required")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

}