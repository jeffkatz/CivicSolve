using SQLite;
using System;

namespace CivicSolve.Models
{
    public class Report
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string DefectType { get; set; } = "Other";
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Status { get; set; } = "Submitted"; // "Submitted", "InProgress", "Fixed"
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int UserId { get; set; } // Foreign Key to User
    }
}
