using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class BranchRole : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_agents_company_company_id",
            schema: "security",
            table: "agents");

        migrationBuilder.DropForeignKey(
            name: "fk_users_company_company_id",
            schema: "security",
            table: "users");

        migrationBuilder.DropPrimaryKey(
            name: "pk_company",
            schema: "security",
            table: "company");

        migrationBuilder.RenameTable(
            name: "company",
            schema: "security",
            newName: "companies",
            newSchema: "security");

        migrationBuilder.AddColumn<bool>(
            name: "is_parent",
            schema: "security",
            table: "branches",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddPrimaryKey(
            name: "pk_companies",
            schema: "security",
            table: "companies",
            column: "id");

        migrationBuilder.CreateTable(
            name: "agent_roles",
            schema: "security",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                agent_id = table.Column<int>(type: "int", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_agent_roles", x => x.id);
                table.ForeignKey(
                    name: "fk_agent_roles_agents_agent_id",
                    column: x => x.agent_id,
                    principalSchema: "security",
                    principalTable: "agents",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_agent_roles_asp_net_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "branch_roles",
            schema: "security",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                branch_id = table.Column<int>(type: "int", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_branch_roles", x => x.id);
                table.ForeignKey(
                    name: "fk_branch_roles_asp_net_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_branch_roles_branches_branch_id",
                    column: x => x.branch_id,
                    principalSchema: "security",
                    principalTable: "branches",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_agent_roles_agent_id",
            schema: "security",
            table: "agent_roles",
            column: "agent_id");

        migrationBuilder.CreateIndex(
            name: "ix_agent_roles_role_id",
            schema: "security",
            table: "agent_roles",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_branch_roles_branch_id",
            schema: "security",
            table: "branch_roles",
            column: "branch_id");

        migrationBuilder.CreateIndex(
            name: "ix_branch_roles_role_id",
            schema: "security",
            table: "branch_roles",
            column: "role_id");

        migrationBuilder.AddForeignKey(
            name: "fk_agents_companies_company_id",
            schema: "security",
            table: "agents",
            column: "company_id",
            principalSchema: "security",
            principalTable: "companies",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_users_companies_company_id",
            schema: "security",
            table: "users",
            column: "company_id",
            principalSchema: "security",
            principalTable: "companies",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_agents_companies_company_id",
            schema: "security",
            table: "agents");

        migrationBuilder.DropForeignKey(
            name: "fk_users_companies_company_id",
            schema: "security",
            table: "users");

        migrationBuilder.DropTable(
            name: "agent_roles",
            schema: "security");

        migrationBuilder.DropTable(
            name: "branch_roles",
            schema: "security");

        migrationBuilder.DropPrimaryKey(
            name: "pk_companies",
            schema: "security",
            table: "companies");

        migrationBuilder.DropColumn(
            name: "is_parent",
            schema: "security",
            table: "branches");

        migrationBuilder.RenameTable(
            name: "companies",
            schema: "security",
            newName: "company",
            newSchema: "security");

        migrationBuilder.AddPrimaryKey(
            name: "pk_company",
            schema: "security",
            table: "company",
            column: "id");

        migrationBuilder.AddForeignKey(
            name: "fk_agents_company_company_id",
            schema: "security",
            table: "agents",
            column: "company_id",
            principalSchema: "security",
            principalTable: "company",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_users_company_company_id",
            schema: "security",
            table: "users",
            column: "company_id",
            principalSchema: "security",
            principalTable: "company",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }
}
