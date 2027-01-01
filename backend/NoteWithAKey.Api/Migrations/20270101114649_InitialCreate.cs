using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace NoteWithAKey.Api.Migrations;

/// <inheritdoc />
public partial class _20270101114649_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Texts",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                TextPasswordHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                TextContent = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Texts", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Texts_TextPasswordHash",
            table: "Texts",
            column: "TextPasswordHash",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Texts");
    }
}
