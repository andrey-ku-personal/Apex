using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apex.Portfolio.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class DeleteViewAndAddIndexRate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "index_currency_id",
                table: "bond",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "index_currency_rate",
                table: "bond",
                type: "numeric(9,4)",
                precision: 9,
                scale: 4,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_bond_index_currency_id",
                table: "bond",
                column: "index_currency_id");

            migrationBuilder.AddForeignKey(
                name: "fk_bond_metadata_index_currency_id",
                table: "bond",
                column: "index_currency_id",
                principalTable: "metadata",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql("""
                drop view if exists bond_view;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_bond_metadata_index_currency_id",
                table: "bond");

            migrationBuilder.DropIndex(
                name: "ix_bond_index_currency_id",
                table: "bond");

            migrationBuilder.DropColumn(
                name: "index_currency_id",
                table: "bond");

            migrationBuilder.DropColumn(
                name: "index_currency_rate",
                table: "bond");

            migrationBuilder.Sql("""
                create view bond_view as
                select fi.ticker,
                       fi.user_id,
                       fi.issuer_id,
                       i.sector_id,
                       i.risk_rating_id,
                       b.currency_id,
                       b.payment_frequency_id,
                       b.placement_date,
                       b.maturity_date,
                       b.payment_day,
                       b.par_price,
                       b.rate,
                       b.is_refinancing_linked
                from finance_instrument fi
                join bond b on b.ticker = fi.ticker
                join issuer i on i.id = fi.issuer_id and i.user_id = fi.user_id;
                """);
        }
    }
}
