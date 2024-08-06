using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class DP : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.CreateTable(
            name: "dps",
            schema: "common",
            columns: table => new
            {
                id = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_dps", x => x.id);
            });

        _ = migrationBuilder.InsertData(
            schema: "common",
            table: "dps",
            columns: new[] { "id", "name", "status" },
            values: new object[,]
            {
                { "13010100", "CIVIL CAPITAL MARKET", 2 },
                { "13010200", "NIBL ACE CAPITAL", 2 },
                { "13010400", "NABIL INVESTMENT BANKING", 2 },
                { "13010600", "NIBL ACE CAPITAL", 2 },
                { "13010700", "Laxmi Capital", 2 },
                { "13010800", "Everest Bank", 2 },
                { "13010900", "Siddhartha Capital", 2 },
                { "13011000", "NMB CAPITAL", 2 },
                { "13011100", "BANK OF KATHMANDU", 2 },
                { "13011200", "GLOBAL IME CAPITAL", 2 },
                { "13011300", "DIPSHIKHA DHITOPATRA KAROBAR", 2 },
                { "13011400", "TRISHAKTI SECURITIES", 2 },
                { "13011500", "NEPAL STOCK HOUSE", 2 },
                { "13011600", "SECURED SECURITIES", 2 },
                { "13011700", "CITIZENS BANK INTERNATIONAL", 2 },
                { "13011800", "ONLINE SECURITIES", 2 },
                { "13011900", "ARYATARA INVESTMENT & SECURITIES", 2 },
                { "13012000", "DAKSHINKALI INVESTMENT & SECURITIES", 2 },
                { "13012200", "GLOBAL IME BANK LTD.", 2 },
                { "13012300", "AGRAWAL SECURITIES", 2 },
                { "13012400", "SUNRISE CAPITAL", 2 },
                { "13012500", "Muktinath Capital Ltd.", 2 },
                { "13012600", "PRABHU CAPITAL", 2 },
                { "13012700", "SEWA SECURITIES", 2 },
                { "13012800", "PRIMO SECURITIES", 2 },
                { "13012900", "SHREE KRISHNA SECURITIES", 2 },
                { "13013000", "SOUTH ASIAN BULLS", 2 },
                { "13013100", "IMPERIAL SECURITIES", 2 },
                { "13013200", "ABC SECURITIES", 2 },
                { "13013300", "CREATIVE SECURITIES", 2 },
                { "13013400", "CRYSTAL KANCHANJUNGHA SECURITIES", 2 },
                { "13013500", "VISION SECURITIES", 2 },
                { "13013600", "MARKET SECURITIES EXCHANGE", 2 },
                { "13013700", "NIC ASIA BANK", 2 },
                { "13013800", "LINCH STOCK MARKET", 2 },
                { "13013900", "PRABHU BANK", 2 },
                { "13014000", "SRI HARI SECURITIES", 2 },
                { "13014100", "KRITI CAPITAL & INVESTMENTS", 2 },
                { "13014200", "SUMERU SECURITIES", 2 },
                { "13014300", "KOHINOOR INVESTMENT & SECURITIES", 2 },
                { "13014400", "SANI SECURITIES", 2 },
                { "13014500", "DEEVYAA SECURITIES & STOCK HOUSE", 2 },
                { "13014600", "SIPLA SECURITIES", 2 },
                { "13014700", "ASIAN SECURITIES", 2 },
                { "13014800", "PREMIER SECURITIES", 2 },
                { "13014900", "DYNAMIC MONEY MANAGERS SECURITIES", 2 },
                { "13015000", "BHRIKUTI STOCK BROKING", 2 },
                { "13015100", "NEPAL BANGLADESH BANK", 2 },
                { "13015200", "KUMARI BANK", 2 },
                { "13015300", "NEPAL SBI BANK", 2 },
                { "13015400", "KAILASH BIKAS BANK", 2 },
                { "13015500", "NEPAL DP", 2 },
                { "13015600", "ASHUTOSH BROKERAGE & SECURITIES", 2 },
                { "13015700", "NEPAL BANK", 2 },
                { "13015800", "SANIMA BANK", 2 },
                { "13015900", "NAASA SECURITIES", 2 },
                { "13016000", "CENTURY COMMERCIAL BANK", 2 },
                { "13016100", "MACHHAPUCHCHHRE BANK", 2 },
                { "13016200", "GUHESWORI MERCHANT BANKING", 2 },
                { "13016300", "KUMARI BANK", 2 },
                { "13016400", "NATIONAL MERCHANT BANKER", 2 },
                { "13016500", "RBB MERCHANT BANKING", 2 },
                { "13016600", "PROVIDENT MERCHANT BANKING", 2 },
                { "13016700", "MAHALAXMI BIKAS BANK", 2 },
                { "13016800", "UNITED FINANCE", 2 },
                { "13016900", "PRIME COMMERCIAL BANK", 2 },
                { "13017000", "OXFORD SECURITIES", 2 },
                { "13017100", "TRISHUL SECURITIES", 2 },
                { "13017200", "AGRICULTURAL DEVELOPMENT BANK", 2 },
                { "13017300", "MEGA CAPITAL MARKETS", 2 },
                { "13017400", "ICFC FINANCE", 2 },
                { "13017500", "Asian Capital Limited", 2 },
                { "13017600", "GARIMA CAPITAL LIMITED", 2 },
                { "13017700", "HIMALAYAN CAPITAL", 2 },
                { "13017800", "SUNDHARA SECURITIES LIMITED", 2 },
                { "13017900", "Jyoti Bikas Bank Limited", 2 },
                { "13018100", "Sampanna Capital & Advisory Nepal Limited", 2 },
                { "13018400", "SHANGRILA DEVELOPMENT BANK LIMITED", 2 },
                { "13018500", "Shine Resunga Development Bank Ltd.", 2 }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.DropTable(
            name: "dps",
            schema: "common");
    }
}
