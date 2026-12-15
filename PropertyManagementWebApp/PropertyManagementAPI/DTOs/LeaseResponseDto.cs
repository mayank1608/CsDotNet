namespace PropertyManagementAPI.DTOs;

public class LeaseResponseDto
{
    public int Id { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public int PropertyId { get; set; }
}