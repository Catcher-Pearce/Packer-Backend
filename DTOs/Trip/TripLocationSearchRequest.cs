using System.ComponentModel.DataAnnotations;

namespace Packer.DTOs;

public class TripLocationSearchRequest
{
    [Required]
    public required string address { get; set; }
}
