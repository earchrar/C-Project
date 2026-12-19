namespace FitnessTrackerAssignment.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }

        // Constructor for creating new user object (Register)
        public User(string username, string email, string password, string phone, string address, string gender)
        {
            Username = username;
            Email = email;
            Password = password;
            Phone = phone;
            Address = address;
            Gender = gender;
        }

        // Database ကနေ ဖတ်ထားတဲ့ user (UserId ပါ)
        public User(int userId, string username, string email, string password, string phone, string address, string gender)
            : this(username, email, password, phone, address, gender)
        {
            UserId = userId;
        }
    }
}