// Models/ParkingCalculation.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace ParkingSystem.Models
{
    public class ParkingCalculation
    {
        [Required(ErrorMessage = "請選擇開始時間")]
        [Display(Name = "開始時間")]
        public DateTime StartTime { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "請選擇結束時間")]
        [Display(Name = "結束時間")]
        public DateTime EndTime { get; set; } = DateTime.Now.AddHours(1);

        [Display(Name = "停車時長")]
        public TimeSpan Duration { get; set; }

        [Display(Name = "總費用")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public decimal TotalFee { get; set; }

        public bool IsCalculated { get; set; }
    }
}