using System;
using System.Collections.Generic;
using CarpoolingSystemPhase3.Models;   

namespace CarpoolingSystemPhase3.ViewModels
{
    public class RideSearchVM
    {
        // 1) Input fields (what user types in the form)
        public string? FromLocation { get; set; }
        public string? ToLocation { get; set; }
        public DateOnly? RideDate { get; set; }


        // 2) Output collection (results shown in the View)
        public List<Ride> Results { get; set; } = new();

        public string? Message { get; set; }
    }
}

