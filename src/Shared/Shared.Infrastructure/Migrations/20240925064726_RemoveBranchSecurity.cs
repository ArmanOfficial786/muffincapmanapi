using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class RemoveBranchSecurity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "agent_users",
            schema: "security",
            columns: table => new
            {
                id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                agent_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_agent_users", x => x.id);
                table.ForeignKey(
                    name: "fk_agent_users_agents_agent_id",
                    column: x => x.agent_id,
                    principalSchema: "security",
                    principalTable: "agents",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "fk_agent_users_asp_net_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.Sql(
            "insert into [security].agent_users (user_id, agent_id, from_date, to_date) "
                + "select bu.user_id, b.agent_id, bu.from_date, bu.to_date "
                + "from [security].branch_users bu join [security].branches b "
                + "on bu.branch_id = b.id;"
        );

        migrationBuilder.DropTable(name: "branch_roles", schema: "security");

        migrationBuilder.DropTable(name: "branch_users", schema: "security");

        migrationBuilder.DropTable(name: "branches", schema: "security");

        migrationBuilder.CreateIndex(
            name: "ix_agent_users_agent_id",
            schema: "security",
            table: "agent_users",
            column: "agent_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_agent_users_user_id",
            schema: "security",
            table: "agent_users",
            column: "user_id"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "branches",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                agent_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                entry_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                updated_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                eng_address = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: false
                ),
                eng_name = table.Column<string>(
                    type: "nvarchar(256)",
                    maxLength: 256,
                    nullable: false
                ),
                entry_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                is_parent = table.Column<bool>(type: "bit", nullable: false),
                nep_address = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: false
                ),
                nep_name = table.Column<string>(
                    type: "nvarchar(256)",
                    maxLength: 256,
                    nullable: false
                ),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                verification_status = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_branches", x => x.id);
                table.ForeignKey(
                    name: "fk_branches_agent_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "agent_roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "fk_branches_agents_agent_id",
                    column: x => x.agent_id,
                    principalSchema: "security",
                    principalTable: "agents",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "fk_branches_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id"
                );
                table.ForeignKey(
                    name: "fk_branches_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "branch_roles",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                entry_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                updated_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                branch_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                entry_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                verification_status = table.Column<int>(type: "int", nullable: false),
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
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "fk_branch_roles_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id"
                );
                table.ForeignKey(
                    name: "fk_branch_roles_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id"
                );
                table.ForeignKey(
                    name: "fk_branch_roles_branches_branch_id",
                    column: x => x.branch_id,
                    principalSchema: "security",
                    principalTable: "branches",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "branch_users",
            schema: "security",
            columns: table => new
            {
                id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                branch_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_branch_users", x => x.id);
                table.ForeignKey(
                    name: "fk_branch_users_asp_net_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "fk_branch_users_branches_branch_id",
                    column: x => x.branch_id,
                    principalSchema: "security",
                    principalTable: "branches",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.Sql(
            @$"
            insert into security.branches (
                id, eng_name, nep_name, eng_address, nep_address, agent_id,
                is_parent, role_id, from_date, to_date, entry_by_id,
                updated_by_id, entry_date, updated_date, verification_status
            )
            select newid() id, a.eng_name, a.nep_name, a.eng_address, a.nep_address, a.id agent_id,
                0 is_parent, null role_id, a.from_date, a.to_date, a.entry_by_id,
                a.updated_by_id, a.entry_date, a.updated_date, 0 verification_status
            from security.agents a
            where a.id in (select au.agent_id from security.agent_users au);"
        );

        migrationBuilder.Sql(
            @$"
            insert into security.branch_users (user_id, branch_id, from_date, to_date)
            select au.user_id, b.id, au.from_date, au.to_date 
            from security.agent_users au
            join security.branches b 
                on au.agent_id  = b.agent_id;"
        );

        migrationBuilder.DropTable(name: "agent_users", schema: "security");

        migrationBuilder.CreateIndex(
            name: "ix_branch_roles_branch_id",
            schema: "security",
            table: "branch_roles",
            column: "branch_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_branch_roles_entry_by_id",
            schema: "security",
            table: "branch_roles",
            column: "entry_by_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_branch_roles_role_id",
            schema: "security",
            table: "branch_roles",
            column: "role_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_branch_roles_updated_by_id",
            schema: "security",
            table: "branch_roles",
            column: "updated_by_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_branch_users_branch_id",
            schema: "security",
            table: "branch_users",
            column: "branch_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_branch_users_user_id",
            schema: "security",
            table: "branch_users",
            column: "user_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_branches_agent_id",
            schema: "security",
            table: "branches",
            column: "agent_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_branches_entry_by_id",
            schema: "security",
            table: "branches",
            column: "entry_by_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_branches_role_id",
            schema: "security",
            table: "branches",
            column: "role_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_branches_updated_by_id",
            schema: "security",
            table: "branches",
            column: "updated_by_id"
        );
    }
}
