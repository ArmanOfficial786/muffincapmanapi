using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class SubmissionSequence : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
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
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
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
    }
}
