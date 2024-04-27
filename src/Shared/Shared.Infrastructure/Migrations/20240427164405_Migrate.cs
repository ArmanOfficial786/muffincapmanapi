using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Migrate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "mutual_fund");

            migrationBuilder.CreateTable(
                name: "schemes",
                schema: "mutual_fund",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    scheme_name_eng = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    address_eng1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    address_eng2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    phone_number_eng = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    scheme_name_np = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    address_np1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    address_np2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    phone_number_np = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    to_date = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_schemes", x => x.id);
                    table.ForeignKey(
                        name: "fk_schemes_company_company_id",
                        column: x => x.company_id,
                        principalSchema: "security",
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "scheme_agents",
                schema: "mutual_fund",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    scheme_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    agent_id = table.Column<int>(type: "int", nullable: false),
                    from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    to_date = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_scheme_agents", x => x.id);
                    table.ForeignKey(
                        name: "fk_scheme_agents_agent_agent_id",
                        column: x => x.agent_id,
                        principalSchema: "security",
                        principalTable: "agents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_scheme_agents_company_company_id",
                        column: x => x.company_id,
                        principalSchema: "security",
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_scheme_agents_scheme_scheme_id",
                        column: x => x.scheme_id,
                        principalSchema: "mutual_fund",
                        principalTable: "schemes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "scheme_charges",
                schema: "mutual_fund",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    charge_type = table.Column<int>(type: "int", nullable: false),
                    calculation_mode = table.Column<int>(type: "int", nullable: false),
                    rate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    range_from = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    range_to = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    scheme_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    to_date = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_scheme_charges", x => x.id);
                    table.ForeignKey(
                        name: "fk_scheme_charges_schemes_scheme_id",
                        column: x => x.scheme_id,
                        principalSchema: "mutual_fund",
                        principalTable: "schemes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "scheme_customers",
                schema: "mutual_fund",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    agent_id = table.Column<int>(type: "int", nullable: false),
                    scheme_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    total_units = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    is_sip = table.Column<bool>(type: "bit", nullable: false),
                    is_derp = table.Column<bool>(type: "bit", nullable: false),
                    from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    to_date = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_scheme_customers", x => x.id);
                    table.ForeignKey(
                        name: "fk_scheme_customers_agent_agent_id",
                        column: x => x.agent_id,
                        principalSchema: "security",
                        principalTable: "agents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_scheme_customers_institutions_institution_id",
                        column: x => x.institution_id,
                        principalSchema: "common",
                        principalTable: "institutions",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_scheme_customers_persons_person_id",
                        column: x => x.person_id,
                        principalSchema: "common",
                        principalTable: "persons",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_scheme_customers_scheme_scheme_id",
                        column: x => x.scheme_id,
                        principalSchema: "mutual_fund",
                        principalTable: "schemes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "scheme_navs",
                schema: "mutual_fund",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nav_value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    nav_date = table.Column<DateOnly>(type: "date", nullable: false),
                    redemption_complete = table.Column<bool>(type: "bit", nullable: false),
                    allocation_complete = table.Column<bool>(type: "bit", nullable: false),
                    scheme_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    to_date = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_scheme_navs", x => x.id);
                    table.ForeignKey(
                        name: "fk_scheme_navs_schemes_scheme_id",
                        column: x => x.scheme_id,
                        principalSchema: "mutual_fund",
                        principalTable: "schemes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "scheme_parameters",
                schema: "mutual_fund",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    scheme_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    parameter_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    parameter_value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    to_date = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_scheme_parameters", x => x.id);
                    table.ForeignKey(
                        name: "fk_scheme_parameters_schemes_scheme_id",
                        column: x => x.scheme_id,
                        principalSchema: "mutual_fund",
                        principalTable: "schemes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "scheme_customer_units",
                schema: "mutual_fund",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    scheme_customer_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    units_purchased = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    available_units = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    purchase_date = table.Column<DateOnly>(type: "date", nullable: false),
                    purchase_amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_scheme_customer_units", x => x.id);
                    table.ForeignKey(
                        name: "fk_scheme_customer_units_scheme_customers_scheme_customer_id",
                        column: x => x.scheme_customer_id,
                        principalSchema: "mutual_fund",
                        principalTable: "scheme_customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_scheme_agents_agent_id",
                schema: "mutual_fund",
                table: "scheme_agents",
                column: "agent_id");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_agents_company_id",
                schema: "mutual_fund",
                table: "scheme_agents",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_agents_scheme_id",
                schema: "mutual_fund",
                table: "scheme_agents",
                column: "scheme_id");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_charges_scheme_id",
                schema: "mutual_fund",
                table: "scheme_charges",
                column: "scheme_id");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_customer_units_scheme_customer_id",
                schema: "mutual_fund",
                table: "scheme_customer_units",
                column: "scheme_customer_id");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_customers_agent_id",
                schema: "mutual_fund",
                table: "scheme_customers",
                column: "agent_id");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_customers_institution_id",
                schema: "mutual_fund",
                table: "scheme_customers",
                column: "institution_id");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_customers_person_id",
                schema: "mutual_fund",
                table: "scheme_customers",
                column: "person_id");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_customers_scheme_id",
                schema: "mutual_fund",
                table: "scheme_customers",
                column: "scheme_id");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_navs_scheme_id",
                schema: "mutual_fund",
                table: "scheme_navs",
                column: "scheme_id");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_parameters_scheme_id",
                schema: "mutual_fund",
                table: "scheme_parameters",
                column: "scheme_id");

            migrationBuilder.CreateIndex(
                name: "ix_schemes_company_id",
                schema: "mutual_fund",
                table: "schemes",
                column: "company_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "scheme_agents",
                schema: "mutual_fund");

            migrationBuilder.DropTable(
                name: "scheme_charges",
                schema: "mutual_fund");

            migrationBuilder.DropTable(
                name: "scheme_customer_units",
                schema: "mutual_fund");

            migrationBuilder.DropTable(
                name: "scheme_navs",
                schema: "mutual_fund");

            migrationBuilder.DropTable(
                name: "scheme_parameters",
                schema: "mutual_fund");

            migrationBuilder.DropTable(
                name: "scheme_customers",
                schema: "mutual_fund");

            migrationBuilder.DropTable(
                name: "schemes",
                schema: "mutual_fund");
        }
    }
}
