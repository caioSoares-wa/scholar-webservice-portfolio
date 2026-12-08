
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Service
{
    public class AlunoService : IAlunoService
    {
        private readonly IUsuarioRepository _usuarioService;

        public AlunoService(IUsuarioRepository service)
        {

        }



        public async Task<AlunoDTO> BuscarAlunoAsync(int Id)
        {



            return new AlunoDTO();


        }


    }
}
