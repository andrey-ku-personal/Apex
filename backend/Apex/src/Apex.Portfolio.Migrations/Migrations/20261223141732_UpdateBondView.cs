using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apex.Portfolio.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBondView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
            => migrationBuilder.Sql("""
                drop view if exists bond_view;                

                create view bond_view as
                select fi.ticker,
                       fi.user_id,
                       fi.issuer_id,
                       i.sector_id,
                       i.credit_rating_id,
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
            => migrationBuilder.Sql("""
                drop view if exists bond_view;

                create view bond_view as
                select fi.ticker,
                       fi.user_id,
                       fi.issuer_id,
                       i.sector_id,
                       i.rating_id,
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
