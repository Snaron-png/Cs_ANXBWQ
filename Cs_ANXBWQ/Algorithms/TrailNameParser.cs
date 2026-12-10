using System.Text.RegularExpressions;

namespace Cs_ANXBWQ.Algorithms
{
    public static class TrailNameParser
    {
        private static readonly Regex RouteInParens = new(@"\((?<route>[^)]+)\)");

        private static readonly Regex StopSeparator = new(@"\s+–\s+");

        public static (string? From, string? To) GetEndpoints(string trailName)
        {
            Match match = RouteInParens.Match(trailName);
            if (!match.Success)
                return (null, null);

            string[] stops = StopSeparator.Split(match.Groups["route"].Value);
            return stops.Length >= 2
                ? (stops[0].Trim(), stops[^1].Trim())
                : (stops[0].Trim(), null);
        }
    }
}
