using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apex.Portfolio.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMetadataTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_issuer_metadata_rating_id",
                table: "issuer");

            migrationBuilder.DropColumn(
                name: "data",
                table: "metadata");

            migrationBuilder.RenameColumn(
                name: "rating_id",
                table: "issuer",
                newName: "trust_rating_id");

            migrationBuilder.RenameIndex(
                name: "ix_issuer_rating_id",
                table: "issuer",
                newName: "ix_issuer_trust_rating_id");

            migrationBuilder.AddColumn<int>(
                name: "credit_rating_id",
                table: "issuer",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "legal_form_id",
                table: "issuer",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "sub_sector_id",
                table: "issuer",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_issuer_credit_rating_id",
                table: "issuer",
                column: "credit_rating_id");

            migrationBuilder.CreateIndex(
                name: "ix_issuer_legal_form_id",
                table: "issuer",
                column: "legal_form_id");

            migrationBuilder.CreateIndex(
                name: "ix_issuer_sub_sector_id",
                table: "issuer",
                column: "sub_sector_id");

            migrationBuilder.AddForeignKey(
                name: "fk_issuer_metadata_credit_rating_id",
                table: "issuer",
                column: "credit_rating_id",
                principalTable: "metadata",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_issuer_metadata_legal_form_id",
                table: "issuer",
                column: "legal_form_id",
                principalTable: "metadata",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_issuer_metadata_sub_sector_id",
                table: "issuer",
                column: "sub_sector_id",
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_issuer_metadata_credit_rating_id",
                table: "issuer");

            migrationBuilder.DropForeignKey(
                name: "fk_issuer_metadata_legal_form_id",
                table: "issuer");

            migrationBuilder.DropForeignKey(
                name: "fk_issuer_metadata_sub_sector_id",
                table: "issuer");

            migrationBuilder.DropForeignKey(
                name: "fk_issuer_metadata_trust_rating_id",
                table: "issuer");

            migrationBuilder.DropIndex(
                name: "ix_issuer_credit_rating_id",
                table: "issuer");

            migrationBuilder.DropIndex(
                name: "ix_issuer_legal_form_id",
                table: "issuer");

            migrationBuilder.DropIndex(
                name: "ix_issuer_sub_sector_id",
                table: "issuer");

            migrationBuilder.DropColumn(
                name: "credit_rating_id",
                table: "issuer");

            migrationBuilder.DropColumn(
                name: "legal_form_id",
                table: "issuer");

            migrationBuilder.DropColumn(
                name: "sub_sector_id",
                table: "issuer");

            migrationBuilder.RenameColumn(
                name: "trust_rating_id",
                table: "issuer",
                newName: "rating_id");

            migrationBuilder.RenameIndex(
                name: "ix_issuer_trust_rating_id",
                table: "issuer",
                newName: "ix_issuer_rating_id");

            migrationBuilder.AddColumn<string>(
                name: "data",
                table: "metadata",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "fk_issuer_metadata_rating_id",
                table: "issuer",
                column: "rating_id",
                principalTable: "metadata",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
