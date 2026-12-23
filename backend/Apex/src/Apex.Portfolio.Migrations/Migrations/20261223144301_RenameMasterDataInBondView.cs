using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apex.Portfolio.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class RenameMasterDataInBondView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_issuer_metadata_credit_rating_id",
                table: "issuer");

            migrationBuilder.DropForeignKey(
                name: "fk_issuer_metadata_trust_rating_id",
                table: "issuer");

            migrationBuilder.RenameColumn(
                name: "trust_rating_id",
                table: "issuer",
                newName: "trust_level_id");

            migrationBuilder.RenameColumn(
                name: "credit_rating_id",
                table: "issuer",
                newName: "risk_rating_id");

            migrationBuilder.RenameIndex(
                name: "ix_issuer_trust_rating_id",
                table: "issuer",
                newName: "ix_issuer_trust_level_id");

            migrationBuilder.RenameIndex(
                name: "ix_issuer_credit_rating_id",
                table: "issuer",
                newName: "ix_issuer_risk_rating_id");

            migrationBuilder.AddForeignKey(
                name: "fk_issuer_metadata_risk_rating_id",
                table: "issuer",
                column: "risk_rating_id",
                principalTable: "metadata",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_issuer_metadata_trust_level_id",
                table: "issuer",
                column: "trust_level_id",
                principalTable: "metadata",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql("""
                drop view if exists bond_view;                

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_issuer_metadata_risk_rating_id",
                table: "issuer");

            migrationBuilder.DropForeignKey(
                name: "fk_issuer_metadata_trust_level_id",
                table: "issuer");

            migrationBuilder.RenameColumn(
                name: "trust_level_id",
                table: "issuer",
                newName: "trust_rating_id");

            migrationBuilder.RenameColumn(
                name: "risk_rating_id",
                table: "issuer",
                newName: "credit_rating_id");

            migrationBuilder.RenameIndex(
                name: "ix_issuer_trust_level_id",
                table: "issuer",
                newName: "ix_issuer_trust_rating_id");

            migrationBuilder.RenameIndex(
                name: "ix_issuer_risk_rating_id",
                table: "issuer",
                newName: "ix_issuer_credit_rating_id");

            migrationBuilder.AddForeignKey(
                name: "fk_issuer_metadata_credit_rating_id",
                table: "issuer",
                column: "credit_rating_id",
                principalTable: "metadata",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_issuer_metadata_trust_rating_id",
                table: "issuer",
                column: "trust_rating_id",
                principalTable: "metadata",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql("""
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
        }
    }
}
