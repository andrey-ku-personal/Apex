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
                name: "financial_market",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    refinancing_rate = table.Column<decimal>(type: "numeric(9,4)", precision: 9, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_financial_market", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "instrument_metadata",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    type = table.Column<byte>(type: "smallint", nullable: false),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_instrument_metadata", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "issuer",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    sector_id = table.Column<int>(type: "int", nullable: true),
                    rating_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_issuer", x => x.id);
                    table.UniqueConstraint("ak_issuer_id_user_id", x => new { x.id, x.user_id });
                    table.ForeignKey(
                        name: "fk_issuer_instrument_metadata_rating_id",
                        column: x => x.rating_id,
                        principalTable: "instrument_metadata",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_issuer_instrument_metadata_sector_id",
                        column: x => x.sector_id,
                        principalTable: "instrument_metadata",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "finance_instrument",
                columns: table => new
                {
                    ticker = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    issuer_id = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_finance_instrument", x => x.ticker);
                    table.ForeignKey(
                        name: "fk_finance_instrument_issuer_issuer_id_user_id",
                        columns: x => new { x.issuer_id, x.user_id },
                        principalTable: "issuer",
                        principalColumns: new[] { "id", "user_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "bond",
                columns: table => new
                {
                    ticker = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    currency_id = table.Column<int>(type: "int", nullable: false),
                    payment_frequency_id = table.Column<int>(type: "int", nullable: false),
                    placement_date = table.Column<DateOnly>(type: "date", nullable: false),
                    maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    payment_day = table.Column<int>(type: "int", nullable: false),
                    par_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    rate = table.Column<decimal>(type: "numeric(9,4)", precision: 9, scale: 4, nullable: false),
                    is_refinancing_linked = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bond", x => x.ticker);
                    table.ForeignKey(
                        name: "fk_bond_finance_instrument_ticker",
                        column: x => x.ticker,
                        principalTable: "finance_instrument",
                        principalColumn: "ticker",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_bond_instrument_metadata_currency_id",
                        column: x => x.currency_id,
                        principalTable: "instrument_metadata",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bond_instrument_metadata_payment_frequency_id",
                        column: x => x.payment_frequency_id,
                        principalTable: "instrument_metadata",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "bond_operations",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    bond_ticker = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false),
                    date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    count = table.Column<int>(type: "integer", nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    commission = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bond_operations", x => x.id);
                    table.ForeignKey(
                        name: "fk_bond_operations_bond_bond_ticker",
                        column: x => x.bond_ticker,
                        principalTable: "bond",
                        principalColumn: "ticker",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_bond_currency_id",
                table: "bond",
                column: "currency_id");

            migrationBuilder.CreateIndex(
                name: "ix_bond_payment_frequency_id",
                table: "bond",
                column: "payment_frequency_id");

            migrationBuilder.CreateIndex(
                name: "ix_bond_operations_bond_ticker",
                table: "bond_operations",
                column: "bond_ticker");

            migrationBuilder.CreateIndex(
                name: "ix_bond_operations_user_id_bond_ticker_date",
                table: "bond_operations",
                columns: new[] { "user_id", "bond_ticker", "date" });

            migrationBuilder.CreateIndex(
                name: "ix_finance_instrument_issuer_id_user_id",
                table: "finance_instrument",
                columns: new[] { "issuer_id", "user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_finance_instrument_user_id",
                table: "finance_instrument",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_financial_market_name",
                table: "financial_market",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_instrument_metadata_type_name",
                table: "instrument_metadata",
                columns: new[] { "type", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_issuer_rating_id",
                table: "issuer",
                column: "rating_id");

            migrationBuilder.CreateIndex(
                name: "ix_issuer_sector_id",
                table: "issuer",
                column: "sector_id");

            migrationBuilder.CreateIndex(
                name: "ix_issuer_user_id_name",
                table: "issuer",
                columns: new[] { "user_id", "name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bond_operations");

            migrationBuilder.DropTable(
                name: "financial_market");

            migrationBuilder.DropTable(
                name: "bond");

            migrationBuilder.DropTable(
                name: "finance_instrument");

            migrationBuilder.DropTable(
                name: "issuer");

            migrationBuilder.DropTable(
                name: "instrument_metadata");
        }
    }
}
