using System;
using System.Collections.Generic;

namespace Cs_ANXBWQ.Models;

public partial class Region
{
    public int RegionId { get; set; }

    public string Name { get; set; } = null!;

    public string County { get; set; } = null!;

    public decimal CenterLat { get; set; }

    public decimal CenterLon { get; set; }

    public virtual ICollection<Hut> Huts { get; set; } = new List<Hut>();

    public virtual ICollection<Trail> Trails { get; set; } = new List<Trail>();
}
