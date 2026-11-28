using Api.Usuarios.Domain.Entities;
using Api.Usuarios.Infrastructure.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Api.Usuarios.Infrastructure.Repositories
{
    public class UsuarioRepository
    {
        public async Task InserirAsync(Usuario usuario)
        {
            using (var dataContext = new DataContext())
            {
                await dataContext.AddAsync(usuario);
                await dataContext.SaveChangesAsync();
            }
        }
    }
}
