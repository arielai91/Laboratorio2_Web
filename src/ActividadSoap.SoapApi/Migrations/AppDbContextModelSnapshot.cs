using ActividadSoap.SoapApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ActividadSoap.SoapApi.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.8")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

        modelBuilder.Entity("ActividadSoap.SoapApi.Models.Producto", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("integer")
                    .HasColumnName("id");

                b.Property<double>("Costo")
                    .HasColumnType("double precision")
                    .HasColumnName("costo");

                b.Property<string>("Descripcion")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("character varying(100)")
                    .HasColumnName("descripcion");

                b.Property<int>("IdTipo")
                    .HasColumnType("integer")
                    .HasColumnName("id_tipo");

                b.Property<double>("Valor")
                    .HasColumnType("double precision")
                    .HasColumnName("valor");

                b.HasKey("Id");

                b.HasIndex("IdTipo");

                b.ToTable("producto");
            });

        modelBuilder.Entity("ActividadSoap.SoapApi.Models.TipoProducto", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("integer")
                    .HasColumnName("id");

                b.Property<string>("Tipo")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("character varying(100)")
                    .HasColumnName("tipo");

                b.HasKey("Id");

                b.ToTable("tipo_producto");
            });

        modelBuilder.Entity("ActividadSoap.SoapApi.Models.Producto", b =>
            {
                b.HasOne("ActividadSoap.SoapApi.Models.TipoProducto", "TipoProducto")
                    .WithMany("Productos")
                    .HasForeignKey("IdTipo")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("TipoProducto");
            });

        modelBuilder.Entity("ActividadSoap.SoapApi.Models.TipoProducto", b =>
            {
                b.Navigation("Productos");
            });
    }
}
