using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CarpoolingSystemPhase3.Models;

public partial class RideRequest
{
    [Key]
    public int RequestId { get; set; }

    public int RideId { get; set; }

    public int PassengerId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [ForeignKey("PassengerId")]
    [InverseProperty("RideRequests")]
    public virtual User Passenger { get; set; } = null!;

    [ForeignKey("RideId")]
    [InverseProperty("RideRequests")]
    public virtual Ride Ride { get; set; } = null!;
}
