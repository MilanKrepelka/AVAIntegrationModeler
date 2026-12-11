using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AVAIntegrationModeler.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDeploymentStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Deployments",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "HandedOver");

            migrationBuilder.AddColumn<DateTime>(
                name: "StatusChangedAtUtc",
                table: "Deployments",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DeploymentStatusChanges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    DeploymentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FromStatus = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ToStatus = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ChangedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ChangedBy = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Note = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    IsAutomatic = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    LastSavedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeploymentStatusChanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeploymentStatusChanges_Deployments_DeploymentId",
                        column: x => x.DeploymentId,
                        principalTable: "Deployments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DeploymentStatusChanges_DeploymentId_ChangedAtUtc",
                table: "DeploymentStatusChanges",
                columns: new[] { "DeploymentId", "ChangedAtUtc" });

            // Stávající nasazení: s vyplněným datem posledního nasazení (ukončený vývoj) jsou Nasazeno,
            // ostatní zůstávají ve výchozím stavu Předáno ke kontrole. Stav lze pak ručně upravit.
            migrationBuilder.Sql(
                "UPDATE \"Deployments\" SET \"Status\" = 'Deployed', \"StatusChangedAtUtc\" = \"LastDeploymentDateTime\" " +
                "WHERE \"LastDeploymentDateTime\" IS NOT NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeploymentStatusChanges");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Deployments");

            migrationBuilder.DropColumn(
                name: "StatusChangedAtUtc",
                table: "Deployments");
        }
    }
}
