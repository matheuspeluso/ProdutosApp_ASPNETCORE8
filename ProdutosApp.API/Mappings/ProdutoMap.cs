using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProdutosApp.API.Entities;

namespace ProdutosApp.API.Mappings
{
    public class ProdutoMap : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            builder.ToTable("PRODUTO");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nome).HasColumnName("NOME").HasMaxLength(100).IsRequired();
            builder.Property(p=> p.Preco).HasColumnName("PRECO").HasColumnType("decimal(10,2)").IsRequired();
            builder.Property(p => p.Id).HasColumnName("ID");
            builder.Property(p=> p.Quantidade).HasColumnName("QUANTIDADE").IsRequired();
            builder.Property(p=> p.DataCriacao).HasColumnName("DATA_CRIACAO").IsRequired();
            builder.Property(p=> p.Ativo).HasColumnName("ATIVO").IsRequired();
            builder.Property(p=> p.CategoriaId).HasColumnName("CATEGORIA_ID").IsRequired();

            #region Relacionamento
            
            builder.HasOne(p=> p.Categoria)
                .WithMany(c=> c.Produtos)
                .HasForeignKey(x=> x.CategoriaId);

            #endregion
        }
    }
}
