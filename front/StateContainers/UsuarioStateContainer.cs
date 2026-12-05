using front.DTOs;
using front.Helpers;
using Microsoft.JSInterop;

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

        //um evento para avisar as telas que o estado mudou
        public event Action? OnChange;


        //metodo para alterar o estado local
        public void SalvarUsuario(LoginResponseDTO usuario)
        {
            this.Usuario = usuario;

            //aciona todo mundo que esta envolvido com a classe usuario
            NotifyStateChanged();
        }


        public string? RecuperarTokenLocal()
        {
            string? token = _localStorage.GetItem<string>("Token");

            if (JwtHelper.EstaValido(token))
            {
                this.Token = token;
                NotifyStateChanged();

                return this.Token;
            }


            _localStorage.RemoveItem("Token");
            this.Token = null;
            this.Usuario = null;
            NotifyStateChanged();
            return null;

        }   

        public async Task FazerLogout()
        {
            this.Usuario = null; 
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

                _localStorage.RemoveItem(token);
            }


        }


        private void NotifyStateChanged() {
            OnChange?.Invoke();
        
        }

    }
}
