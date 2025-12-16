using SQLite;

namespace CivicSolve.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = "Citizen"; // "Citizen" or "Admin"
        public string Contact { get; set; } = string.Empty;
    }
}
