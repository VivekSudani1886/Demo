using System;
using System.Collections.Generic;

namespace LecDemo.ModelsS;

public partial class Country
{
    public int Countryid { get; set; }

    public string Countryname { get; set; } = null!;

    public string Countrycode { get; set; } = null!;

    public DateTime? Creationdate { get; set; }

    public int Userid { get; set; }

    public virtual ICollection<City> Cities { get; set; } = new List<City>();

    public virtual ICollection<State> States { get; set; } = new List<State>();

    public virtual User User { get; set; } = null!;
}
