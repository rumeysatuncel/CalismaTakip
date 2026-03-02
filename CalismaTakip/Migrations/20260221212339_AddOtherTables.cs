using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CalismaTakip.Migrations
{
    /// <inheritdoc />
    public partial class AddOtherTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CalismaKayitlari",
                columns: table => new
                {
                    CalismaKaydiID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersID = table.Column<int>(type: "int", nullable: false),
                    CalismaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CalismaSuresi = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalismaKayitlari", x => x.CalismaKaydiID);
                    table.ForeignKey(
                        name: "FK_CalismaKayitlari_Dersler_DersID",
                        column: x => x.DersID,
                        principalTable: "Dersler",
                        principalColumn: "DersID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Odevler",
                columns: table => new
                {
                    OdevID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersID = table.Column<int>(type: "int", nullable: false),
                    Baslik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TeslimTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TamamlandiMi = table.Column<bool>(type: "bit", nullable: false),
                    TamamlanmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Odevler", x => x.OdevID);
                    table.ForeignKey(
                        name: "FK_Odevler_Dersler_DersID",
                        column: x => x.DersID,
                        principalTable: "Dersler",
                        principalColumn: "DersID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sinavlar",
                columns: table => new
                {
                    SinavID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersID = table.Column<int>(type: "int", nullable: false),
                    SinavAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SinavTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HedefCalismaSaati = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sinavlar", x => x.SinavID);
                    table.ForeignKey(
                        name: "FK_Sinavlar_Dersler_DersID",
                        column: x => x.DersID,
                        principalTable: "Dersler",
                        principalColumn: "DersID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CalismaKayitlari_DersID",
                table: "CalismaKayitlari",
                column: "DersID");

            migrationBuilder.CreateIndex(
                name: "IX_Odevler_DersID",
                table: "Odevler",
                column: "DersID");

            migrationBuilder.CreateIndex(
                name: "IX_Sinavlar_DersID",
                table: "Sinavlar",
                column: "DersID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CalismaKayitlari");

            migrationBuilder.DropTable(
                name: "Odevler");

            migrationBuilder.DropTable(
                name: "Sinavlar");
        }
    }
}
