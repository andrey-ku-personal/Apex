using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apex.Portfolio.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class CompositeFinanceInstrumentKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_bond_finance_instrument_ticker",
                table: "bond");

            migrationBuilder.DropForeignKey(
                name: "fk_bond_coupons_bond_bond_ticker",
                table: "bond_coupons");

            migrationBuilder.DropForeignKey(
                name: "fk_bond_operations_bond_bond_ticker",
                table: "bond_operations");

            migrationBuilder.DropPrimaryKey(
                name: "pk_finance_instrument",
                table: "finance_instrument");

            migrationBuilder.DropIndex(
                name: "ix_bond_operations_bond_ticker",
                table: "bond_operations");

            migrationBuilder.DropIndex(
                name: "ix_bond_coupons_bond_ticker",
                table: "bond_coupons");

            migrationBuilder.DropPrimaryKey(
                name: "pk_finance_instrument",
                table: "bond");

            migrationBuilder.AddColumn<string>(
                name: "user_id",
                table: "bond",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.Sql("""
                update bond b
                set user_id = fi.user_id
                from finance_instrument fi
                where b.ticker = fi.ticker
                """);

            migrationBuilder.AlterColumn<string>(
                name: "user_id",
                table: "bond",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "pk_finance_instrument",
                table: "finance_instrument",
                columns: new[] { "user_id", "ticker" });

            migrationBuilder.AddPrimaryKey(
                name: "pk_finance_instrument",
                table: "bond",
                columns: new[] { "user_id", "ticker" });

            migrationBuilder.CreateIndex(
                name: "ix_finance_instrument_user_id",
                table: "bond",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "fk_bond_finance_instrument_user_id_ticker",
                table: "bond",
                columns: new[] { "user_id", "ticker" },
                principalTable: "finance_instrument",
                principalColumns: new[] { "user_id", "ticker" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_bond_coupons_bond_user_id_bond_ticker",
                table: "bond_coupons",
                columns: new[] { "user_id", "bond_ticker" },
                principalTable: "bond",
                principalColumns: new[] { "user_id", "ticker" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bond_operations_bond_user_id_bond_ticker",
                table: "bond_operations",
                columns: new[] { "user_id", "bond_ticker" },
                principalTable: "bond",
                principalColumns: new[] { "user_id", "ticker" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_bond_finance_instrument_user_id_ticker",
                table: "bond");

            migrationBuilder.DropForeignKey(
                name: "fk_bond_coupons_bond_user_id_bond_ticker",
                table: "bond_coupons");

            migrationBuilder.DropForeignKey(
                name: "fk_bond_operations_bond_user_id_bond_ticker",
                table: "bond_operations");

            migrationBuilder.DropPrimaryKey(
                name: "pk_finance_instrument",
                table: "finance_instrument");

            migrationBuilder.DropPrimaryKey(
                name: "pk_finance_instrument",
                table: "bond");

            migrationBuilder.DropIndex(
                name: "ix_finance_instrument_user_id",
                table: "bond");

            migrationBuilder.DropColumn(
                name: "user_id",
                table: "bond");

            migrationBuilder.AddPrimaryKey(
                name: "pk_finance_instrument",
                table: "finance_instrument",
                column: "ticker");

            migrationBuilder.AddPrimaryKey(
                name: "pk_finance_instrument",
                table: "bond",
                column: "ticker");

            migrationBuilder.CreateIndex(
                name: "ix_bond_operations_bond_ticker",
                table: "bond_operations",
                column: "bond_ticker");

            migrationBuilder.CreateIndex(
                name: "ix_bond_coupons_bond_ticker",
                table: "bond_coupons",
                column: "bond_ticker");

            migrationBuilder.AddForeignKey(
                name: "fk_bond_finance_instrument_ticker",
                table: "bond",
                column: "ticker",
                principalTable: "finance_instrument",
                principalColumn: "ticker",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_bond_coupons_bond_bond_ticker",
                table: "bond_coupons",
                column: "bond_ticker",
                principalTable: "bond",
                principalColumn: "ticker",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bond_operations_bond_bond_ticker",
                table: "bond_operations",
                column: "bond_ticker",
                principalTable: "bond",
                principalColumn: "ticker",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
