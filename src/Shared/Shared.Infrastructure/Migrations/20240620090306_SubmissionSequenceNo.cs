using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SubmissionSequenceNo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_user_registrations_agent_agent_id",
                schema: "onboarding",
                table: "user_registrations");

            migrationBuilder.CreateSequence<int>(
                name: "SubmissionNoSeq",
                schema: "onboarding",
                startValue: 10000000L);

            migrationBuilder.AlterColumn<long>(
                name: "submission_no",
                schema: "onboarding",
                table: "user_registrations",
                type: "bigint",
                nullable: false,
                defaultValueSql: "NEXT VALUE FOR onboarding.SubmissionNoSeq",
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<Guid>(
                name: "agent_id",
                schema: "onboarding",
                table: "user_registrations",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "fk_user_registrations_agent_agent_id",
                schema: "onboarding",
                table: "user_registrations",
                column: "agent_id",
                principalSchema: "security",
                principalTable: "agents",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_user_registrations_agent_agent_id",
                schema: "onboarding",
                table: "user_registrations");

            migrationBuilder.DropSequence(
                name: "SubmissionNoSeq",
                schema: "onboarding");

            migrationBuilder.AlterColumn<long>(
                name: "submission_no",
                schema: "onboarding",
                table: "user_registrations",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldDefaultValueSql: "NEXT VALUE FOR onboarding.SubmissionNoSeq");

            migrationBuilder.AlterColumn<Guid>(
                name: "agent_id",
                schema: "onboarding",
                table: "user_registrations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "fk_user_registrations_agent_agent_id",
                schema: "onboarding",
                table: "user_registrations",
                column: "agent_id",
                principalSchema: "security",
                principalTable: "agents",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
