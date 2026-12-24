using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IProfessorService
    {
        Task<ProfessorDTO?> PegarInfoProfessor(int id);
    }
}
