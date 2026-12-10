using System;
using System.Collections.Generic;

namespace Cs_ANXBWQ.Models;

public partial class Trail
{
    public int TrailId { get; set; }

    public int RegionId { get; set; }

    public string Name { get; set; } = null!;

    public string? MarkCode { get; set; }

    public decimal LengthKm { get; set; }

    public int? ElevationGainM { get; set; }

    public byte Difficulty { get; set; }

    public decimal StartLat { get; set; }

    public decimal StartLon { get; set; }

    public long? OsmId { get; set; }

    public virtual Region Region { get; set; } = null!;
}
