namespace KronbarAPI.Models.DTO
{
    public class UpdateUserInfoRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string SSN { get; set; }
        public int Priviledge { get; set; }
        
        public int ShiftRequirement { get; set; }
        
    }
}