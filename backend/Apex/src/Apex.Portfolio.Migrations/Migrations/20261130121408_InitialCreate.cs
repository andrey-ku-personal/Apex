using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Apex.Portfolio.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FinancialMarket",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    RefinancingRate = table.Column<decimal>(type: "numeric(9,4)", precision: 9, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancialMarket", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InstrumentMetadata",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Type = table.Column<byte>(type: "smallint", nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstrumentMetadata", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Issuer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    SectorId = table.Column<int>(type: "int", nullable: true),
                    RatingId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Issuer", x => x.Id);
                    table.UniqueConstraint("AK_Issuer_Id_UserId", x => new { x.Id, x.UserId });
                    table.ForeignKey(
                        name: "FK_Issuer_InstrumentMetadata_RatingId",
                        column: x => x.RatingId,
                        principalTable: "InstrumentMetadata",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Issuer_InstrumentMetadata_SectorId",
                        column: x => x.SectorId,
                        principalTable: "InstrumentMetadata",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FinanceInstrument",
                columns: table => new
                {
                    Ticker = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    UserId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    IssuerId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinanceInstrument", x => x.Ticker);
                    table.ForeignKey(
                        name: "FK_FinanceInstrument_Issuer_IssuerId_UserId",
                        columns: x => new { x.IssuerId, x.UserId },
                        principalTable: "Issuer",
                        principalColumns: new[] { "Id", "UserId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Bond",
                columns: table => new
                {
                    Ticker = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CurrencyId = table.Column<int>(type: "int", nullable: false),
                    PaymentFrequencyId = table.Column<int>(type: "int", nullable: false),
                    PlacementDate = table.Column<DateOnly>(type: "date", nullable: false),
                    MaturityDate = table.Column<DateOnly>(type: "date", nullable: false),
                    PaymentDay = table.Column<int>(type: "int", nullable: false),
                    ParPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Rate = table.Column<decimal>(type: "numeric(9,4)", precision: 9, scale: 4, nullable: false),
                    IsRefinancingLinked = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bond", x => x.Ticker);
                    table.ForeignKey(
                        name: "FK_Bond_FinanceInstrument_Ticker",
                        column: x => x.Ticker,
                        principalTable: "FinanceInstrument",
                        principalColumn: "Ticker",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bond_InstrumentMetadata_CurrencyId",
                        column: x => x.CurrencyId,
                        principalTable: "InstrumentMetadata",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bond_InstrumentMetadata_PaymentFrequencyId",
                        column: x => x.PaymentFrequencyId,
                        principalTable: "InstrumentMetadata",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BondOperations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BondTicker = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    UserId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Count = table.Column<int>(type: "integer", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Commission = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BondOperations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BondOperations_Bond_BondTicker",
                        column: x => x.BondTicker,
                        principalTable: "Bond",
                        principalColumn: "Ticker",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bond_CurrencyId",
                table: "Bond",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Bond_PaymentFrequencyId",
                table: "Bond",
                column: "PaymentFrequencyId");

            migrationBuilder.CreateIndex(
                name: "IX_BondOperations_BondTicker",
                table: "BondOperations",
                column: "BondTicker");

            migrationBuilder.CreateIndex(
                name: "IX_BondOperations_UserId_BondTicker_Date",
                table: "BondOperations",
                columns: new[] { "UserId", "BondTicker", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_FinanceInstrument_IssuerId_UserId",
                table: "FinanceInstrument",
                columns: new[] { "IssuerId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_FinanceInstrument_UserId",
                table: "FinanceInstrument",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FinancialMarket_Name",
                table: "FinancialMarket",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentMetadata_Type_Name",
                table: "InstrumentMetadata",
                columns: new[] { "Type", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Issuer_RatingId",
                table: "Issuer",
                column: "RatingId");

            migrationBuilder.CreateIndex(
                name: "IX_Issuer_SectorId",
                table: "Issuer",
                column: "SectorId");

            migrationBuilder.CreateIndex(
                name: "IX_Issuer_UserId_Name",
                table: "Issuer",
                columns: new[] { "UserId", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BondOperations");

            migrationBuilder.DropTable(
                name: "FinancialMarket");

            migrationBuilder.DropTable(
                name: "Bond");

            migrationBuilder.DropTable(
                name: "FinanceInstrument");

            migrationBuilder.DropTable(
                name: "Issuer");

            migrationBuilder.DropTable(
                name: "InstrumentMetadata");
        }
    }
}
