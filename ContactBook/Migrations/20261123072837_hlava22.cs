using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContactBook.Migrations
{
    /// <inheritdoc />
    public partial class hlava22 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactNotes_Contacts_ContactId",
                table: "ContactNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_ContactTags_Contacts_ContactId",
                table: "ContactTags");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ContactTags",
                table: "ContactTags");

            migrationBuilder.DropIndex(
                name: "IX_ContactTags_ContactId",
                table: "ContactTags");

            migrationBuilder.DropColumn(
                name: "TagName",
                table: "ContactTags");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ContactTags",
                newName: "TagId");

            migrationBuilder.RenameColumn(
                name: "Note",
                table: "ContactNotes",
                newName: "Name");

            migrationBuilder.AlterColumn<int>(
                name: "ContactId",
                table: "ContactTags",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TagId",
                table: "ContactTags",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<int>(
                name: "TagId1",
                table: "ContactTags",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ContactId",
                table: "ContactNotes",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ContactTags",
                table: "ContactTags",
                columns: new[] { "ContactId", "TagId" });

            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TagName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContactTags_TagId",
                table: "ContactTags",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactTags_TagId1",
                table: "ContactTags",
                column: "TagId1");

            migrationBuilder.CreateIndex(
                name: "IX_Tags_TagName",
                table: "Tags",
                column: "TagName",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ContactNotes_Contacts_ContactId",
                table: "ContactNotes",
                column: "ContactId",
                principalTable: "Contacts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContactTags_Contacts_ContactId",
                table: "ContactTags",
                column: "ContactId",
                principalTable: "Contacts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContactTags_Tags_TagId",
                table: "ContactTags",
                column: "TagId",
                principalTable: "Tags",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContactTags_Tags_TagId1",
                table: "ContactTags",
                column: "TagId1",
                principalTable: "Tags",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactNotes_Contacts_ContactId",
                table: "ContactNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_ContactTags_Contacts_ContactId",
                table: "ContactTags");

            migrationBuilder.DropForeignKey(
                name: "FK_ContactTags_Tags_TagId",
                table: "ContactTags");

            migrationBuilder.DropForeignKey(
                name: "FK_ContactTags_Tags_TagId1",
                table: "ContactTags");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ContactTags",
                table: "ContactTags");

            migrationBuilder.DropIndex(
                name: "IX_ContactTags_TagId",
                table: "ContactTags");

            migrationBuilder.DropIndex(
                name: "IX_ContactTags_TagId1",
                table: "ContactTags");

            migrationBuilder.DropColumn(
                name: "TagId1",
                table: "ContactTags");

            migrationBuilder.RenameColumn(
                name: "TagId",
                table: "ContactTags",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "ContactNotes",
                newName: "Note");

            migrationBuilder.AlterColumn<int>(
                name: "ContactId",
                table: "ContactTags",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "ContactTags",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<string>(
                name: "TagName",
                table: "ContactTags",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "ContactId",
                table: "ContactNotes",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ContactTags",
                table: "ContactTags",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ContactTags_ContactId",
                table: "ContactTags",
                column: "ContactId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContactNotes_Contacts_ContactId",
                table: "ContactNotes",
                column: "ContactId",
                principalTable: "Contacts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContactTags_Contacts_ContactId",
                table: "ContactTags",
                column: "ContactId",
                principalTable: "Contacts",
                principalColumn: "Id");
        }
    }
}
