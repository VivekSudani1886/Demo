using System;
using System.Collections.Generic;

namespace LecDemo.ModelsS;

public partial class User
{
    public int Userid { get; set; }

    public string Username { get; set; } = null!;

    public string Mobileno { get; set; } = null!;

    public string Emailid { get; set; } = null!;

    public DateTime? Creationdate { get; set; }

    public virtual ICollection<City> Cities { get; set; } = new List<City>();

    public virtual ICollection<Country> Countries { get; set; } = new List<Country>();

    public virtual ICollection<State> States { get; set; } = new List<State>();
}
