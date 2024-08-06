using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class CustomerUser : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.CreateTable(
            name: "cusotmer_user",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                user_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                password_hash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                lockout_enabled = table.Column<bool>(type: "bit", nullable: false),
                lockout_end = table.Column<DateTime>(type: "datetime2", nullable: true),
                access_failed_count = table.Column<int>(type: "int", nullable: false),
                customer_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                entry_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                updated_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                entry_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                verification_status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_cusotmer_user", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_cusotmer_user_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_cusotmer_user_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_cusotmer_user_scheme_customer_customer_id",
                    column: x => x.customer_id,
                    principalSchema: "open_end",
                    principalTable: "scheme_customers",
                    principalColumn: "id");
            });

        _ = migrationBuilder.CreateIndex(
            name: "ix_cusotmer_user_customer_id",
            schema: "open_end",
            table: "cusotmer_user",
            column: "customer_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_cusotmer_user_entry_by_id",
            schema: "open_end",
            table: "cusotmer_user",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_cusotmer_user_updated_by_id",
            schema: "open_end",
            table: "cusotmer_user",
            column: "updated_by_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.DropTable(
            name: "cusotmer_user",
            schema: "open_end");
    }
}
