using Digi21.WinUI.Docking.Interaction;
using Xunit;

namespace Digi21.WinUI.Docking.Tests;

public class AttentionKindPolicyTests
{
    [Theory]
    [InlineData(null, AttentionKind.Information, AttentionKind.Information)]
    [InlineData(null, AttentionKind.Error, AttentionKind.Error)]
    [InlineData(AttentionKind.Information, AttentionKind.Information, AttentionKind.Information)]
    [InlineData(AttentionKind.Information, AttentionKind.Error, AttentionKind.Error)]
    [InlineData(AttentionKind.Error, AttentionKind.Information, AttentionKind.Error)]
    [InlineData(AttentionKind.Error, AttentionKind.Error, AttentionKind.Error)]
    public void Combine_AnErrorStaysUntilTheRequestEnds(AttentionKind? pending, AttentionKind requested, AttentionKind expected)
    {
        Assert.Equal(expected, AttentionKindPolicy.Combine(pending, requested));
    }

    [Theory]
    [InlineData(null, AttentionKind.Information, true)]
    [InlineData(null, AttentionKind.Error, true)]
    [InlineData(AttentionKind.Information, AttentionKind.Information, false)]
    [InlineData(AttentionKind.Information, AttentionKind.Error, true)]
    [InlineData(AttentionKind.Error, AttentionKind.Information, false)]
    [InlineData(AttentionKind.Error, AttentionKind.Error, false)]
    public void ShouldBypassPeekMinimumInterval_ANewRequestOrOneThatTurnsIntoAnError(AttentionKind? pending, AttentionKind requested, bool expected)
    {
        Assert.Equal(expected, AttentionKindPolicy.ShouldBypassPeekMinimumInterval(pending, requested));
    }

    [Fact]
    public void IsDue_BypassesIntervalWhenInformationChangesToErrorButNotForRepeatedErrors()
    {
        var interval = TimeSpan.FromSeconds(10);
        var recent = TimeSpan.FromSeconds(1);

        var firstErrorBypassesInterval = AttentionKindPolicy.ShouldBypassPeekMinimumInterval(AttentionKind.Information, AttentionKind.Error);
        var repeatedErrorBypassesInterval = AttentionKindPolicy.ShouldBypassPeekMinimumInterval(AttentionKind.Error, AttentionKind.Error);

        Assert.True(AttentionPeekPolicy.IsDue(firstErrorBypassesInterval, recent, interval));
        Assert.False(AttentionPeekPolicy.IsDue(repeatedErrorBypassesInterval, recent, interval));
    }
}
