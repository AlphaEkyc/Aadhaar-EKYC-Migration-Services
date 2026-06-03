using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aadhaar.EKYC.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_Aadhaar_Biometric_Request : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "aadhaar_biometric_request",
                schema: "ekyc",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AadhaarNumber = table.Column<string>(type: "text", nullable: false),
                    BiometricType = table.Column<int>(type: "integer", nullable: false),
                    aadhaarIDType = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    TransactionId = table.Column<string>(type: "text", nullable: false),
                    RequestedAtUtC = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EncryptedPid = table.Column<string>(type: "text", nullable: false),
                    EncryptedSessionKey = table.Column<string>(type: "text", nullable: false),
                    Hmac = table.Column<string>(type: "text", nullable: false),
                    ErrorCode = table.Column<string>(type: "text", nullable: true),
                    ErrorMessage = table.Column<string>(type: "text", nullable: true),
                    Message = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_aadhaar_biometric_request", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "aadhaar_biometric_request",
                schema: "ekyc");
        }
    }
}
