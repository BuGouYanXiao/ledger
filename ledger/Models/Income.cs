using System;
using System.Collections.Generic;

namespace ledger.Models;

public partial class Income
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Much { get; set; }

    public DateTime Dateee { get; set; }
}
