namespace Packer.Models;

public class SleepingPad
{
    public Guid GearId { get; set; }
    public Gear Gear { get; set; } = null!;
    public decimal? RValue { get; set; }
}
