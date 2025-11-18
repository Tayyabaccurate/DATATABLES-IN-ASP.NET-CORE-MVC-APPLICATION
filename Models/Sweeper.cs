using System;
using System.Collections.Generic;

namespace WebApplication101010101010.Models;

public partial class Sweeper
{
    public int Id { get; set; }

    public string Firstname { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public int Age { get; set; }

    public string? FatherName { get; set; }
}
