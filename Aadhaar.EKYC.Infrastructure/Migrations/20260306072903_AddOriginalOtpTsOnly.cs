using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aadhaar.EKYC.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOriginalOtpTsOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ONLY KEEP THIS PART
            migrationBuilder.AddColumn<string>(
                name: "OriginalOtpTs",
                schema: "ekyc",
                table: "aadhar_otp_Request",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OriginalOtpTs",
                schema: "ekyc",
                table: "aadhar_otp_Request");

            migrationBuilder.AddColumn<int>(
                name: "VerificationAttempts",
                schema: "ekyc",
                table: "aadhar_otp_Request",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedAtUTC",
                schema: "ekyc",
                table: "aadhar_otp_Request",
                type: "timestamp with time zone",
                nullable: true);
        }
    }
}
