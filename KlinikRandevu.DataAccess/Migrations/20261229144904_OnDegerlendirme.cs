using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace KlinikRandevu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class OnDegerlendirme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OnDegerlendirmeId",
                table: "Randevular",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OnDegerlendirmeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HastaId = table.Column<int>(type: "integer", nullable: false),
                    Sikayet = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Aciliyet = table.Column<int>(type: "integer", nullable: false),
                    OnerilenBolumId = table.Column<int>(type: "integer", nullable: true),
                    Aciklama = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Kaynak = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Tarih = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OnDegerlendirmeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OnDegerlendirmeler_Bolumler_OnerilenBolumId",
                        column: x => x.OnerilenBolumId,
                        principalTable: "Bolumler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_OnDegerlendirmeler_Hastalar_HastaId",
                        column: x => x.HastaId,
                        principalTable: "Hastalar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_OnDegerlendirmeId",
                table: "Randevular",
                column: "OnDegerlendirmeId");

            migrationBuilder.CreateIndex(
                name: "IX_OnDegerlendirmeler_HastaId",
                table: "OnDegerlendirmeler",
                column: "HastaId");

            migrationBuilder.CreateIndex(
                name: "IX_OnDegerlendirmeler_OnerilenBolumId",
                table: "OnDegerlendirmeler",
                column: "OnerilenBolumId");

            migrationBuilder.AddForeignKey(
                name: "FK_Randevular_OnDegerlendirmeler_OnDegerlendirmeId",
                table: "Randevular",
                column: "OnDegerlendirmeId",
                principalTable: "OnDegerlendirmeler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Randevular_OnDegerlendirmeler_OnDegerlendirmeId",
                table: "Randevular");

            migrationBuilder.DropTable(
                name: "OnDegerlendirmeler");

            migrationBuilder.DropIndex(
                name: "IX_Randevular_OnDegerlendirmeId",
                table: "Randevular");

            migrationBuilder.DropColumn(
                name: "OnDegerlendirmeId",
                table: "Randevular");
        }
    }
}
