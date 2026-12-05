using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IAlunoService
    {
        Task<AlunoDTO> BuscarAlunoAsync(int Id);


    }
}
