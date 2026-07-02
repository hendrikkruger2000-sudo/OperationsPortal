using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OperationsPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddQuoteRates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "QuoteNumber",
                table: "Quotes",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AddColumn<decimal>(
                name: "AirFreightRate",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CollectionRate",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CustomsClearanceRate",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CustomsDuties",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CustomsVATs",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DGDeclaration",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DeliveryRate",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FuelSurcharge",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Insurance",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Packaging",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RoadFreightRate",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SeaFreightRate",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "OpsUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$.1UJm2YjQ8Ib7XmXt9Aa1eJeMaBlZ/PbtwpQtfKnQBh1kijMnBQcu");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AirFreightRate",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "CollectionRate",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "CustomsClearanceRate",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "CustomsDuties",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "CustomsVATs",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "DGDeclaration",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "DeliveryRate",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "FuelSurcharge",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "Insurance",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "Packaging",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "RoadFreightRate",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "SeaFreightRate",
                table: "Quotes");

            migrationBuilder.AlterColumn<string>(
                name: "QuoteNumber",
                table: "Quotes",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "OpsUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$X0UC0f1MRe/AC3djeS.GMu9LAYKEyxyG3WD9OMFbTw2PKszts9p6S");
        }
    }
}
