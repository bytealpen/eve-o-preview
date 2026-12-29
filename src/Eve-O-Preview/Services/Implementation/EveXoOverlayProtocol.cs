using System;
using System.Collections.Generic;

namespace EveOPreview.Services.Implementation;

public readonly record struct EveXoOverlayRow(string Character, string Status, string Hold, string Crit, bool HoldWarning);

public static class EveXoOverlayProtocol
{
    public const string PipeName = "eve-xo-overlay";
    public const string Header = "EVEXO1";

    public static bool TryParse(string text, out Dictionary<string, EveXoOverlayRow> rows)
    {
        rows = new Dictionary<string, EveXoOverlayRow>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var lines = text.Replace("\r\n", "\n").Split('\n');
        if (lines.Length == 0 || !string.Equals(lines[0].Trim(), Header, StringComparison.Ordinal))
        {
            return false;
        }

        for (var i = 1; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (line.Length == 0)
            {
                continue;
            }

            var parts = line.Split('\t');
            if (parts.Length is not (4 or 5) || parts[0].Length == 0)
            {
                return false;
            }

            var warning = parts.Length == 5 && parts[4] == "1";
            rows[parts[0]] = new EveXoOverlayRow(parts[0], parts[1], parts[2], parts[3], warning);
        }

        return true;
    }
}
