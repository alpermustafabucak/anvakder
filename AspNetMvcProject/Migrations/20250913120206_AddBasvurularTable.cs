using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspNetMvcProject.Migrations
{
    /// <inheritdoc />
    public partial class AddBasvurularTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Basvurular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VakfikebirDurum = table.Column<int>(type: "int", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TCKimlik = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    DogumTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DogumYeri = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CepNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    AnneAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BabaAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TaahhutOnay = table.Column<bool>(type: "bit", nullable: false),
                    KVKKOnay = table.Column<bool>(type: "bit", nullable: false),
                    Universite = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Bolum = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Sinif = table.Column<int>(type: "int", nullable: true),
                    NotOrtalama = table.Column<int>(type: "int", nullable: true),
                    SinifTekrar = table.Column<int>(type: "int", nullable: true),
                    BabaMeslegi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AnneMeslegi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AylikToplamGelir = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EvDurum = table.Column<int>(type: "int", nullable: true),
                    UniversitedeOkuyanKardes = table.Column<int>(type: "int", nullable: true),
                    VakfikebirKoy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DernekYonetimiReferans = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NedenBursVermeliyiz = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IBAN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OgrenciBelgesiPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NufusKayitOrnegiPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TranskriptPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    GelirBelgesiPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IkametgahBelgesiPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OzelDurumBelgesiPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BasvuruTarihi = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BasvuruDurumu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Beklemede"),
                    YoneticiNotu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Basvurular", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Basvurular_BasvuruTarihi",
                table: "Basvurular",
                column: "BasvuruTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_Basvurular_TCKimlik",
                table: "Basvurular",
                column: "TCKimlik",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Basvurular");
        }
    }
}
