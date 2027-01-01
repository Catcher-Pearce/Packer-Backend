using System.ComponentModel.DataAnnotations;

namespace Packer.DTOs.Gear;

public class SleepingPadDetailsRequest
{
    private readonly decimal? rValue;

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? RValue
    {
        get => rValue;
        init
        {
            rValue = value;
            HasRValue = true;
        }
    }

    internal bool HasRValue { get; private init; }
}
