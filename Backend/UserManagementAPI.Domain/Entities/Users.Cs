using UserManagementAPI.Domain.Enums;

namespace UserManagementAPI.Domain.Entities
{
    public class Users
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string  MobilePhone { get; set; } = string.Empty;
        public UserType Type { get; set; }
    }
    
}