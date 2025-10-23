using ApiAics.Repositorios.Interfaces;
using ApiAics.Models;
using ApiAics.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiAics.Repositorios
{
    public class ProdutoRepositorio : IProdutoRepositorio
    {
        private readonly SistemaAicsDbContext _DbContext;
        private ProdutoModel produto;

        public ProdutoRepositorio(SistemaAicsDbContext sistemaAicsDbContext)
        {
            _DbContext = sistemaAicsDbContext;
        }

        public async Task<ProdutoModel> Adicionar(ProdutoModel produtoModel)
        {
            await _DbContext.Produto.AddAsync(produtoModel);
            await _DbContext.SaveChangesAsync();

            return produtoModel;
        }

        public async Task<bool> Apagar(int id)
        {
            ProdutoModel produtoPorId = await BuscarPorId(id);
            if (produtoPorId == null)
            {
                throw new Exception($"Produto do Id {id} não foi encontrado.");
            }

            _DbContext.Produto.Remove(produtoPorId);
            await _DbContext.SaveChangesAsync();

            return true;
        }

        public async Task<ProdutoModel> Atualizar(ProdutoModel produtoModel, int id)
        {
            ProdutoModel produtoPorId = await BuscarPorId(id);
            if(produtoPorId == null)
            {
                throw new Exception($"Produto do Id {id} não foi encontrado.");
            }

            produtoPorId.Nome = produto.Nome;
            produtoPorId.Descricao = produto.Descricao;
            produtoPorId.Preco = produto.Preco;
            produtoPorId.Estoque = produto.Estoque;
            produtoPorId.ImagemUrl = produto.ImagemUrl;
            produtoPorId.CategoriaId = produto.CategoriaId;

            _DbContext.Produto.Update(produtoPorId);
            await _DbContext.SaveChangesAsync();

            return produtoPorId;
        }

        public async Task<ProdutoModel> BuscarPorId(int id)
        {
            return await _DbContext.Produto
                .Include(x => x.Usuario)
                .Include(x => x.UsuarioJuri)
                .Include(x => x.Categoria)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<ProdutoModel>> BuscarTodosProdutos()
        {
            return await _DbContext.Produto
                .Include(x => x.Usuario)
                .Include(x => x.UsuarioJuri)
                .Include(x => x.Categoria)
                .ToListAsync();
        }
    }
}
