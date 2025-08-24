using System;
using System.Collections.Generic;

namespace LecDemo.ModelsS;

public partial class State
{
    public int Stateid { get; set; }

    public int Countryid { get; set; }

    public string Statename { get; set; } = null!;

    public string Statecode { get; set; } = null!;

    public DateTime? Creationdate { get; set; }

    public int Userid { get; set; }

    public virtual ICollection<City> Cities { get; set; } = new List<City>();

    public virtual Country Country { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
