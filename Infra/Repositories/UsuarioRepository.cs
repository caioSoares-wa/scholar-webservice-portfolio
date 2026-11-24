using Domain.Entities;
using Domain.Repositories;
using Infra.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Infra.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        //o proprio "banco"
        private readonly EscolaDbContext _context;
    


        //injeção de dependencia do "banco"
        public UsuarioRepository(EscolaDbContext context)
        {
            _context = context;
        }

        public async Task<UsuarioEntity?> BuscarUsuarioAsync(string email)
        {
            //como o EFCore por padrão não volta as entidades tenho q incluir todas na mão
            return await _context.Usuario.AsNoTracking().Include(u => u.Aluno).Include(u => u.Professor).Include(u => u.Aluno.Turma).Include(u => u.Professor.TurmasResponsaveis).FirstOrDefaultAsync(u => u.Email == email);

        }

        public async Task FazerCadastroAsync(string email, string senha)
        {
            //normalização do email tirando espaço e colocando em minusculo
            email = email.Trim().ToLower();


            //verifica se no banco já não tem o email cadastrado 
                var emailBanco = await _context.Usuario.FirstOrDefaultAsync(u => u.Email == email);

            //se tiver manda exeção 
                if (emailBanco != null)
                {
                throw new Exception("Email já cadastrado!");
                }
                
                //criando a entidade(model/ domain)
                    UsuarioEntity novoUsuario = new UsuarioEntity();

                //passando a senha e o email
                    novoUsuario.Email = email;
                    novoUsuario.SenhaHash = senha;
                
                
                //adicionando no contexto do banco
                    await _context.Usuario.AddAsync(novoUsuario);
                //salvando
                    await _context.SaveChangesAsync();
            
        }

   
    }
}
