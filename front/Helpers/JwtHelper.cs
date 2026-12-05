using System.Security.Claims;
using System.Text.Json;

namespace front.Helpers
{
    // estática (não pode ser instanciada), só chamamos os metodos direto.
    public static class JwtHelper
    {

        
        private static JsonElement? LerPayload(string token)
        {
            // abrindo um bloco de prtoeção caso falhe
            try
            {
                //quebra o token em 3 partes (como o token também é de 3 partes)
                var partes = token.Split('.');
                //se não tiver 3 peda~ços volta nulo
                if (partes.Length!= 3 )
                {
                    return null;
                }

                // JWT usa Base65Url - ,_ , trocamos para um padrão q o dotnet entende
                var payload = partes[1].Replace('-', '+').Replace('_', '/');

                //base64 precia ter um tamanho multiplo de 4, esse calculo completa com = se faltar preenchimento
                payload = payload.PadRight(payload.Length +
                    (4- payload.Length % 4 ) % 4,'=' );

                //decodifica o base64 em bytes e le o JSON resultante em memoria
                //using libera o documento ao sair do bloco
                using var doc = JsonDocument.Parse(Convert.FromBase64String(payload));
                
                //clona o elemento raiz do JSON pra fora do using (assim ele continua ao ser descartado)
                return doc.RootElement.Clone();

       
            }
            catch
            {
                //string não é jwt
                return null;
            }
        }


        //verificar se o token é valido
        public static bool EstaValido(string? token)
        {
            //verificação básica de vazio ou nulo
            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }

            // tentando extrair o json do PayLoad
            var payload = LerPayload(token);


            // verificação de nulo do payload, ou se tiver a data de expiração dentro
            if (payload == null || !payload.Value.TryGetProperty("exp", out var exp))
            {
                return false;
            }
            
            //o JWT vem em segundos, isso tranforma em Data/Hora
            var expiracao = DateTimeOffset.FromUnixTimeSeconds(exp.GetInt64());

            //Compara a expiração com a hora atual em UTC somando 30 segundos de margem
            return expiracao > DateTimeOffset.UtcNow.AddSeconds(30);
        }



        public static List<Claim> ObterClaims(string token)
        {
            //declarando a variavel que vai ser usada para armazenar os "claims"
            var claims = new List<Claim>();

            //lendo o payload do JWT
            var payload = LerPayload(token);

            //Se não for um JWT vai enviar nulo, então o metodo volta um claim vazio
            if (payload == null )
            {
                return claims;
            }

            //percorre cada campo/chave que existe no json do token
            foreach (var prop in payload.Value.EnumerateObject())
            {
                //normaliza o nome do claim de cargo: tanto se vier "role", quanto o URI longo do .NET
                //.../claims/role vira "role"
                var tipo = prop.Name == "role" || prop.Name.EndsWith("/claims/role") ? "role" : prop.Name;


                //se o valor for um array json
                if (prop.Value.ValueKind == JsonValueKind.Array)
                {

                    //passa por cada item do array 
                    foreach (var item in prop.Value.EnumerateArray())
                    {
                        //cria uma claim separada para cada um e adiciona dentro da lista
                        claims.Add(new Claim(tipo, item.ToString()));
                    }


                }
                    //se for um valor simples(texto,numero,booleano)
                else
                {
                    //adiciona uma unica claim
                    claims.Add(new Claim(tipo, prop.Value.ToString()));
                }

            }

                //retorna as claims
                return claims;
        }

    }
}
