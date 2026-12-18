using UserManagementAPI.Domain.Enums;

namespace UserManagementAPI.Domain.DTO
{
    public class UserUpdateDTO
    {
        public int Id { get; set;}
        public string Name { get; set; } = string.Empty;
        public string  MobilePhone { get; set; } = string.Empty;
        public UserType Type { get; set; }
    }
}