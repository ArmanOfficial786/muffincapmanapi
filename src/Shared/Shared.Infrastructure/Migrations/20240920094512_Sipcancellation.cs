using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class Sipcancellation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "sip_cancellations",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                customer_sip_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                entry_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                updated_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                entry_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                verification_status = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_sip_cancellations", x => x.id);
                table.ForeignKey(
                    name: "fk_sip_cancellations_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id"
                );
                table.ForeignKey(
                    name: "fk_sip_cancellations_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id"
                );
                table.ForeignKey(
                    name: "fk_sip_cancellations_sips_customer_sip_id",
                    column: x => x.customer_sip_id,
                    principalSchema: "open_end",
                    principalTable: "sips",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "ix_sip_cancellations_customer_sip_id",
            schema: "open_end",
            table: "sip_cancellations",
            column: "customer_sip_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_sip_cancellations_entry_by_id",
            schema: "open_end",
            table: "sip_cancellations",
            column: "entry_by_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_sip_cancellations_updated_by_id",
            schema: "open_end",
            table: "sip_cancellations",
            column: "updated_by_id"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "sip_cancellations", schema: "open_end");
    }
}
