using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OperationsPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddQuotesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Quotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QuoteNumber = table.Column<string>(type: "TEXT", nullable: false),
                    ShipmentType = table.Column<string>(type: "TEXT", nullable: false),
                    IncoTerm = table.Column<string>(type: "TEXT", nullable: false),
                    CollectionDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ShipperNotes = table.Column<string>(type: "TEXT", nullable: false),
                    MSDSPath = table.Column<string>(type: "TEXT", nullable: true),
                    CommercialInvoicePath = table.Column<string>(type: "TEXT", nullable: true),
                    CollectionCompanyName = table.Column<string>(type: "TEXT", nullable: false),
                    CollectionStreet = table.Column<string>(type: "TEXT", nullable: false),
                    CollectionCity = table.Column<string>(type: "TEXT", nullable: false),
                    CollectionPostalCode = table.Column<string>(type: "TEXT", nullable: false),
                    CollectionCountry = table.Column<string>(type: "TEXT", nullable: false),
                    CollectionContactName = table.Column<string>(type: "TEXT", nullable: false),
                    CollectionContactNumber = table.Column<string>(type: "TEXT", nullable: false),
                    CollectionEmails = table.Column<string>(type: "TEXT", nullable: false),
                    DeliveryCompanyName = table.Column<string>(type: "TEXT", nullable: false),
                    DeliveryStreet = table.Column<string>(type: "TEXT", nullable: false),
                    DeliveryCity = table.Column<string>(type: "TEXT", nullable: false),
                    DeliveryPostalCode = table.Column<string>(type: "TEXT", nullable: false),
                    DeliveryCountry = table.Column<string>(type: "TEXT", nullable: false),
                    DeliveryContactName = table.Column<string>(type: "TEXT", nullable: false),
                    DeliveryContactNumber = table.Column<string>(type: "TEXT", nullable: false),
                    DeliveryEmails = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quotes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuotePieces",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QuoteId = table.Column<int>(type: "INTEGER", nullable: false),
                    Weight = table.Column<decimal>(type: "TEXT", nullable: false),
                    Length = table.Column<decimal>(type: "TEXT", nullable: false),
                    Width = table.Column<decimal>(type: "TEXT", nullable: false),
                    Height = table.Column<decimal>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuotePieces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuotePieces_Quotes_QuoteId",
                        column: x => x.QuoteId,
                        principalTable: "Quotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "OpsUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$X0UC0f1MRe/AC3djeS.GMu9LAYKEyxyG3WD9OMFbTw2PKszts9p6S");

            migrationBuilder.CreateIndex(
                name: "IX_QuotePieces_QuoteId",
                table: "QuotePieces",
                column: "QuoteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuotePieces");

            migrationBuilder.DropTable(
                name: "Quotes");

            migrationBuilder.UpdateData(
                table: "OpsUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$U80OMmBrMf0.jlmAiYng5euNNc4IiZ0D..XYmURTOnvafdCoZv/Jq");
        }
    }
}
