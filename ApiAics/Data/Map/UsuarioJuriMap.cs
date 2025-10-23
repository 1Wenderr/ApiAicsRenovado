using Microsoft.EntityFrameworkCore;
using ApiAics.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiAics.Data.Map
{
    public class UsuarioJuriMap : IEntityTypeConfiguration<UsuarioJuriModel>
    {
        public void Configure(EntityTypeBuilder<UsuarioJuriModel> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.RazaoSocial).IsRequired().HasMaxLength(255);
            builder.Property(x => x.CNPJ).IsRequired().HasMaxLength(14);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(180);
            builder.Property(x => x.Senha).IsRequired().HasMaxLength(180);
            builder.Property(x => x.Telefone).IsRequired().HasMaxLength(11);
            builder.Property(x => x.Endereco).IsRequired().HasMaxLength(180);
            builder.Property(x => x.CEP).IsRequired().HasMaxLength(8);
            builder.Property(x => x.Responsavel).IsRequired().HasMaxLength(255);
        }
    }

}
