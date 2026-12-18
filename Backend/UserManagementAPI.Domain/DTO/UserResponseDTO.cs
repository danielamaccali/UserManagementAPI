namespace UserManagementAPI.Domain.DTO
{
    public class UserResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string MobilePhone { get; set; } = string.Empty;
        public string TypeDescription { get; set; } = string.Empty;
    }
}