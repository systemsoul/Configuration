using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Configuration.Infrastructure.Persistence.Migrations;

public partial class InitialConfiguration : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ConfigurationPsps",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Logo = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConfigurationPsps", item => item.Id);
            });

        migrationBuilder.CreateTable(
            name: "ConfigurationServices",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConfigurationServices", item => item.Id);
            });

        migrationBuilder.CreateTable(
            name: "ConfigurationFeatureDefinitions",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Key = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                ServiceCode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ModuleName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ConfigurationJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConfigurationFeatureDefinitions", item => item.Id);
            });

        migrationBuilder.CreateTable(
            name: "ConfigurationNavigations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ClientName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                NavigationJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConfigurationNavigations", item => item.Id);
            });

        migrationBuilder.CreateTable(
            name: "ConfigurationPspServices",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PspId = table.Column<int>(type: "int", nullable: false),
                ServiceId = table.Column<int>(type: "int", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConfigurationPspServices", item => item.Id);
                table.ForeignKey(
                    name: "FK_ConfigurationPspServices_ConfigurationPsps_PspId",
                    column: item => item.PspId,
                    principalTable: "ConfigurationPsps",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ConfigurationPspServices_ConfigurationServices_ServiceId",
                    column: item => item.ServiceId,
                    principalTable: "ConfigurationServices",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ConfigurationModules",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PspServiceId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Enabled = table.Column<bool>(type: "bit", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConfigurationModules", item => item.Id);
                table.ForeignKey(
                    name: "FK_ConfigurationModules_ConfigurationPspServices_PspServiceId",
                    column: item => item.PspServiceId,
                    principalTable: "ConfigurationPspServices",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ConfigurationPspFeatures",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ModuleId = table.Column<int>(type: "int", nullable: false),
                DefinitionId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                ConfigurationJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConfigurationPspFeatures", item => item.Id);
                table.ForeignKey(
                    name: "FK_ConfigurationPspFeatures_ConfigurationModules_ModuleId",
                    column: item => item.ModuleId,
                    principalTable: "ConfigurationModules",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ConfigurationPspFeatures_ConfigurationFeatureDefinitions_DefinitionId",
                    column: item => item.DefinitionId,
                    principalTable: "ConfigurationFeatureDefinitions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ConfigurationPsps_Code",
            table: "ConfigurationPsps",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ConfigurationServices_Code",
            table: "ConfigurationServices",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ConfigurationNavigations_ClientName",
            table: "ConfigurationNavigations",
            column: "ClientName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ConfigurationPspServices_PspId_SortOrder",
            table: "ConfigurationPspServices",
            columns: new[] { "PspId", "SortOrder" });

        migrationBuilder.CreateIndex(
            name: "IX_ConfigurationPspServices_ServiceId_PspId",
            table: "ConfigurationPspServices",
            columns: new[] { "ServiceId", "PspId" });

        migrationBuilder.CreateIndex(
            name: "IX_ConfigurationModules_PspServiceId_SortOrder",
            table: "ConfigurationModules",
            columns: new[] { "PspServiceId", "SortOrder" });

        migrationBuilder.CreateIndex(
            name: "IX_ConfigurationPspFeatures_ModuleId_SortOrder",
            table: "ConfigurationPspFeatures",
            columns: new[] { "ModuleId", "SortOrder" });

        migrationBuilder.CreateIndex(
            name: "IX_ConfigurationPspFeatures_DefinitionId",
            table: "ConfigurationPspFeatures",
            column: "DefinitionId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ConfigurationPspFeatures");
        migrationBuilder.DropTable(name: "ConfigurationModules");
        migrationBuilder.DropTable(name: "ConfigurationPspServices");
        migrationBuilder.DropTable(name: "ConfigurationFeatureDefinitions");
        migrationBuilder.DropTable(name: "ConfigurationNavigations");
        migrationBuilder.DropTable(name: "ConfigurationPsps");
        migrationBuilder.DropTable(name: "ConfigurationServices");
    }
}
