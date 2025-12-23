using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CarpoolingSystemPhase3.Models;

public partial class Ride
{
    [Key]
    public int RideId { get; set; }

    public int DriverId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string FromLocation { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string ToLocation { get; set; } = null!;

    public DateOnly RideDate { get; set; }

    public TimeOnly RideTime { get; set; }

    public int AvailableSeats { get; set; }

    [ForeignKey("DriverId")]
    [InverseProperty("Rides")]
    public virtual User Driver { get; set; } = null!;

    [InverseProperty("Ride")]
    public virtual ICollection<RideRequest> RideRequests { get; set; } = new List<RideRequest>();
}
