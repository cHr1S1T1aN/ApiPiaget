using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public interface IPiagetAppDbContext
    {
        DbSet<Aluno> Alunos { get; }
        DbSet<Escola> Escolas { get; }
        DbSet<Professor> Professores { get; }
    }
}