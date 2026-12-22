using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WBP.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    ClientID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    C_FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    C_LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClntPassword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClntEmail = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Verified = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.ClientID);
                });

            migrationBuilder.CreateTable(
                name: "Freelancers",
                columns: table => new
                {
                    FreelancerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FR_FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FR_LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FR_Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    FR_Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    YearsOfExp = table.Column<int>(type: "int", nullable: true),
                    HourlyRate = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfileImage = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Headline = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    GitHubURL = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Education = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Freelancers", x => x.FreelancerID);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    SkillID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameSkill = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Proficiency_level = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.SkillID);
                });

            migrationBuilder.CreateTable(
                name: "Client_Addresses",
                columns: table => new
                {
                    ClientID = table.Column<int>(type: "int", nullable: false),
                    AddressCompany = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Client_Addresses", x => new { x.ClientID, x.AddressCompany });
                    table.ForeignKey(
                        name: "FK_Client_Addresses_Clients_ClientID",
                        column: x => x.ClientID,
                        principalTable: "Clients",
                        principalColumn: "ClientID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Jobs",
                columns: table => new
                {
                    Job_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JobBudget = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    JobDeadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PostedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    JobType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClientID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jobs", x => x.Job_ID);
                    table.ForeignKey(
                        name: "FK_Jobs_Clients_ClientID",
                        column: x => x.ClientID,
                        principalTable: "Clients",
                        principalColumn: "ClientID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Freelancer_Phones",
                columns: table => new
                {
                    FreelancerID = table.Column<int>(type: "int", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Freelancer_Phones", x => new { x.FreelancerID, x.Phone });
                    table.ForeignKey(
                        name: "FK_Freelancer_Phones_Freelancers_FreelancerID",
                        column: x => x.FreelancerID,
                        principalTable: "Freelancers",
                        principalColumn: "FreelancerID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Noti_Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Noti_IsRead = table.Column<bool>(type: "bit", nullable: false),
                    Noti_CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Noti_ReadAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Noti_Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FreelancerID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationID);
                    table.ForeignKey(
                        name: "FK_Notifications_Freelancers_FreelancerID",
                        column: x => x.FreelancerID,
                        principalTable: "Freelancers",
                        principalColumn: "FreelancerID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Freelancer_Skills",
                columns: table => new
                {
                    FreelancerID = table.Column<int>(type: "int", nullable: false),
                    SkillID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Freelancer_Skills", x => new { x.FreelancerID, x.SkillID });
                    table.ForeignKey(
                        name: "FK_Freelancer_Skills_Freelancers_FreelancerID",
                        column: x => x.FreelancerID,
                        principalTable: "Freelancers",
                        principalColumn: "FreelancerID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Freelancer_Skills_Skills_SkillID",
                        column: x => x.SkillID,
                        principalTable: "Skills",
                        principalColumn: "SkillID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Job_Skills",
                columns: table => new
                {
                    Job_ID = table.Column<int>(type: "int", nullable: false),
                    SkillID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Job_Skills", x => new { x.Job_ID, x.SkillID });
                    table.ForeignKey(
                        name: "FK_Job_Skills_Jobs_Job_ID",
                        column: x => x.Job_ID,
                        principalTable: "Jobs",
                        principalColumn: "Job_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Job_Skills_Skills_SkillID",
                        column: x => x.SkillID,
                        principalTable: "Skills",
                        principalColumn: "SkillID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Proposals",
                columns: table => new
                {
                    ProposalID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cover_Letter = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bid_Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Proposal_Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Submission_Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Job_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proposals", x => x.ProposalID);
                    table.ForeignKey(
                        name: "FK_Proposals_Jobs_Job_ID",
                        column: x => x.Job_ID,
                        principalTable: "Jobs",
                        principalColumn: "Job_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    MessageID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MSG_Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MSG_SentAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MSG_IsRead = table.Column<bool>(type: "bit", nullable: false),
                    NotificationID = table.Column<int>(type: "int", nullable: true),
                    Sender_Freelancer_ID = table.Column<int>(type: "int", nullable: true),
                    Receiver_Freelancer_ID = table.Column<int>(type: "int", nullable: true),
                    Sender_Client_ID = table.Column<int>(type: "int", nullable: true),
                    Receiver_Client_ID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.MessageID);
                    table.ForeignKey(
                        name: "FK_Messages_Clients_Receiver_Client_ID",
                        column: x => x.Receiver_Client_ID,
                        principalTable: "Clients",
                        principalColumn: "ClientID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Messages_Clients_Sender_Client_ID",
                        column: x => x.Sender_Client_ID,
                        principalTable: "Clients",
                        principalColumn: "ClientID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Messages_Freelancers_Receiver_Freelancer_ID",
                        column: x => x.Receiver_Freelancer_ID,
                        principalTable: "Freelancers",
                        principalColumn: "FreelancerID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Messages_Freelancers_Sender_Freelancer_ID",
                        column: x => x.Sender_Freelancer_ID,
                        principalTable: "Freelancers",
                        principalColumn: "FreelancerID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Messages_Notifications_NotificationID",
                        column: x => x.NotificationID,
                        principalTable: "Notifications",
                        principalColumn: "NotificationID");
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    ReviewID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rating = table.Column<int>(type: "int", nullable: true),
                    Rev_CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClientID = table.Column<int>(type: "int", nullable: false),
                    NotificationID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.ReviewID);
                    table.CheckConstraint("CK_Review_Rating", "Rating >= 1 AND Rating <= 5");
                    table.ForeignKey(
                        name: "FK_Reviews_Clients_ClientID",
                        column: x => x.ClientID,
                        principalTable: "Clients",
                        principalColumn: "ClientID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Notifications_NotificationID",
                        column: x => x.NotificationID,
                        principalTable: "Notifications",
                        principalColumn: "NotificationID");
                });

            migrationBuilder.CreateTable(
                name: "Contracts",
                columns: table => new
                {
                    ContractID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AgreedAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Con_Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EscrowStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalID = table.Column<int>(type: "int", nullable: false),
                    NotificationID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contracts", x => x.ContractID);
                    table.ForeignKey(
                        name: "FK_Contracts_Notifications_NotificationID",
                        column: x => x.NotificationID,
                        principalTable: "Notifications",
                        principalColumn: "NotificationID");
                    table.ForeignKey(
                        name: "FK_Contracts_Proposals_ProposalID",
                        column: x => x.ProposalID,
                        principalTable: "Proposals",
                        principalColumn: "ProposalID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    PaymentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pay_Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Pay_Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContractID = table.Column<int>(type: "int", nullable: false),
                    NotificationID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.PaymentID);
                    table.ForeignKey(
                        name: "FK_Payments_Contracts_ContractID",
                        column: x => x.ContractID,
                        principalTable: "Contracts",
                        principalColumn: "ContractID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Payments_Notifications_NotificationID",
                        column: x => x.NotificationID,
                        principalTable: "Notifications",
                        principalColumn: "NotificationID");
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    ProjectID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Pro_Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pro_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Methodology = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pro_Budget = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Pro_Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pro_CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.ProjectID);
                    table.ForeignKey(
                        name: "FK_Projects_Contracts_ContractID",
                        column: x => x.ContractID,
                        principalTable: "Contracts",
                        principalColumn: "ContractID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Milestones",
                columns: table => new
                {
                    MilestoneNo = table.Column<int>(type: "int", nullable: false),
                    ProjectID = table.Column<int>(type: "int", nullable: false),
                    Miles_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Miles_Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Miles_DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SequenceNum = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Milestones", x => new { x.MilestoneNo, x.ProjectID });
                    table.ForeignKey(
                        name: "FK_Milestones_Projects_ProjectID",
                        column: x => x.ProjectID,
                        principalTable: "Projects",
                        principalColumn: "ProjectID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ClntEmail",
                table: "Clients",
                column: "ClntEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_NotificationID",
                table: "Contracts",
                column: "NotificationID");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_ProposalID",
                table: "Contracts",
                column: "ProposalID");

            migrationBuilder.CreateIndex(
                name: "IX_Freelancer_Skills_SkillID",
                table: "Freelancer_Skills",
                column: "SkillID");

            migrationBuilder.CreateIndex(
                name: "IX_Freelancers_FR_Email",
                table: "Freelancers",
                column: "FR_Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Job_Skills_SkillID",
                table: "Job_Skills",
                column: "SkillID");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_ClientID",
                table: "Jobs",
                column: "ClientID");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_NotificationID",
                table: "Messages",
                column: "NotificationID");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_Receiver_Client_ID",
                table: "Messages",
                column: "Receiver_Client_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_Receiver_Freelancer_ID",
                table: "Messages",
                column: "Receiver_Freelancer_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_Sender_Client_ID",
                table: "Messages",
                column: "Sender_Client_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_Sender_Freelancer_ID",
                table: "Messages",
                column: "Sender_Freelancer_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Milestones_ProjectID",
                table: "Milestones",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_FreelancerID",
                table: "Notifications",
                column: "FreelancerID");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_ContractID",
                table: "Payments",
                column: "ContractID");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_NotificationID",
                table: "Payments",
                column: "NotificationID");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ContractID",
                table: "Projects",
                column: "ContractID");

            migrationBuilder.CreateIndex(
                name: "IX_Proposals_Job_ID",
                table: "Proposals",
                column: "Job_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ClientID",
                table: "Reviews",
                column: "ClientID");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_NotificationID",
                table: "Reviews",
                column: "NotificationID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Client_Addresses");

            migrationBuilder.DropTable(
                name: "Freelancer_Phones");

            migrationBuilder.DropTable(
                name: "Freelancer_Skills");

            migrationBuilder.DropTable(
                name: "Job_Skills");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "Milestones");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "Contracts");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Proposals");

            migrationBuilder.DropTable(
                name: "Freelancers");

            migrationBuilder.DropTable(
                name: "Jobs");

            migrationBuilder.DropTable(
                name: "Clients");
        }
    }
}
