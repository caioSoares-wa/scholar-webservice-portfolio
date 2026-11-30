using front.Enums;

namespace front.DTOs
{
    public class LoginResponseDTO
    {
        public int Id { get; set; }
        public CargoEnum Cargo { get; set; }
        public string Token { get; set; } = string.Empty;

    }
}
