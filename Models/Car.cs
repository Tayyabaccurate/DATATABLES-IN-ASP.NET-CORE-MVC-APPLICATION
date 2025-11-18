using System;
using System.Collections.Generic;

namespace WebApplication101010101010.Models;

public partial class Car
{
    public int Id { get; set; }

    public string Carcolor { get; set; } = null!;

    public int Carmodel { get; set; }

    public int Carwheels { get; set; }

    public string? Carwash { get; set; }
}
