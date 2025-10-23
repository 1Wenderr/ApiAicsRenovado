using ApiAics.Repositorios.Interfaces;
using ApiAics.Models;
using ApiAics.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiAics.Repositorios
{
    public class UsuarioJuriRepositorio : IUsuarioJuriRepositorio
    {
        private readonly SistemaAicsDbContext _DbContext;
        private UsuarioJuriModel usuariojuri;

        public UsuarioJuriRepositorio(SistemaAicsDbContext sistemaAicsDbContext)
        {
            _DbContext = sistemaAicsDbContext;
        }
        public async Task<UsuarioJuriModel> Adicionar(UsuarioJuriModel usuariojuriModel)
        {
            await _DbContext.UsuariosJuri.AddAsync(usuariojuriModel);
            await _DbContext.SaveChangesAsync();

            return usuariojuriModel;
        }

        public async Task<bool> Apagar(int id)
        {
            UsuarioJuriModel usuariojuriPorId = await BuscarPorId(id);
            if (usuariojuriPorId == null)
            {
                throw new Exception($"Usuário Juri do Id {id} não foi encontrado");
            }

            _DbContext.UsuariosJuri.Remove(usuariojuriPorId);
            await _DbContext.SaveChangesAsync();

            return true;
        }

        public async Task<UsuarioJuriModel> Atualizar(UsuarioJuriModel usuariojuriModel, int id)
        {
            UsuarioJuriModel usuariojuriPorId = await BuscarPorId(id);
            if (usuariojuriPorId == null)
            {
                throw new Exception($"Usuário Juri do Id {id} não foi encontrado");
            }

            usuariojuriPorId.RazaoSocial = usuariojuriModel.RazaoSocial;
            usuariojuriPorId.CNPJ = usuariojuriModel.CNPJ;
            usuariojuriPorId.Email = usuariojuriModel.Email;
            usuariojuriPorId.Senha = usuariojuriModel.Senha;
            usuariojuriPorId.Telefone = usuariojuriModel.Telefone;
            usuariojuriPorId.Endereco = usuariojuriModel.Endereco;
            usuariojuriPorId.CEP = usuariojuriModel.CEP;
            usuariojuriPorId.Responsavel = usuariojuriModel.Responsavel;

            _DbContext.UsuariosJuri.Update(usuariojuriPorId);
            await _DbContext.SaveChangesAsync();

            return usuariojuriPorId;
        }

        public async Task<UsuarioJuriModel> BuscarPorId(int id)
        {
            return await _DbContext.UsuariosJuri.FirstOrDefaultAsync(x => x.Id == id);
        }

        public Task<List<UsuarioJuriModel>> BuscarTodosUsuariosJuri()
        {
            throw new NotImplementedException();
        }
    }
}
