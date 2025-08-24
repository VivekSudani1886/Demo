using System;
using System.Collections.Generic;

namespace LecDemo.ModelsS;

public partial class City
{
    public int Cityid { get; set; }

    public int Stateid { get; set; }

    public int Countryid { get; set; }

    public string Cityname { get; set; } = null!;

    public string Stdcode { get; set; } = null!;

    public string Pincode { get; set; } = null!;

    public DateTime? Creationdate { get; set; }

    public int Userid { get; set; }

    public virtual Country Country { get; set; } = null!;

    public virtual State State { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
