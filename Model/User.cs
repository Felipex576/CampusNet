namespace CampusNet.Model
{
    public class User
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Role { get; set; } // "estudiante", "profesor", "egresado"

        public User(string id, string name, string role)
        {
            Id = id;
            Name = name;
            Role = role;
        }

        public override string ToString()
        {
            return $"[{Id}] {Name} ({Role})";
        }
    }
}