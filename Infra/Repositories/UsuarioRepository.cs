using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Infra.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Infra.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        //o proprio "banco"
        private readonly EscolaDbContext _context;

        private readonly ISenhaHasher _senhaHasher;

        Random rnd = new Random();

        //injeção de dependencia do "banco"
        public UsuarioRepository(EscolaDbContext context, ISenhaHasher senha)
        {

            
            _context = context;
            _senhaHasher = senha;
        }

        public async Task<UsuarioEntity?> AtualizarUsuarioAsync(int id, UsuarioEntity novoUsuario)
        {

            var usuario =  await _context.Usuario.FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
            {
                return null;
            }

            

            if (novoUsuario.Aluno != null)
            {
                usuario.DefinirComoAluno(novoUsuario.Aluno);

            }else if (novoUsuario.Professor != null)
            {

                usuario.DefinirComoProfessor(novoUsuario.Professor);

            }


            await _context.SaveChangesAsync();


            return usuario;
        }

        public async Task<List<UsuarioEntity>> BuscarTodosUsuariosAsync()
        {


            var usuarios = await _context.Usuario.Include(u => u.Aluno).Include(u=> u.Professor).ToListAsync();

            if (!usuarios.Any())
            {
                throw new Exception("Nenhum usuario.");
            }


            return usuarios;
        }

        public async Task<UsuarioEntity?> BuscarUsuarioAsync(string email)
        {
            //como o EFCore por padrão não volta as entidades tenho q incluir todas na mão
            return await _context.Usuario.AsNoTracking().Include(u => u.Aluno).Include(u => u.Professor).Include(u => u.Aluno.Turma).Include(u => u.Professor.TurmasResponsaveis).FirstOrDefaultAsync(u => u.Email == email);

        }

        public async Task<UsuarioEntity?> BuscarUsuarioByIdAsync(int id)
        {

            var usuario = await _context.Usuario.AsNoTracking().Include(u => u.Aluno).Include(u => u.Professor).Include(u => u.Aluno.Turma).Include(u => u.Professor.TurmasResponsaveis).FirstOrDefaultAsync(u => u.Id == id);


            return usuario;

        }

        public async Task<bool> FazerCadastroAsync(string email, string senha, string? nome)
        {
            

           

            //normalização do email tirando espaço e colocando em minusculo
            email = email.Trim().ToLower();


            //verifica se no banco já não tem o email cadastrado 
                
            var emailBanco = await _context.Usuario.FirstOrDefaultAsync(u => u.Email == email);

            //se tiver manda false
                if (emailBanco != null)
                {
                    throw new Exception("Verifique suas credenciais.");
           
                }

            string nomeUsuarioGenerico;

            if (nome == null)
            {
                nomeUsuarioGenerico = "usuario" + (rnd.Next());
            }
            else
            {
                nomeUsuarioGenerico = nome;
            }

            //criando a entidade(model/ domain)
            UsuarioEntity usuario = UsuarioEntity.CriarUsuario(nomeUsuarioGenerico,email);


            usuario.MudarSenha(senha);
              
                
                //adicionando no contexto do banco
            await _context.Usuario.AddAsync(usuario);
                //salvando
            await _context.SaveChangesAsync();


            return true;
        }

        public async Task<bool> RemoverUsuarioIdAsync(int id)
        {

            var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
            {
                return false;
    
            }

            _context.Remove(usuario);
            await _context.SaveChangesAsync();

            return true;
        }

        public  async Task <bool> VincularUsuarioAsync(int id, CargoEnum cargo)
        {
            

            var usuarioBanco = await _context.Usuario.Include(u => u.Professor).Include(u => u.Aluno).FirstOrDefaultAsync(u => u.Id == id);
            if (usuarioBanco == null)
            {
                return false;
            }


            if (cargo == CargoEnum.PROFESSOR)
            {

                var professor = ProfessorEntity.CriarProfessor();

                usuarioBanco.DefinirComoProfessor(professor);

                await _context.SaveChangesAsync();

                return true;
            }
            else if(cargo == CargoEnum.ALUNO)
            {
                var aluno = AlunoEntity.CriarAluno(rnd.Next());

                usuarioBanco.DefinirComoAluno(aluno);

                await _context.SaveChangesAsync();
                return true;
            }


            return true;

        }

        public async Task SalvarAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}
