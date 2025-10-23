using ApiAics.Enums;

namespace ApiAics.Models
{
    public class PagamentoModel
    {
        public int Id { get; set; }

        // Relacionamento com Usuário Pessoa Física (opcional)
        public int? UsuarioId { get; set; }
        public UsuarioModel Usuario { get; set; }

        // Relacionamento com Usuário Pessoa Jurídica (opcional)
        public int? UsuarioJuriId { get; set; }
        public UsuarioJuriModel UsuarioJuri { get; set; }

        // Dados do pedido
        public DateTime DataPedido { get; set; } = DateTime.Now;
        public decimal ValorTotal { get; set; }

        // Status do pedido / pagamento
        public StatusPedido Status { get; set; }

        // Itens do pedido
        public ICollection<ItemPedidoModel> Itens { get; set; } = new List<ItemPedidoModel>();
    }
}
