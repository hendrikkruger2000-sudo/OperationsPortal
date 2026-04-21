using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OperationsPortal.Migrations
{
    /// <inheritdoc />
    public partial class InitSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CollectionDocuments");

            migrationBuilder.DropTable(
                name: "CollectionEmails");

            migrationBuilder.DropTable(
                name: "CollectionPieces");

            migrationBuilder.DropTable(
                name: "ShipmentUpdate");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Collections");

            migrationBuilder.RenameColumn(
                name: "Rating",
                table: "Ratings",
                newName: "Score");

            migrationBuilder.RenameColumn(
                name: "UpdateText",
                table: "Collections",
                newName: "Documents");

            migrationBuilder.AddColumn<DateTime>(
                name: "SubmittedAt",
                table: "Ratings",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Height",
                table: "Collections",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Length",
                table: "Collections",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Collections",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Weight",
                table: "Collections",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Width",
                table: "Collections",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SubmittedAt",
                table: "Ratings");

            migrationBuilder.DropColumn(
                name: "Height",
                table: "Collections");

            migrationBuilder.DropColumn(
                name: "Length",
                table: "Collections");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Collections");

            migrationBuilder.DropColumn(
                name: "Weight",
                table: "Collections");

            migrationBuilder.DropColumn(
                name: "Width",
                table: "Collections");

            migrationBuilder.RenameColumn(
                name: "Score",
                table: "Ratings",
                newName: "Rating");

            migrationBuilder.RenameColumn(
                name: "Documents",
                table: "Collections",
                newName: "UpdateText");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Collections",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "CollectionDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CollectionId = table.Column<int>(type: "INTEGER", nullable: false),
                    FileName = table.Column<string>(type: "TEXT", nullable: false),
                    FilePath = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CollectionDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CollectionEmails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CollectionId = table.Column<int>(type: "INTEGER", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CollectionEmails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CollectionPieces",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CollectionId = table.Column<int>(type: "INTEGER", nullable: false),
                    Height = table.Column<int>(type: "INTEGER", nullable: false),
                    Length = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    Weight = table.Column<int>(type: "INTEGER", nullable: false),
                    Width = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CollectionPieces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CollectionPieces_Collections_CollectionId",
                        column: x => x.CollectionId,
                        principalTable: "Collections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShipmentUpdate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AllocatedTo = table.Column<string>(type: "TEXT", nullable: false),
                    Dimensions = table.Column<string>(type: "TEXT", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", nullable: false),
                    ShipmentReference = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateText = table.Column<string>(type: "TEXT", nullable: false),
                    WaybillNumber = table.Column<string>(type: "TEXT", nullable: false),
                    Weight = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentUpdate", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CollectionPieces_CollectionId",
                table: "CollectionPieces",
                column: "CollectionId");
        }
    }
}
