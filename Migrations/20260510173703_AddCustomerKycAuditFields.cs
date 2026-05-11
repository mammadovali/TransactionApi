using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransactionApi.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerKycAuditFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "KycRejectionReason",
                table: "Customers",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "KycReviewedAtUtc",
                table: "Customers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KycReviewedBy",
                table: "Customers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KycRejectionReason",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "KycReviewedAtUtc",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "KycReviewedBy",
                table: "Customers");
        }
    }
}
