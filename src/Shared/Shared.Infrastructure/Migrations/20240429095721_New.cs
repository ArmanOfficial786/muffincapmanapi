using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Shared.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class New : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "country_name",
                schema: "common",
                table: "countries",
                newName: "name");

            migrationBuilder.InsertData(
                schema: "common",
                table: "countries",
                columns: new[] { "id", "cd2", "cd3", "dial_code", "name" },
                values: new object[,]
                {
                    { 1, "AF", "AFG", "93", "Afghanistan" },
                    { 2, "AL", "ALB", "355", "Albania" },
                    { 3, "DZ", "DZA", "213", "Algeria" },
                    { 4, "AS", "ASM", "1-684", "American Samoa" },
                    { 5, "AD", "AND", "376", "Andorra" },
                    { 6, "AO", "AGO", "244", "Angola" },
                    { 7, "AI", "AIA", "1-264", "Anguilla" },
                    { 8, "AQ", "ATA", "672", "Antarctica" },
                    { 9, "AG", "ATG", "1-268", "Antigua and Barbuda" },
                    { 10, "AR", "ARG", "54", "Argentina" },
                    { 11, "AM", "ARM", "374", "Armenia" },
                    { 12, "AW", "ABW", "297", "Aruba" },
                    { 13, "AU", "AUS", "61", "Australia" },
                    { 14, "AT", "AUT", "43", "Austria" },
                    { 15, "AZ", "AZE", "994", "Azerbaijan" },
                    { 16, "BS", "BHS", "1-242", "Bahamas" },
                    { 17, "BH", "BHR", "973", "Bahrain" },
                    { 18, "BD", "BGD", "880", "Bangladesh" },
                    { 19, "BB", "BRB", "1-246", "Barbados" },
                    { 20, "BY", "BLR", "375", "Belarus" },
                    { 21, "BE", "BEL", "32", "Belgium" },
                    { 22, "BZ", "BLZ", "501", "Belize" },
                    { 23, "BJ", "BEN", "229", "Benin" },
                    { 24, "BM", "BMU", "1-441", "Bermuda" },
                    { 25, "BT", "BTN", "975", "Bhutan" },
                    { 26, "BO", "BOL", "591", "Bolivia" },
                    { 27, "BA", "BIH", "387", "Bosnia and Herzegovina" },
                    { 28, "BW", "BWA", "267", "Botswana" },
                    { 29, "BR", "BRA", "55", "Brazil" },
                    { 30, "IO", "IOT", "246", "British Indian Ocean Territory" },
                    { 31, "VG", "VGB", "1-284", "British Virgin Islands" },
                    { 32, "BN", "BRN", "673", "Brunei" },
                    { 33, "BG", "BGR", "359", "Bulgaria" },
                    { 34, "BF", "BFA", "226", "Burkina Faso" },
                    { 35, "BI", "BDI", "257", "Burundi" },
                    { 36, "KH", "KHM", "855", "Cambodia" },
                    { 37, "CM", "CMR", "237", "Cameroon" },
                    { 38, "CA", "CAN", "1", "Canada" },
                    { 39, "CV", "CPV", "238", "Cape Verde" },
                    { 40, "KY", "CYM", "1-345", "Cayman Islands" },
                    { 41, "CF", "CAF", "236", "Central African Republic" },
                    { 42, "TD", "TCD", "235", "Chad" },
                    { 43, "CL", "CHL", "56", "Chile" },
                    { 44, "CN", "CHN", "86", "China" },
                    { 45, "CX", "CXR", "61", "Christmas Island" },
                    { 46, "CC", "CCK", "61", "Cocos Islands" },
                    { 47, "CO", "COL", "57", "Colombia" },
                    { 48, "KM", "COM", "269", "Comoros" },
                    { 49, "CK", "COK", "682", "Cook Islands" },
                    { 50, "CR", "CRI", "506", "Costa Rica" },
                    { 51, "HR", "HRV", "385", "Croatia" },
                    { 52, "CU", "CUB", "53", "Cuba" },
                    { 53, "CW", "CUW", "599", "Curacao" },
                    { 54, "CY", "CYP", "357", "Cyprus" },
                    { 55, "CZ", "CZE", "420", "Czech Republic" },
                    { 56, "CD", "COD", "243", "Democratic Republic of the Congo" },
                    { 57, "DK", "DNK", "45", "Denmark" },
                    { 58, "DJ", "DJI", "253", "Djibouti" },
                    { 59, "DM", "DMA", "1-767", "Dominica" },
                    { 60, "DO", "DOM", "1-809, 1-829, 1-849", "Dominican Republic" },
                    { 61, "TL", "TLS", "670", "East Timor" },
                    { 62, "EC", "ECU", "593", "Ecuador" },
                    { 63, "EG", "EGY", "20", "Egypt" },
                    { 64, "SV", "SLV", "503", "El Salvador" },
                    { 65, "GQ", "GNQ", "240", "Equatorial Guinea" },
                    { 66, "ER", "ERI", "291", "Eritrea" },
                    { 67, "EE", "EST", "372", "Estonia" },
                    { 68, "ET", "ETH", "251", "Ethiopia" },
                    { 69, "FK", "FLK", "500", "Falkland Islands" },
                    { 70, "FO", "FRO", "298", "Faroe Islands" },
                    { 71, "FJ", "FJI", "679", "Fiji" },
                    { 72, "FI", "FIN", "358", "Finland" },
                    { 73, "FR", "FRA", "33", "France" },
                    { 74, "PF", "PYF", "689", "French Polynesia" },
                    { 75, "GA", "GAB", "241", "Gabon" },
                    { 76, "GM", "GMB", "220", "Gambia" },
                    { 77, "GE", "GEO", "995", "Georgia" },
                    { 78, "DE", "DEU", "49", "Germany" },
                    { 79, "GH", "GHA", "233", "Ghana" },
                    { 80, "GI", "GIB", "350", "Gibraltar" },
                    { 81, "GR", "GRC", "30", "Greece" },
                    { 82, "GL", "GRL", "299", "Greenland" },
                    { 83, "GD", "GRD", "1-473", "Grenada" },
                    { 84, "GU", "GUM", "1-671", "Guam" },
                    { 85, "GT", "GTM", "502", "Guatemala" },
                    { 86, "GG", "GGY", "44-1481", "Guernsey" },
                    { 87, "GN", "GIN", "224", "Guinea" },
                    { 88, "GW", "GNB", "245", "Guinea-Bissau" },
                    { 89, "GY", "GUY", "592", "Guyana" },
                    { 90, "HT", "HTI", "509", "Haiti" },
                    { 91, "HN", "HND", "504", "Honduras" },
                    { 92, "HK", "HKG", "852", "Hong Kong" },
                    { 93, "HU", "HUN", "36", "Hungary" },
                    { 94, "IS", "ISL", "354", "Iceland" },
                    { 95, "IN", "IND", "91", "India" },
                    { 96, "ID", "IDN", "62", "Indonesia" },
                    { 97, "IR", "IRN", "98", "Iran" },
                    { 98, "IQ", "IRQ", "964", "Iraq" },
                    { 99, "IE", "IRL", "353", "Ireland" },
                    { 100, "IM", "IMN", "44-1624", "Isle of Man" },
                    { 101, "IL", "ISR", "972", "Israel" },
                    { 102, "IT", "ITA", "39", "Italy" },
                    { 103, "CI", "CIV", "225", "Ivory Coast" },
                    { 104, "JM", "JAM", "1-876", "Jamaica" },
                    { 105, "JP", "JPN", "81", "Japan" },
                    { 106, "JE", "JEY", "44-1534", "Jersey" },
                    { 107, "JO", "JOR", "962", "Jordan" },
                    { 108, "KZ", "KAZ", "7", "Kazakhstan" },
                    { 109, "KE", "KEN", "254", "Kenya" },
                    { 110, "KI", "KIR", "686", "Kiribati" },
                    { 111, "XK", "XKX", "383", "Kosovo" },
                    { 112, "KW", "KWT", "965", "Kuwait" },
                    { 113, "KG", "KGZ", "996", "Kyrgyzstan" },
                    { 114, "LA", "LAO", "856", "Laos" },
                    { 115, "LV", "LVA", "371", "Latvia" },
                    { 116, "LB", "LBN", "961", "Lebanon" },
                    { 117, "LS", "LSO", "266", "Lesotho" },
                    { 118, "LR", "LBR", "231", "Liberia" },
                    { 119, "LY", "LBY", "218", "Libya" },
                    { 120, "LI", "LIE", "423", "Liechtenstein" },
                    { 121, "LT", "LTU", "370", "Lithuania" },
                    { 122, "LU", "LUX", "352", "Luxembourg" },
                    { 123, "MO", "MAC", "853", "Macau" },
                    { 124, "MK", "MKD", "389", "Macedonia" },
                    { 125, "MG", "MDG", "261", "Madagascar" },
                    { 126, "MW", "MWI", "265", "Malawi" },
                    { 127, "MY", "MYS", "60", "Malaysia" },
                    { 128, "MV", "MDV", "960", "Maldives" },
                    { 129, "ML", "MLI", "223", "Mali" },
                    { 130, "MT", "MLT", "356", "Malta" },
                    { 131, "MH", "MHL", "692", "Marshall Islands" },
                    { 132, "MR", "MRT", "222", "Mauritania" },
                    { 133, "MU", "MUS", "230", "Mauritius" },
                    { 134, "YT", "MYT", "262", "Mayotte" },
                    { 135, "MX", "MEX", "52", "Mexico" },
                    { 136, "FM", "FSM", "691", "Micronesia" },
                    { 137, "MD", "MDA", "373", "Moldova" },
                    { 138, "MC", "MCO", "377", "Monaco" },
                    { 139, "MN", "MNG", "976", "Mongolia" },
                    { 140, "ME", "MNE", "382", "Montenegro" },
                    { 141, "MS", "MSR", "1-664", "Montserrat" },
                    { 142, "MA", "MAR", "212", "Morocco" },
                    { 143, "MZ", "MOZ", "258", "Mozambique" },
                    { 144, "MM", "MMR", "95", "Myanmar" },
                    { 145, "NA", "NAM", "264", "Namibia" },
                    { 146, "NR", "NRU", "674", "Nauru" },
                    { 147, "NP", "NPL", "977", "Nepal" },
                    { 148, "NL", "NLD", "31", "Netherlands" },
                    { 149, "AN", "ANT", "599", "Netherlands Antilles" },
                    { 150, "NC", "NCL", "687", "New Caledonia" },
                    { 151, "NZ", "NZL", "64", "New Zealand" },
                    { 152, "NI", "NIC", "505", "Nicaragua" },
                    { 153, "NE", "NER", "227", "Niger" },
                    { 154, "NG", "NGA", "234", "Nigeria" },
                    { 155, "NU", "NIU", "683", "Niue" },
                    { 156, "KP", "PRK", "850", "North Korea" },
                    { 157, "MP", "MNP", "1-670", "Northern Mariana Islands" },
                    { 158, "NO", "NOR", "47", "Norway" },
                    { 159, "OM", "OMN", "968", "Oman" },
                    { 160, "PK", "PAK", "92", "Pakistan" },
                    { 161, "PW", "PLW", "680", "Palau" },
                    { 162, "PS", "PSE", "970", "Palestine" },
                    { 163, "PA", "PAN", "507", "Panama" },
                    { 164, "PG", "PNG", "675", "Papua New Guinea" },
                    { 165, "PY", "PRY", "595", "Paraguay" },
                    { 166, "PE", "PER", "51", "Peru" },
                    { 167, "PH", "PHL", "63", "Philippines" },
                    { 168, "PN", "PCN", "64", "Pitcairn" },
                    { 169, "PL", "POL", "48", "Poland" },
                    { 170, "PT", "PRT", "351", "Portugal" },
                    { 171, "PR", "PRI", "1-787, 1-939", "Puerto Rico" },
                    { 172, "QA", "QAT", "974", "Qatar" },
                    { 173, "CG", "COG", "242", "Republic of the Congo" },
                    { 174, "RE", "REU", "262", "Reunion" },
                    { 175, "RO", "ROU", "40", "Romania" },
                    { 176, "RU", "RUS", "7", "Russia" },
                    { 177, "RW", "RWA", "250", "Rwanda" },
                    { 178, "BL", "BLM", "590", "Saint Barthelemy" },
                    { 179, "SH", "SHN", "290", "Saint Helena" },
                    { 180, "KN", "KNA", "1-869", "Saint Kitts and Nevis" },
                    { 181, "LC", "LCA", "1-758", "Saint Lucia" },
                    { 182, "MF", "MAF", "590", "Saint Martin" },
                    { 183, "PM", "SPM", "508", "Saint Pierre and Miquelon" },
                    { 184, "VC", "VCT", "1-784", "Saint Vincent and the Grenadines" },
                    { 185, "WS", "WSM", "685", "Samoa" },
                    { 186, "SM", "SMR", "378", "San Marino" },
                    { 187, "ST", "STP", "239", "Sao Tome and Principe" },
                    { 188, "SA", "SAU", "966", "Saudi Arabia" },
                    { 189, "SN", "SEN", "221", "Senegal" },
                    { 190, "RS", "SRB", "381", "Serbia" },
                    { 191, "SC", "SYC", "248", "Seychelles" },
                    { 192, "SL", "SLE", "232", "Sierra Leone" },
                    { 193, "SG", "SGP", "65", "Singapore" },
                    { 194, "SX", "SXM", "1-721", "Sint Maarten" },
                    { 195, "SK", "SVK", "421", "Slovakia" },
                    { 196, "SI", "SVN", "386", "Slovenia" },
                    { 197, "SB", "SLB", "677", "Solomon Islands" },
                    { 198, "SO", "SOM", "252", "Somalia" },
                    { 199, "ZA", "ZAF", "27", "South Africa" },
                    { 200, "KR", "KOR", "82", "South Korea" },
                    { 201, "SS", "SSD", "211", "South Sudan" },
                    { 202, "ES", "ESP", "34", "Spain" },
                    { 203, "LK", "LKA", "94", "Sri Lanka" },
                    { 204, "SD", "SDN", "249", "Sudan" },
                    { 205, "SR", "SUR", "597", "Suriname" },
                    { 206, "SJ", "SJM", "47", "Svalbard and Jan Mayen" },
                    { 207, "SZ", "SWZ", "268", "Swaziland" },
                    { 208, "SE", "SWE", "46", "Sweden" },
                    { 209, "CH", "CHE", "41", "Switzerland" },
                    { 210, "SY", "SYR", "963", "Syria" },
                    { 211, "TW", "TWN", "886", "Taiwan" },
                    { 212, "TJ", "TJK", "992", "Tajikistan" },
                    { 213, "TZ", "TZA", "255", "Tanzania" },
                    { 214, "TH", "THA", "66", "Thailand" },
                    { 215, "TG", "TGO", "228", "Togo" },
                    { 216, "TK", "TKL", "690", "Tokelau" },
                    { 217, "TO", "TON", "676", "Tonga" },
                    { 218, "TT", "TTO", "1-868", "Trinidad and Tobago" },
                    { 219, "TN", "TUN", "216", "Tunisia" },
                    { 220, "TR", "TUR", "90", "Turkey" },
                    { 221, "TM", "TKM", "993", "Turkmenistan" },
                    { 222, "TC", "TCA", "1-649", "Turks and Caicos Islands" },
                    { 223, "TV", "TUV", "688", "Tuvalu" },
                    { 224, "VI", "VIR", "1-340", "U.S. Virgin Islands" },
                    { 225, "UG", "UGA", "256", "Uganda" },
                    { 226, "UA", "UKR", "380", "Ukraine" },
                    { 227, "AE", "ARE", "971", "United Arab Emirates" },
                    { 228, "GB", "GBR", "44", "United Kingdom" },
                    { 229, "US", "USA", "1", "United States" },
                    { 230, "UY", "URY", "598", "Uruguay" },
                    { 231, "UZ", "UZB", "998", "Uzbekistan" },
                    { 232, "VU", "VUT", "678", "Vanuatu" },
                    { 233, "VA", "VAT", "379", "Vatican" },
                    { 234, "VE", "VEN", "58", "Venezuela" },
                    { 235, "VN", "VNM", "84", "Vietnam" },
                    { 236, "WF", "WLF", "681", "Wallis and Futuna" },
                    { 237, "EH", "ESH", "212", "Western Sahara" },
                    { 238, "YE", "YEM", "967", "Yemen" },
                    { 239, "ZM", "ZMB", "260", "Zambia" },
                    { 240, "ZW", "ZWE", "263", "Zimbabwe" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                schema: "common",
                table: "countries",
                keyColumn: "id",
                keyValue: 240);

            migrationBuilder.RenameColumn(
                name: "name",
                schema: "common",
                table: "countries",
                newName: "country_name");
        }
    }
}
