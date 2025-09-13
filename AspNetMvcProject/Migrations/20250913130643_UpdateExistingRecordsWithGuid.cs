using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspNetMvcProject.Migrations
{
    /// <inheritdoc />
    public partial class UpdateExistingRecordsWithGuid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Mevcut kayıtlar için GUID oluştur (PublicId alanı '00000000-0000-0000-0000-000000000000' olanlar için)
            migrationBuilder.Sql(@"
                UPDATE Basvurular 
                SET PublicId = NEWID() 
                WHERE PublicId = '00000000-0000-0000-0000-000000000000'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
