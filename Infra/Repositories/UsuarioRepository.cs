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


        private readonly EscolaDbContext _context;
        //injeção de dependencia do "banco"
        public UsuarioRepository(EscolaDbContext context)
        {

        
            _context = context;
        }
        

        public async Task<UsuarioEntity?> AtualizarUsuarioAsync(UsuarioEntity usuario)
        {
            var existe = await _context.Usuarios.AsNoTracking().AnyAsync(u => u.Id == usuario.Id);

            if (!existe)
            {
                return null;
            }

            _context.Usuarios.Update(usuario);
            await SalvarAsync();
            return usuario;
        }

        public async Task<List<UsuarioEntity>> BuscarTodosUsuariosAsync()
        {
            return await _context.Usuarios.AsNoTracking().ToListAsync();
        }

        public async Task<UsuarioEntity?> BuscarUsuarioPorEmailAsync(string email)
        {

            var result = await _context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Email.Equals(email));

            if (result is null)
            {
                return null;
            }


            return result;
            
        }

        public async Task<UsuarioEntity?> BuscarUsuarioByIdAsync(int id)
        {

            var result = await _context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

            if (result is null)
            {
                return null;
            }

            return result;
        }

        public async Task<bool> FazerCadastroAsync(UsuarioEntity usuario)
        {

            var existe = await _context.Usuarios.AsNoTracking().AnyAsync(u => u.Email.Equals(usuario.Email));

            if (!existe)
            {
                await _context.Usuarios.AddAsync(usuario);
                await SalvarAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> RemoverUsuarioIdAsync(int id)
        {

            var result = await _context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u=> u.Id == id);

            if (result is null)
            {
                return false;
            }
            else
            {
                _context.Usuarios.Remove(result);
                await SalvarAsync();
                return true;
            }
        }

        public async Task SalvarAsync()
        {
            await _context.SaveChangesAsync();
        }

      
    }
}
