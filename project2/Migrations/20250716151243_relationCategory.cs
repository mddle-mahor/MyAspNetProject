using Microsoft.EntityFrameworkCore.Migrations;

namespace project2.Migrations
{
    public partial class relationCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "topics",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_topics_CategoryId",
                table: "topics",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_topics_categorys_CategoryId",
                table: "topics",
                column: "CategoryId",
                principalTable: "categorys",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_topics_categorys_CategoryId",
                table: "topics");

            migrationBuilder.DropIndex(
                name: "IX_topics_CategoryId",
                table: "topics");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "topics");
        }
    }
}
