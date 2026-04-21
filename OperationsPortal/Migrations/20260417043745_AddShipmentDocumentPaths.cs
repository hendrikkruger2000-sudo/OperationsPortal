using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OperationsPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddShipmentDocumentPaths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "FileRef",
                table: "Collections",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AddColumn<string>(
                name: "CommercialInvoicePath",
                table: "Collections",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomsReleasePath",
                table: "Collections",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DGDPath",
                table: "Collections",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HAWBPath",
                table: "Collections",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MAWBPath",
                table: "Collections",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherDocsPath",
                table: "Collections",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SADPath",
                table: "Collections",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "OpsUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$NWuxnlXZTHeLwGpW8rsdxeN2ggVEJv0GzX9OT1GlEcffSqPDHIPzy");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommercialInvoicePath",
                table: "Collections");

            migrationBuilder.DropColumn(
                name: "CustomsReleasePath",
                table: "Collections");

            migrationBuilder.DropColumn(
                name: "DGDPath",
                table: "Collections");

            migrationBuilder.DropColumn(
                name: "HAWBPath",
                table: "Collections");

            migrationBuilder.DropColumn(
                name: "MAWBPath",
                table: "Collections");

            migrationBuilder.DropColumn(
                name: "OtherDocsPath",
                table: "Collections");

            migrationBuilder.DropColumn(
                name: "SADPath",
                table: "Collections");

            migrationBuilder.AlterColumn<string>(
                name: "FileRef",
                table: "Collections",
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
                value: "$2a$11$ULhEdefCaYsjsSHnz1u.G.RtIDUMTx5XALbGZFWKNCpah7LhabGDq");
        }
    }
}
