using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CarpoolingSystemPhase3.Models;

[Keyless]
public partial class View_RideSummary
{
    public int RideId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string DriverName { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string FromLocation { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string ToLocation { get; set; } = null!;

    public DateOnly RideDate { get; set; }

    public TimeOnly RideTime { get; set; }

    public int AvailableSeats { get; set; }

    public int? ApprovedPassengers { get; set; }
}
