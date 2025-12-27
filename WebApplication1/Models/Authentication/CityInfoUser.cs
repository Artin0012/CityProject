using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models.Authentication
{
    public class CityInfoUser
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string PhoneNumber { get; set; }

        public CityInfoUser( string userName, string password, string email, string number)
        {
            UserName = userName;
            Password = password;
            Email = email;
            PhoneNumber = number;
        }

    }
}
