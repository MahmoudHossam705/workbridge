using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WBP.Migrations
{
    /// <inheritdoc />
    public partial class AddClientToNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Freelancers_FreelancerID",
                table: "Notifications");

            migrationBuilder.AlterColumn<int>(
                name: "FreelancerID",
                table: "Notifications",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ClientID",
                table: "Notifications",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ClientID",
                table: "Notifications",
                column: "ClientID");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Clients_ClientID",
                table: "Notifications",
                column: "ClientID",
                principalTable: "Clients",
                principalColumn: "ClientID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Freelancers_FreelancerID",
                table: "Notifications",
                column: "FreelancerID",
                principalTable: "Freelancers",
                principalColumn: "FreelancerID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Clients_ClientID",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Freelancers_FreelancerID",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_ClientID",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "ClientID",
                table: "Notifications");

            migrationBuilder.AlterColumn<int>(
                name: "FreelancerID",
                table: "Notifications",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Freelancers_FreelancerID",
                table: "Notifications",
                column: "FreelancerID",
                principalTable: "Freelancers",
                principalColumn: "FreelancerID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
