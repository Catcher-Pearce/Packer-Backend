using System.ComponentModel.DataAnnotations;

namespace Packer.DTOs;

public class EditUserProfileRequest
{
    private readonly decimal? weightLbs;
    private readonly decimal? heightInches;

    [Range(typeof(decimal), "0", "79228162514264337593543950335", MinimumIsExclusive = true)]
    public decimal? WeightLbs
    {
        get => weightLbs;
        init
        {
            weightLbs = value;
            HasWeightLbs = true;
        }
    }

    [Range(typeof(decimal), "0", "79228162514264337593543950335", MinimumIsExclusive = true)]
    public decimal? HeightInches
    {
        get => heightInches;
        init
        {
            heightInches = value;
            HasHeightInches = true;
        }
    }

    internal bool HasWeightLbs { get; private init; }
    internal bool HasHeightInches { get; private init; }
}
