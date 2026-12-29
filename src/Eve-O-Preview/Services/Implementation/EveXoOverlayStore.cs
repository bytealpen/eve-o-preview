using System;
using System.Collections.Generic;
using EveOPreview.Preview;

namespace EveOPreview.Services.Implementation;

internal static class EveXoOverlayStore
{
    private static readonly object Gate = new();
    private static Dictionary<string, EveXoOverlayRow> _rows = new(StringComparer.OrdinalIgnoreCase);

    public static event Action Changed;

    public static void Replace(Dictionary<string, EveXoOverlayRow> rows)
    {
        lock (Gate)
        {
            _rows = rows;
        }

        Changed?.Invoke();
    }

    public static bool TryGet(string character, out EveXoOverlayRow row)
    {
        lock (Gate)
        {
            return _rows.TryGetValue(character, out row);
        }
    }

    public static OverlayStat ToStat(EveXoOverlayRow row)
    {
        var color = row.Crit == "●" ? 0xFFF0D060u
            : row.HoldWarning ? 0xFFE6C36Au
            : StatusColor(row.Status);
        return new OverlayStat("", $"{row.Status}  {row.Hold}  {row.Crit}", color) { Background = 0xCC16181D };
    }

    private static uint StatusColor(string status) => status switch
    {
        "Mining" or "Boost" => 0xFF7DCEA0,
        "Boost+Compress" => 0xFF7FDBDA,
        "HoldFull" => 0xFFE6C36A,
        "Depleted" => 0xFFE09A5A,
        _ => 0xFFE8EAED,
    };
}
