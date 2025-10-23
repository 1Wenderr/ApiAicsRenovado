namespace ApiAics.Models
{
    public class UsuarioJuriModel
    {
        public int Id { get; set; }
        public string RazaoSocial { get; set; }

        public string CNPJ { get; set; }

        public string Email { get; set; }

        public string Senha { get; set; }

        public string Telefone { get; set; }

        public string Endereco { get; set; }

        public string CEP { get; set; }

        public string Responsavel { get; set; }

        public ICollection<ProdutoModel> Produtos { get; set; }

    }
}
