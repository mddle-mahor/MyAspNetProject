using Microsoft.EntityFrameworkCore.Migrations;

namespace project2.Migrations
{
    public partial class addmenu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "menus",
                columns: table => new
                {
                    MenuId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MenuTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Menudescription = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MenuImage = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MenuSort = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_menus", x => x.MenuId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "menus");
        }
    }
}
