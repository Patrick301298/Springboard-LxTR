using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kanban.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCardVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "version",
                table: "cards",
                type: "integer",
                nullable: false,
                // EF sinh ra 0. Version bắt đầu từ 1, để 0 thì card đã có sẵn sẽ không sửa được.
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "version",
                table: "cards");
        }
    }
}
