using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OperationsPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddFileRefAndWaybillToCollection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileRef",
                table: "Collections",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "OpsUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$ucmBwNJ2DL16.5n0IkHM3.lgoJPYu10wkTd4HKLouPKhxUjwLP06.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileRef",
                table: "Collections");

            migrationBuilder.UpdateData(
                table: "OpsUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$VfgsBQea8OrxJcg.qHmrb.PAZByMHHNgPS7jqrphn6uhNVDXsQg/a");
        }
    }
}
