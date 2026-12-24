namespace api.DTOs.Paginacao
{
    public record ResultadoPaginacaoDTO <T>(
    
        List<T> itens,
        int PaginaAtual,
        int TamanhoPagina,
        int TotalItens
    )
    {

        public int TotalPaginas => (int)Math.Ceiling((double) TotalItens / TamanhoPagina );
    }
}
