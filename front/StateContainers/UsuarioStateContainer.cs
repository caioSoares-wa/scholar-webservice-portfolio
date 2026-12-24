using front.DTOs;
using front.Enums;
using front.Helpers;
using Microsoft.JSInterop;
using System.Security.Claims;

namespace front.StateContainers
{
   
    //classe para o estado geral do usuario
    public class UsuarioStateContainer
    {
        private readonly ILocalStorageService _localStorage;
        public UsuarioStateContainer(ILocalStorageService storage)
        {
            _localStorage = storage;
        }


        // Nosso usuario
        public LoginResponseDTO? Usuario { get; private set; }
        public string? Token;

        public CargoEnum? Cargo { get; private set; }
        public bool ehProfessor => Cargo == CargoEnum.PROFESSOR;
        public bool ehAluno => Cargo == CargoEnum.ALUNO;


        //um evento para avisar as telas que o estado mudou
        public event Action? OnChange;


        //metodo para alterar o estado local
        public void SalvarUsuario(LoginResponseDTO usuario)
        {
            this.Usuario = usuario;
            Cargo = usuario.Cargo;

            //aciona todo mundo que esta envolvido com a classe usuario
            NotifyStateChanged();
        }


        
        public async Task RestaurarSessao()
        {
            //Busca o token salvo do localStorage
            var token = _localStorage.GetItem<string>("Token");

            //verifica se o token esta correto
            if (string.IsNullOrWhiteSpace(token) || !JwtHelper.EstaValido(token))
            {
                await FazerLogout();   // limpa tudo se token inválido/expirado
                return;
            }

            //Salva dentro do usuarioState
            Token = token;

            // Reconstrói Usuario a partir das claims do JWT
            var claims = JwtHelper.ObterClaims(token);

            // Pega o id
            var idClaim = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type.Equals("nameid"))?.Value;
            // Pega o Cargo
            var cargoClaim = claims.FirstOrDefault(c => c.Type == "role" || c.Type.EndsWith("/claims/role"))?.Value;

            //constroi o Usuario, salvando no usuarioState
            Usuario = new LoginResponseDTO
            {
                Id = int.TryParse(idClaim, out var id) ? id : 0,
                Cargo = Enum.TryParse<CargoEnum>(cargoClaim, true, out var cargo) ? cargo : CargoEnum.NAOLISTADO,
                Token = token
            };

            // garante que a property Cargo do container também esteja setada
            Cargo = Usuario.Cargo;  
            NotifyStateChanged();
        }


        public async  Task FazerLogout()
        {
            this.Usuario = null;
            this.Token = null;
            this.Cargo = null;

            _localStorage.RemoveItem("Token");
           
            NotifyStateChanged();
        }


        public void GuardarTokenLocal(string token)
        {

            if (JwtHelper.EstaValido(token))
            {
                Token = token;
                _localStorage.SetItem("Token", Token);
            }
            else
            {
                Token = null;

                _localStorage.RemoveItem("Token");
            }


        }


        private void NotifyStateChanged() {

            OnChange?.Invoke();
        
        }

    }
}
