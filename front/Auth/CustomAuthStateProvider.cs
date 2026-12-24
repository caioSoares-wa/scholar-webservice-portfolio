using front.Helpers;
using front.StateContainers;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Security.Claims;


namespace front.Auth
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly IJSRuntime _js;
        private readonly ClaimsPrincipal _anonimo = new(new ClaimsIdentity());
        private readonly UsuarioStateContainer _usuario;


        public CustomAuthStateProvider(UsuarioStateContainer usuario ,IJSRuntime js)
        {
            _js = js;
            _usuario = usuario;



            _usuario.OnChange += () =>
                NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
            
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {


           try
            {
                // le o token salvo no localstorage
                var token = await _js.InvokeAsync<string?>("localStorage.getItem","Token");

                if (_usuario.Usuario is not null && !string.IsNullOrWhiteSpace(_usuario.Token))
                {


                    var claims = JwtHelper.ObterClaims(_usuario.Token);

                    //deu problema aqui, o provider espera um CLaimTypes.ROle, o claims volta um "role"
                    var claimsCorretas = claims.Select(c => c.Type == "role" ? new Claim(ClaimTypes.Role, c.Value ) : c ).ToList();

                    var identity = new ClaimsIdentity(claimsCorretas, "jwt");
                    var user = new ClaimsPrincipal(identity);




                    return new AuthenticationState(user);
                }
                else
                {
                    return new AuthenticationState(_anonimo);
                }

            }
            catch
            {
                return new AuthenticationState(_anonimo);
            }

        }


        public void NotificarLogin(string token)
        {

            var claims = JwtHelper.ObterClaims(token);

            //deu problema aqui, o provider espera um CLaimTypes.ROle, o claims volta um "role"
            var claimsCorretas = claims.Select(c => c.Type == "role" ? new Claim(ClaimTypes.Role, c.Value) : c).ToList();

            var identity = new ClaimsIdentity(claimsCorretas,"jwt");
            var user = new ClaimsPrincipal(identity);



            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }


        public async Task NotificarLogoutAsync()
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", "Token");

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonimo)));
        }

    }
}
