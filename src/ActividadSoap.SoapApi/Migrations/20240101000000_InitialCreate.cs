using ActividadSoap.SoapApi.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ActividadSoap.SoapApi.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20240101000000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "tipo_producto",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                tipo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_tipo_producto", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "producto",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                id_tipo = table.Column<int>(type: "integer", nullable: false),
                descripcion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                valor = table.Column<double>(type: "double precision", nullable: false),
                costo = table.Column<double>(type: "double precision", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_producto", x => x.id);
                table.ForeignKey(
                    name: "FK_producto_tipo_producto_id_tipo",
                    column: x => x.id_tipo,
                    principalTable: "tipo_producto",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_producto_id_tipo",
            table: "producto",
            column: "id_tipo");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "producto");

        migrationBuilder.DropTable(
            name: "tipo_producto");
    }
}
