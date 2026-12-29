using System;
using EveOPreview.Services.Implementation;
using Xunit;

namespace EveOPreview.Tests.Checks;

public sealed class EveXoOverlayProtocolTests
{
    [Fact]
    public void ParsesCharacterRows()
    {
        var text = "EVEXO1\nPPrugger\tMining\t32%\t-\t0\nJulia Majanar\tBoost\t93%\t●\t1\n";
        Assert.True(EveXoOverlayProtocol.TryParse(text, out var rows));
        Assert.Equal(2, rows.Count);
        Assert.Equal("Mining", rows["PPrugger"].Status);
        Assert.Equal("32%", rows["pprugger"].Hold);
        Assert.False(rows["PPrugger"].HoldWarning);
        Assert.Equal("●", rows["Julia Majanar"].Crit);
        Assert.True(rows["Julia Majanar"].HoldWarning);
    }

    [Fact]
    public void RejectsMissingHeaderAndShortRows()
    {
        Assert.False(EveXoOverlayProtocol.TryParse("PPrugger\tMining\t32%\t-", out _));
        Assert.False(EveXoOverlayProtocol.TryParse("EVEXO1\nPPrugger\tMining", out _));
        Assert.False(EveXoOverlayProtocol.TryParse("", out _));
    }
}
