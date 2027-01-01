using Microsoft.AspNetCore.Identity;

namespace Packer.Models;

public class User : IdentityUser<int>
{
    public decimal? WeightLbs { get; set; }
    public decimal? HeightInches { get; set; }
}
