using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Catalogo_Galactico_api.Migrations;

[DbContext(typeof(GalaxiaDb))]
[Migration("20261203050000_PropiedadPersonajeYRoles")]
public partial class PropiedadPersonajeYRoles : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "UsuarioId",
            table: "Personajes",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Rol",
            table: "Usuarios",
            type: "varchar(30)",
            maxLength: 30,
            nullable: false,
            defaultValue: "Usuario")
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_Personajes_UsuarioId",
            table: "Personajes",
            column: "UsuarioId");

        migrationBuilder.AddForeignKey(
            name: "FK_Personajes_Usuarios_UsuarioId",
            table: "Personajes",
            column: "UsuarioId",
            principalTable: "Usuarios",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Personajes_Usuarios_UsuarioId",
            table: "Personajes");

        migrationBuilder.DropIndex(
            name: "IX_Personajes_UsuarioId",
            table: "Personajes");

        migrationBuilder.DropColumn(
            name: "UsuarioId",
            table: "Personajes");

        migrationBuilder.DropColumn(
            name: "Rol",
            table: "Usuarios");
    }
}
