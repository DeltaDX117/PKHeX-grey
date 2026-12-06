using FluentAssertions;
using Xunit;

namespace PKHeX.Core.Tests.Entity;

public static class GreyMoveTests
{
    [Fact]
    public static void GreyDataHasNihilLight()
    {
        // Grey's Nihil Light, from its gimmick moves: Dragon, 10 PP, at the official number
        GreyData.Instance.GetPP((ushort)Move.NihilLight).Should().Be(10);
        GreyData.Instance.GetMoveType((ushort)Move.NihilLight).Should().Be((byte)MoveType.Dragon);
    }
}
