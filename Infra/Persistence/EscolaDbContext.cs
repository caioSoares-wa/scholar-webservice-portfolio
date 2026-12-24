using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Infra.Persistence
{
    public class EscolaDbContext : DbContext
    {

        public EscolaDbContext(DbContextOptions<EscolaDbContext> options) : base(options)
        {
            
        }




        public DbSet<AlunoEntity> Alunos { get; set; }
        public DbSet<EventoEntity> Eventos { get; set; }
        public DbSet<NotaEntity> Notas { get; set; }
        public DbSet<ProfessorEntity> Professores { get; set; }
        public DbSet<PresencaEntity> Presencas { get; set; }
        public DbSet<TurmaEntity> Turmas { get; set; }
        public DbSet<UsuarioEntity> Usuarios { get; set; }




        //Sobrescreve o metodo padrão que o EFcore usa para configurar o modelo no banco de dados
        //O ModelBuilder é a ferramenta para contar como as classes C# vai ficar como tabelas/colunas/chaves
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //chama a classe pai
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UsuarioEntity>(usuarioEntity =>
            {

                usuarioEntity.HasKey(u => u.Id);

                usuarioEntity.Property(u => u.Nome).HasMaxLength(50);

                usuarioEntity.HasIndex(u => u.Email).IsUnique();
                usuarioEntity.Property(u => u.Email).HasMaxLength(150).IsRequired();

                usuarioEntity.Property(u => u.SenhaHash).HasMaxLength(255).IsRequired();

                usuarioEntity.Property(u => u.Cargo).HasConversion<string>().IsRequired().HasMaxLength(30);

            });

            modelBuilder.Entity<AlunoEntity>(alunoEntity =>
            {

                alunoEntity.HasKey(a => a.Id);

                alunoEntity.HasOne<UsuarioEntity>() //aluno entity está associado a usuario entity
                .WithOne() // fecha cardinalidade 1 para 1 
                .HasForeignKey<AlunoEntity>(a => a.UsuarioId) // informa qual entidade guarda a chave estrangeira (aluno) e qual propriedade representa essa coluna (UsuarioID)
                .OnDelete(DeleteBehavior.Cascade); // se o usuario foi deletado o alunoentity tbm vai

                
                alunoEntity.HasIndex(a => a.UsuarioId).IsUnique();

                alunoEntity.Property(a => a.Matricula).HasMaxLength(50).IsRequired();
                alunoEntity.HasIndex(a => a.Matricula).IsUnique();

                alunoEntity.HasOne<TurmaEntity>() // aluno entity esta associado a uma turma
                .WithMany()//mas a turma tem varios alunos
                .HasForeignKey(a => a.TurmaId)// a fk esta dentro de aluno
                .OnDelete(DeleteBehavior.Restrict);//lança exeção ao deletar
                

                alunoEntity.Property(a => a.Logradouro).HasMaxLength(100);
                alunoEntity.Property(a => a.Bairro).HasMaxLength(100);
                alunoEntity.Property(a => a.CEP).HasMaxLength(9);
                alunoEntity.Property(a => a.Complemento).HasMaxLength(100);

            });

            modelBuilder.Entity<EventoEntity>(eventosEntity =>
            {
                eventosEntity.HasKey(a => a.Id);


                eventosEntity.HasOne<TurmaEntity>() // eventos tem uma Turma
                .WithMany() // mas turma pode ter varios eventos
                .HasForeignKey(e => e.TurmaId) //o fk fica no evento 
                .OnDelete(DeleteBehavior.Restrict);


                eventosEntity.HasOne<ProfessorEntity>() // eventos tem um professor
                .WithMany() //eventos pode ter apenas 1 professor
                .HasForeignKey(e => e.ProfessorId) // o fk fica no evento
                .OnDelete(DeleteBehavior.Restrict);

                eventosEntity.Property(e => e.TipoEvento).HasConversion<string>().IsRequired();

                eventosEntity.Property(e => e.Materia).HasConversion<string>();

                eventosEntity.Property(e => e.Descricao).HasMaxLength(300);

                eventosEntity.Property(e => e.Fim).IsRequired();

                eventosEntity.Property(e => e.Inicio).IsRequired();

            });

            modelBuilder.Entity<NotaEntity>(notasEntity =>
            {
                notasEntity.HasKey(a => a.Id);

                notasEntity.HasOne<AlunoEntity>() // nota entity tem um aluno
                .WithMany() // mas aluno pode ter varias notas
                .HasForeignKey(a => a.AlunoId)
                .OnDelete(DeleteBehavior.Restrict);


                notasEntity.HasOne<EventoEntity>() // uma nota tem um evento
                .WithMany() // um evento tem varias notas 
                .HasForeignKey(a => a.EventoId) // a chave fica na nota
                .OnDelete(DeleteBehavior.Restrict);

                notasEntity.Property( n => n.Materia).HasConversion<string>().HasMaxLength(30).IsRequired();
                

                notasEntity.Property(n => n.TipoNota).HasConversion<string>().HasMaxLength(30).IsRequired();

                notasEntity.Property(n => n.Descricao).HasMaxLength(300);

                notasEntity.Property(n => n.Valor).IsRequired();

                notasEntity.Property(n => n.ValorMaximo).IsRequired();

                //impede notas o aluno de recebre duas notas no mesmo evento
                notasEntity.HasIndex(n => new { n.EventoId, n.AlunoId }).IsUnique();

            });

            modelBuilder.Entity<ProfessorEntity>(professorEntity =>
            {
                professorEntity.HasKey(a => a.Id);

                professorEntity.HasOne<UsuarioEntity>()
                .WithOne()
                .HasForeignKey<ProfessorEntity>(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);


            });

            modelBuilder.Entity<PresencaEntity>(presencaEntity =>
            {
                presencaEntity.HasKey(a => a.Id);

                presencaEntity.HasOne<EventoEntity>()
                .WithMany()
                .HasForeignKey(a => a.EventoId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

                presencaEntity.HasOne<AlunoEntity>()
                .WithMany()
                .HasForeignKey(a => a.AlunoId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

                //impede o mesmo aluno de se increver duas vezes no mesmo evento
                presencaEntity.HasIndex(p => new {p.AlunoId, p.EventoId }).IsUnique();

            });


            modelBuilder.Entity<TurmaEntity>(turmaEntity =>
            {
                turmaEntity.HasKey(t => t.Id);

                turmaEntity.Property(t => t.NumeroSala).HasMaxLength(50).IsRequired();

            });

        }


    }
}
