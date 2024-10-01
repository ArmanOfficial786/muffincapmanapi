using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class CustomerSIPChanged : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "scheme_customer_sip_parameters", schema: "open_end");

        migrationBuilder.AddColumn<decimal>(
            name: "amount",
            schema: "open_end",
            table: "scheme_customer_sips",
            type: "decimal(18,2)",
            precision: 18,
            scale: 2,
            nullable: false,
            defaultValue: 0m
        );

        migrationBuilder.AddColumn<int>(
            name: "interval_type",
            schema: "open_end",
            table: "scheme_customer_sips",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.AddColumn<int>(
            name: "payment_type",
            schema: "open_end",
            table: "scheme_customer_sips",
            type: "int",
            nullable: true
        );

        migrationBuilder.AddColumn<int>(
            name: "status",
            schema: "open_end",
            table: "scheme_customer_sips",
            type: "int",
            nullable: false,
            defaultValue: 0
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "amount",
            schema: "open_end",
            table: "scheme_customer_sips"
        );

        migrationBuilder.DropColumn(
            name: "interval_type",
            schema: "open_end",
            table: "scheme_customer_sips"
        );

        migrationBuilder.DropColumn(
            name: "payment_type",
            schema: "open_end",
            table: "scheme_customer_sips"
        );

        migrationBuilder.DropColumn(
            name: "status",
            schema: "open_end",
            table: "scheme_customer_sips"
        );

        migrationBuilder.CreateTable(
            name: "scheme_customer_sip_parameters",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                customer_sip_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                sip_parameter = table.Column<int>(type: "int", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                value = table.Column<string>(
                    type: "nvarchar(1000)",
                    maxLength: 1000,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_scheme_customer_sip_parameters", x => x.id);
                table.ForeignKey(
                    name: "fk_scheme_customer_sip_parameters_scheme_customer_sips_customer_sip_id",
                    column: x => x.customer_sip_id,
                    principalSchema: "open_end",
                    principalTable: "scheme_customer_sips",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "ix_scheme_customer_sip_parameters_customer_sip_id",
            schema: "open_end",
            table: "scheme_customer_sip_parameters",
            column: "customer_sip_id"
        );
    }
}
