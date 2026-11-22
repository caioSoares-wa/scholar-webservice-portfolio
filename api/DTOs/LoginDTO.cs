using System.ComponentModel.DataAnnotations;

namespace api.DTO
{
    public class LoginDTO
    {
 
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public bool LembrarDeMim { get; set; }
    }
}
