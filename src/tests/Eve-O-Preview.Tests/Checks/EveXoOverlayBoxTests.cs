using System.Drawing;
using EveOPreview.Preview;
using EveOPreview.Services.Implementation;
using EveOPreview.View.Rendering;
using Xunit;

namespace EveOPreview.Tests.Checks;

public sealed class EveXoOverlayBoxTests
{
    [Fact]
    public void EveXoRowDrawsATranslucentBoxAndPlainRowsStayBare()
    {
        var style = new OverlayStatsStyle(FontSize: 16, OffsetX: 20, OffsetY: 12, Top: true);
        var plain = new OverlayScene
        {
            ShowTitle = false,
            StatsStyle = style,
            Stats = [new OverlayStat("", "Mining  32%  -", 0xFF7DCEA0)],
        };
        var boxed = plain with
        {
            Stats = [new OverlayStat("", "Mining  32%  -", 0xFF7DCEA0) { Background = 0xCC16181D }],
        };

        using var bare = OverlaySceneRasterizer.Render(plain, new PreviewSize(220, 80));
        using var chip = OverlaySceneRasterizer.Render(boxed, new PreviewSize(220, 80));

        Assert.Equal(0, bare.GetPixel(16, 14).A);
        Color fill = chip.GetPixel(16, 14);
        Assert.InRange(fill.A, 180, 220);
        Assert.InRange(fill.R, 10, 40);
        Assert.InRange(fill.G, 10, 40);
        Assert.InRange(fill.B, 12, 45);
    }

    [Fact]
    public void EveXoStatCarriesThePreviousChipBackground()
    {
        var stat = EveXoOverlayStore.ToStat(new EveXoOverlayRow("PPrugger", "Mining", "32%", "-", false));
        Assert.Equal(0xCC16181Du, stat.Background);
    }
}
