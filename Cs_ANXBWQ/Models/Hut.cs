using System;
using System.Collections.Generic;

namespace Cs_ANXBWQ.Models;

public partial class Hut
{
    public int HutId { get; set; }

    public int RegionId { get; set; }

    public string Name { get; set; } = null!;

    public decimal Lat { get; set; }

    public decimal Lon { get; set; }

    public int? Capacity { get; set; }

    public string? Phone { get; set; }

    public long? OsmId { get; set; }

    public virtual Region Region { get; set; } = null!;
}
