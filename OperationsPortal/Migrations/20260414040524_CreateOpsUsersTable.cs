using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OperationsPortal.Migrations
{
    /// <inheritdoc />
    public partial class CreateOpsUsersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "OpsUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$VfgsBQea8OrxJcg.qHmrb.PAZByMHHNgPS7jqrphn6uhNVDXsQg/a");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "OpsUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$o7DY8QaKlKuiyXH/XbFFjegIbDvIxeRDhwdnygMMGjpfP72ERANXC");
        }
    }
}
