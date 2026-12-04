using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace dotnet_Eticaret.Migrations
{
    /// <inheritdoc />
    public partial class Update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClassName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SellerId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CouponTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CouponTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Files",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OriginalName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Extension = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiskPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WebRoute = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Files", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrderStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentMethods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentMethods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    IsEmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    EmailConfirmationToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailConfirmationTokenExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PasswordResetToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PasswordResetTokenExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HasReceivedWelcomeEmail = table.Column<bool>(type: "bit", nullable: false),
                    Wallet = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Coupons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: true),
                    Reuse = table.Column<bool>(type: "bit", nullable: false),
                    MinimumOrderAmount = table.Column<int>(type: "int", nullable: true),
                    DiscountType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiscountValue = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsCombinable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coupons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Coupons_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PaymentMethodId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OrderStatuId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_OrderStatus_OrderStatuId",
                        column: x => x.OrderStatuId,
                        principalTable: "OrderStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_PaymentMethods_PaymentMethodId",
                        column: x => x.PaymentMethodId,
                        principalTable: "PaymentMethods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsHome = table.Column<bool>(type: "bit", nullable: false),
                    IsOpportunity = table.Column<bool>(type: "bit", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SellerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Products_Users_SellerId",
                        column: x => x.SellerId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CouponRules",
                columns: table => new
                {
                    CouponId = table.Column<int>(type: "int", nullable: false),
                    CouponTypeId = table.Column<int>(type: "int", nullable: false),
                    TargetId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CouponRules", x => new { x.CouponId, x.CouponTypeId, x.TargetId });
                    table.ForeignKey(
                        name: "FK_CouponRules_CouponTypes_CouponTypeId",
                        column: x => x.CouponTypeId,
                        principalTable: "CouponTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CouponRules_Coupons_CouponId",
                        column: x => x.CouponId,
                        principalTable: "Coupons",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CouponUsages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CouponId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CouponUsages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CouponUsages_Coupons_CouponId",
                        column: x => x.CouponId,
                        principalTable: "Coupons",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CouponUsages_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CouponUsages_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OrderStatuHistories",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    OrderStatuId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderStatuHistories", x => new { x.OrderId, x.OrderStatuId });
                    table.ForeignKey(
                        name: "FK_OrderStatuHistories_OrderStatus_OrderStatuId",
                        column: x => x.OrderStatuId,
                        principalTable: "OrderStatus",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OrderStatuHistories_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WalletTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalletTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WalletTransactions_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WalletTransactions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => new { x.UserId, x.ProductId });
                    table.ForeignKey(
                        name: "FK_Carts_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Carts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => new { x.UserId, x.ProductId });
                    table.ForeignKey(
                        name: "FK_Favorites_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favorites_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductPrice = table.Column<double>(type: "float", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => new { x.OrderId, x.ProductId });
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProductFiles",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    FileId = table.Column<int>(type: "int", nullable: false),
                    IsCover = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductFiles", x => new { x.ProductId, x.FileId });
                    table.ForeignKey(
                        name: "FK_ProductFiles_Files_FileId",
                        column: x => x.FileId,
                        principalTable: "Files",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductFiles_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "ClassName", "Name", "SellerId", "Url" },
                values: new object[,]
                {
                    { 1, null, "Elektronik", null, "elektronik" },
                    { 2, null, "Giyim & Moda", null, "giyim-moda" },
                    { 3, null, "Spor & Outdoor", null, "spor-outdoor" },
                    { 4, null, "Ev & Yaşam", null, "ev-yasam" },
                    { 5, null, "Kozmetik & Kişisel Bakım", null, "kozmetik-kisisel-bakim" },
                    { 6, "red", "Günün Fırsatları 🔥", null, "gunun-firsatlari" }
                });

            migrationBuilder.InsertData(
                table: "CouponTypes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Kategori" },
                    { 2, "Satıcı" },
                    { 3, "Kullanıcı" },
                    { 4, "Ürün" }
                });

            migrationBuilder.InsertData(
                table: "OrderStatus",
                columns: new[] { "Id", "Image", "Name" },
                values: new object[,]
                {
                    { 1, "<svg width=\"20\" height=\"20\" viewBox=\"0 0 24 24\"\r\n    fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\"\r\n    stroke-linecap=\"round\" stroke-linejoin=\"round\">\r\n    <rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\"/>\r\n    <path d=\"m9 12 2 2 4-4\"/>\r\n</svg>", "Sipariş Alındı" },
                    { 2, "<svg width=\"20\" height=\"20\" viewBox=\"0 0 24 24\"\r\n    fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\"\r\n    stroke-linecap=\"round\" stroke-linejoin=\"round\">\r\n    <path d=\"M21 8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16Z\"/>\r\n    <path d=\"m3.3 7 8.7 5 8.7-5\"/>\r\n    <path d=\"M12 22V12\"/>\r\n</svg>", "Hazırlanıyor" },
                    { 3, "<svg width=\"20\" height=\"20\" viewBox=\"0 0 24 24\"\r\n    fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\"\r\n    stroke-linecap=\"round\" stroke-linejoin=\"round\">\r\n    <path d=\"M10 17h4V5H2v12h3\"/>\r\n    <path d=\"M14 9h4l4 4v4h-3\"/>\r\n    <circle cx=\"7.5\" cy=\"17.5\" r=\"2.5\"/>\r\n    <circle cx=\"16.5\" cy=\"17.5\" r=\"2.5\"/>\r\n</svg>", "Kargoya Hazır" },
                    { 4, "<svg width=\"20\" height=\"20\" viewBox=\"0 0 24 24\"\r\n    fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\"\r\n    stroke-linecap=\"round\" stroke-linejoin=\"round\">\r\n    <path d=\"M10 17h4V5H2v12h3\"/>\r\n    <path d=\"M14 9h4l4 4v4h-3\"/>\r\n    <circle cx=\"7.5\" cy=\"17.5\" r=\"2.5\"/>\r\n    <circle cx=\"16.5\" cy=\"17.5\" r=\"2.5\"/>\r\n</svg>", "Kargo Alındı" },
                    { 5, "<svg width=\"20\" height=\"20\" viewBox=\"0 0 24 24\"\r\n    fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\"\r\n    stroke-linecap=\"round\" stroke-linejoin=\"round\">\r\n    <circle cx=\"12\" cy=\"12\" r=\"10\"/>\r\n    <path d=\"m8 12 3 3 5-6\"/>\r\n</svg>", "Teslim Edildi" },
                    { 6, "<svg width=\"20\" height=\"20\" viewBox=\"0 0 24 24\"\r\n    fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\"\r\n    stroke-linecap=\"round\" stroke-linejoin=\"round\">\r\n    <circle cx=\"12\" cy=\"12\" r=\"10\"/>\r\n    <path d=\"m15 9-6 6\"/>\r\n    <path d=\"m9 9 6 6\"/>\r\n</svg>", "İptal Edildi" }
                });

            migrationBuilder.InsertData(
                table: "PaymentMethods",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Kredi/Banka Kartı" },
                    { 2, "Kapıda Ödeme" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Seller" },
                    { 3, "Customer" },
                    { 4, "Courier" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "EmailConfirmationToken", "EmailConfirmationTokenExpiresAt", "HasReceivedWelcomeEmail", "IsDeleted", "IsEmailConfirmed", "Name", "Password", "PasswordResetToken", "PasswordResetTokenExpiresAt", "Wallet" },
                values: new object[,]
                {
                    { 1, "admin@admin.com", null, null, true, false, true, "admin", "C73732CFC62237DEC1AE678A6600316600F581149356F6E1FD515B37E8FA1437", null, null, 50000m },
                    { 2, "seller1@seller1.com", null, null, true, false, true, "seller1", "29E29D4BBF0741F9BC368BF5DF07DFB9EEE63EA36271D42013E02B61196FB8BD", null, null, 50000m },
                    { 3, "seller2@seller2.com", null, null, true, false, true, "seller2", "FAA48F6EB524A11EBBAB52A9DA43CC9FEDF3DA15376FE47A5A3A5CDC98AC2E44", null, null, 50000m },
                    { 4, "customer1@customer1.com", null, null, true, false, true, "customer1", "DEA26157FA355301663174EAC368538CFF8939F36681D6712DEDBA439AB98B70", null, null, 50000m },
                    { 5, "customer2@custmer2.com", null, null, true, false, true, "customer2", "C8C7CB5B9E8F7A1B3D1D02602ADA62327132391DBE0E8EE07913CD550EEA1F3B", null, null, 50000m },
                    { 6, "courier1@courier1.com", null, null, true, false, true, "courier1", "2820D4D7BEDBE1A22EAA31D5ED51496C6E82FBAF8338ADD61C3E7A6A28C0E9A0", null, null, 50000m }
                });

            migrationBuilder.InsertData(
                table: "Coupons",
                columns: new[] { "Id", "Code", "CreatedAt", "DiscountType", "DiscountValue", "EndDate", "IsActive", "IsCombinable", "IsDeleted", "MinimumOrderAmount", "Name", "Quantity", "Reuse", "StartDate", "UserId" },
                values: new object[,]
                {
                    { 1, "HERKESE10", new DateTime(2026, 11, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Percentage", 10, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 0, "Hoşgeldin %10 İndirimi", null, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 2, "SEPET100", new DateTime(2026, 11, 2, 11, 0, 0, 0, DateTimeKind.Utc), "Fixed", 100, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, false, false, 500, "500 TL Üzeri 100 TL İndirim", 500, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 3, "ELEKTRONIK15", new DateTime(2026, 11, 3, 12, 0, 0, 0, DateTimeKind.Utc), "Percentage", 15, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 0, "Elektronik Ürünlerinde %15 Fırsatı", 200, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 4, "SELLER1OZEL", new DateTime(2026, 11, 4, 13, 0, 0, 0, DateTimeKind.Utc), "Fixed", 150, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, false, false, 300, "Seller1 Mağazasına Özel 150 TL İndirim", 100, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 5, "KULAKLIK50", new DateTime(2026, 11, 5, 14, 0, 0, 0, DateTimeKind.Utc), "Fixed", 50, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 0, "Kablosuz Kulaklıkta Net 50 TL İndirim", 50, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 6, "CUSTOMER1OZEL", new DateTime(2026, 11, 6, 15, 0, 0, 0, DateTimeKind.Utc), "Percentage", 20, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 250, "Customer1'e Özel VIP %20 İndirim", 1, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 7, "CUSTOMER2OZEL", new DateTime(2026, 11, 7, 16, 0, 0, 0, DateTimeKind.Utc), "Fixed", 200, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, false, false, 500, "Customer2'ye Özel 200 TL Hediye", 1, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 8, "KULLANILDI75", new DateTime(2026, 11, 8, 17, 0, 0, 0, DateTimeKind.Utc), "Fixed", 75, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, false, false, 150, "Tek Seferlik 75 TL Alışveriş Kuponu", 100, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 9, "SADAKAT5", new DateTime(2026, 11, 9, 18, 0, 0, 0, DateTimeKind.Utc), "Percentage", 5, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 0, "Sürekli Geçerli %5 Sadakat İndirimi", null, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 10, "GECMIS50", new DateTime(2026, 10, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Fixed", 50, new DateTime(2026, 10, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 0, "Ekim Ayı Geçmiş Kampanya", 500, true, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 11, "YILBASI2027", new DateTime(2026, 11, 10, 10, 0, 0, 0, DateTimeKind.Utc), "Percentage", 30, new DateTime(2027, 1, 5, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 1000, "Yılbaşı 2027 Erken Kuponu", 100, false, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 12, "TUKENDI100", new DateTime(2026, 11, 11, 11, 0, 0, 0, DateTimeKind.Utc), "Fixed", 100, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 200, "Sınırlı Kontenjan Kuponu (Tükendi)", 0, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 13, "PASIFKOD", new DateTime(2026, 11, 12, 12, 0, 0, 0, DateTimeKind.Utc), "Percentage", 50, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), false, true, false, 0, "İptal Edilen / Pasif Kampanya", 10, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 14, "SUPERKOMBO", new DateTime(2026, 11, 13, 13, 0, 0, 0, DateTimeKind.Utc), "Percentage", 25, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 1000, "Seller1 Elektronik Ürünlerinde %25 İndirim", 50, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 15, "BIRLIKTE50", new DateTime(2026, 11, 14, 9, 0, 0, 0, DateTimeKind.Utc), "Fixed", 50, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 250, "Birleşebilir Sepet 50 TL", 500, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 16, "TEKSEPET75", new DateTime(2026, 11, 14, 10, 0, 0, 0, DateTimeKind.Utc), "Fixed", 75, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, false, false, 300, "Birleşemez Sepet 75 TL", 100, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 17, "EKATEGORI100", new DateTime(2026, 11, 15, 9, 0, 0, 0, DateTimeKind.Utc), "Fixed", 100, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 500, "Elektronik 100 TL Ek İndirim", 300, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 18, "ELEKTRONIK60", new DateTime(2026, 11, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Fixed", 60, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, false, false, 0, "Elektronik 60 TL Tekli İndirim", 100, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 19, "SATICIEK5", new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Utc), "Percentage", 5, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 200, "Seller1 Yüzde 5 Ek İndirim", null, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 20, "SATICITEK90", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), "Fixed", 90, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, false, false, 250, "Seller1 90 TL Tekli İndirim", 100, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 21, "URUNEK10", new DateTime(2026, 11, 17, 9, 0, 0, 0, DateTimeKind.Utc), "Percentage", 10, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 0, "Kulaklık Yüzde 10 Ek İndirim", null, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 22, "URUNTEK200", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Utc), "Fixed", 200, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, false, false, 0, "Kulaklık 200 TL Tekli İndirim", 100, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 23, "VIPBIRLES50", new DateTime(2026, 11, 18, 9, 0, 0, 0, DateTimeKind.Utc), "Fixed", 50, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 100, "Customer1 50 TL Ek Kupon", 50, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 24, "VIPTEK100", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), "Fixed", 100, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, false, false, 100, "Customer1 100 TL Tekli Kupon", 50, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 25, "SURESIZ3", new DateTime(2026, 11, 19, 9, 0, 0, 0, DateTimeKind.Utc), "Percentage", 3, null, true, true, false, null, "Süresiz Yüzde 3 Ek İndirim", null, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 26, "SINIRTEST2000", new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), "Fixed", 2000, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 100, "Sepet Tutarını Aşan 2000 TL İndirim", 50, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 27, "TAM100", new DateTime(2026, 11, 20, 9, 0, 0, 0, DateTimeKind.Utc), "Percentage", 100, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, false, false, 0, "Yüzde 100 Tekli İndirim", 20, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 28, "ESIK1000", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), "Fixed", 100, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 1000, "1000 TL Alt Limit Ek Kupon", 15, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 29, "PASIFEK20", new DateTime(2026, 11, 21, 9, 0, 0, 0, DateTimeKind.Utc), "Percentage", 20, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), false, true, false, 0, "Pasif Birleşebilir Kampanya", 10, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 30, "SILINMIS75", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), "Fixed", 75, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, true, 150, "Silinmiş Birleşebilir Kampanya", 10, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 31, "TEKKOMBO15", new DateTime(2026, 11, 22, 9, 0, 0, 0, DateTimeKind.Utc), "Percentage", 15, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, false, false, 150, "Seller1 Elektronik Tekli Kampanya", 100, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 32, "VIPKATEGORI15", new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Utc), "Percentage", 15, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 400, "Customer1 Elektronik Ek İndirimi", 100, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 33, "VIPURUN75", new DateTime(2026, 11, 23, 9, 0, 0, 0, DateTimeKind.Utc), "Fixed", 75, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, false, false, 250, "Customer1 Kulaklık Tekli İndirimi", 100, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 34, "SATICIURUN15", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), "Percentage", 15, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 0, "Seller1 Kulaklık Ek İndirimi", 100, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 35, "SINIRSIZTEK", new DateTime(2026, 11, 24, 9, 0, 0, 0, DateTimeKind.Utc), "Fixed", 60, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 0, "Sınırsız Adetli Tek Kullanım Ek Kuponu", null, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 36, "KATEGORIBITTI", new DateTime(2026, 11, 24, 10, 0, 0, 0, DateTimeKind.Utc), "Fixed", 30, new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, true, false, 0, "Elektronik Kotası Biten Ek Kupon", 0, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CreatedAt", "OrderStatuId", "PaymentMethodId", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 6, 5, 45, 10, 0, DateTimeKind.Utc), 1, 2, 4 },
                    { 2, new DateTime(2026, 11, 7, 7, 45, 10, 0, DateTimeKind.Utc), 1, 2, 5 },
                    { 3, new DateTime(2026, 11, 7, 9, 45, 18, 0, DateTimeKind.Utc), 1, 2, 5 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "Image", "IsActive", "IsDeleted", "IsHome", "IsOpportunity", "Name", "Price", "SellerId", "Stock", "Url" },
                values: new object[,]
                {
                    { 1, 1, "Yüksek ses kalitesi ve 24 saat pil ömrü.", "k1.webp", true, false, true, true, "Kablosuz Bluetooth Kulaklık", 899.89999999999998, 2, 25, "kablosuz-bluetooth-kulaklik" },
                    { 2, 1, "Kalp atış hızı ve uyku takibi desteği.", "k2.webp", true, false, false, null, "Akıllı Saat Pro Titanyum", 2450.0, 2, 15, "akilli-saat-pro-titanyum" },
                    { 3, 1, "1ms IPS panel FreeSync uyumlu.", "k3.webp", true, false, true, null, "27 inç 165Hz Oyuncu Monitörü", 6499.0, 2, 8, "27-inc-165hz-oyuncu-monitoru" },
                    { 4, 1, "Ergonomik tasarım ve ayarlanabilir ağırlık.", "k4.webp", true, false, false, null, "Kablosuz Gaming Mouse 16000 DPI", 650.0, 2, 40, "kablosuz-gaming-mouse-16000-dpi" },
                    { 5, 1, "Laptop, tablet ve telefonları aynı anda şarj eder.", "k5.webp", true, false, false, null, "65W GaN Üç Çıkışlı Hızlı Şarj Cihazı", 690.0, 2, 50, "65w-gan-uc-cikisli-hizli-sarj-cihazi" },
                    { 6, 2, "%100 taranmış pamuk, nefes alan kumaş.", "k6.webp", true, false, true, true, "Oversize Pamuklu Basic Tişört", 349.89999999999998, 2, 60, "oversize-pamuklu-basic-tisort" },
                    { 7, 2, "Likralı rahat kumaş, taşlanmış mavi.", "k7.webp", true, false, false, null, "Slim Fit Esnek Denim Kot Pantolon", 899.0, 2, 30, "slim-fit-esnek-denim-kot-pantolon" },
                    { 8, 2, "3 iplik şardonlu sıcak tutan iç astar.", "k8.webp", true, false, false, null, "Fermuarlı Kapüşonlu Sweatshirt", 799.0, 2, 25, "fermuarli-kapusonlu-sweatshirt" },
                    { 9, 2, "Kaz tüyü dolgulu su itici dış yüzey.", "k9.webp", true, false, false, null, "Şişme Kışlık Erkek Montu", 2490.0, 2, 10, "sisme-kislik-erkek-montu" },
                    { 10, 2, "Paslanmaz çelik toka ve dayanıklı dikiş.", "k10.webp", true, false, false, null, "Hakiki Deri Klasik Erkek Kemeri", 280.0, 2, 45, "hakiki-deri-klasik-erkek-kemeri" },
                    { 11, 3, "Çelik vidalı bar ve döküm plaka seti.", "k11.webp", true, false, true, true, "20 kg Ayarlanabilir Döküm Dambıl Seti", 1850.0, 2, 12, "20-kg-ayarlanabilir-dokum-dambil-seti" },
                    { 12, 3, "Çift katmanlı su geçirmez ripstop kumaş.", "k12.webp", true, false, true, null, "Otomatik Kurulum Kamp Çadırı 3 Kişilik", 3200.0, 2, 6, "otomatik-kurulum-kamp-cadiri-3-kisilik" },
                    { 13, 3, "24 saat sıcak ve soğuk tutma kapasitesi.", "k13.webp", true, false, false, null, "1 Litre Paslanmaz Çelik Vakumlu Termos", 650.0, 2, 35, "1-litre-paslanmaz-celik-vakumlu-termos" },
                    { 14, 3, "10-30g atar aralığında hassas uç aksiyonu.", "k14.webp", true, false, false, null, "Karbon Spin Olta Kamışı 240cm", 1450.0, 3, 14, "karbon-spin-olta-kamisi-240cm" },
                    { 15, 3, "Kaymaz tırtıklı taban ve bilek koruyucu gövde.", "k15.webp", true, false, false, null, "Su Geçirmez Erkek Trekking Botu", 2750.0, 3, 18, "su-gecirmez-erkek-trekking-botu" },
                    { 16, 4, "Çizilmeye dirençli yanmaz yapışmaz yüzey.", "k16.webp", true, false, true, true, "Granit Döküm Wok Tava 28cm", 680.0, 3, 22, "granit-dokum-wok-tava-28cm" },
                    { 17, 4, "Isıya dayanıklı cam ve paslanmaz çelik filtre.", "k17.webp", true, false, false, null, "Borosilikat Cam French Press 600ml", 280.0, 3, 30, "borosilikat-cam-french-press-600ml" },
                    { 18, 4, "Yumuşak taşlanmış pamuk nefes alan kumaş.", "k18.webp", true, false, false, null, "Çift Kişilik Yıkanmış Pamuk Nevresim Takımı", 1250.0, 3, 16, "cift-kisilik-yikanmis-pamuk-nevresim-takimi" },
                    { 19, 4, "3 renk ışık modu ve göz koruma teknolojisi.", "k19.webp", true, false, false, null, "Dokunmatik Kısılabilir LED Masa Lambası", 420.0, 3, 28, "dokunmatik-kisilabilir-led-masa-lambasi" },
                    { 20, 4, "Lazer bileme çelik gövde ve ahşap blok.", "k20.webp", true, false, false, null, "Paslanmaz Çelik Şef Bıçak Seti 5 Parça", 950.0, 3, 20, "paslanmaz-celik-sef-bicak-seti-5-parca" },
                    { 21, 5, "Gözenekleri tıkamayan 48 saat ferah koruma.", "k21.webp", true, false, true, true, "Alüminyumsuz Stick Deodorant 75ml", 280.0, 3, 50, "aluminyumsuz-stick-deodorant-75ml" },
                    { 22, 5, "Paslanmaz bıçaklar ve 90 dakika kablosuz kullanım.", "k22.webp", true, false, false, null, "Çok Başlıklı Sakal ve Saç Şekillendirici", 890.0, 3, 25, "cok-baslikli-sakal-ve-sac-sekillendirici" },
                    { 23, 5, "Geniş spektrumlu UVA ve UVB filtreleri.", "k23.webp", true, false, false, null, "Güneş Koruyucu Krem SPF 50+ 100ml", 350.0, 3, 60, "gunes-koruyucu-krem-spf-50-100ml" },
                    { 24, 5, "Saç köklerini güçlendiren biotin & kafein kompleksi.", "k24.webp", true, false, true, null, "Dökülme Karşıtı Kafeinli Şampuan 400ml", 240.0, 3, 70, "dokulme-karsiti-kafeinli-sampuan-400ml" },
                    { 25, 5, "Cildi derinlemesine nemlendiren yoğun formül.", "k25.webp", true, false, false, null, "Nemlendirici Hyaluronik Asit Yüz Serumu", 420.0, 3, 35, "nemlendirici-hyaluronik-asit-yuz-serumu" }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 2, 3 },
                    { 3, 4 },
                    { 3, 5 },
                    { 4, 6 }
                });

            migrationBuilder.InsertData(
                table: "WalletTransactions",
                columns: new[] { "Id", "Amount", "CreatedAt", "Description", "OrderId", "UserId" },
                values: new object[,]
                {
                    { 1, 50000m, new DateTime(2026, 10, 28, 11, 11, 11, 0, DateTimeKind.Utc), "Hoşgeldin Cüzdan Hediyesi", null, 1 },
                    { 2, 50000m, new DateTime(2026, 10, 28, 11, 11, 11, 0, DateTimeKind.Utc), "Hoşgeldin Cüzdan Hediyesi", null, 2 },
                    { 3, 50000m, new DateTime(2026, 10, 28, 11, 11, 11, 0, DateTimeKind.Utc), "Hoşgeldin Cüzdan Hediyesi", null, 3 },
                    { 4, 50000m, new DateTime(2026, 10, 28, 11, 11, 11, 0, DateTimeKind.Utc), "Hoşgeldin Cüzdan Hediyesi", null, 4 },
                    { 5, 50000m, new DateTime(2026, 10, 28, 11, 11, 11, 0, DateTimeKind.Utc), "Hoşgeldin Cüzdan Hediyesi", null, 5 }
                });

            migrationBuilder.InsertData(
                table: "Carts",
                columns: new[] { "ProductId", "UserId", "CreatedAt", "Id", "Quantity" },
                values: new object[,]
                {
                    { 3, 1, new DateTime(2026, 11, 5, 0, 0, 0, 0, DateTimeKind.Utc), 1, 3 },
                    { 4, 1, new DateTime(2026, 11, 5, 0, 0, 0, 0, DateTimeKind.Utc), 2, 1 }
                });

            migrationBuilder.InsertData(
                table: "CouponRules",
                columns: new[] { "CouponId", "CouponTypeId", "TargetId" },
                values: new object[,]
                {
                    { 3, 1, 1 },
                    { 4, 2, 2 },
                    { 5, 4, 1 },
                    { 6, 3, 4 },
                    { 7, 3, 5 },
                    { 14, 1, 1 },
                    { 14, 2, 2 },
                    { 17, 1, 1 },
                    { 18, 1, 1 },
                    { 19, 2, 2 },
                    { 20, 2, 2 },
                    { 21, 4, 1 },
                    { 22, 4, 1 },
                    { 23, 3, 4 },
                    { 24, 3, 4 },
                    { 31, 1, 1 },
                    { 31, 2, 2 },
                    { 32, 1, 1 },
                    { 32, 3, 4 },
                    { 33, 3, 4 },
                    { 33, 4, 1 },
                    { 34, 2, 2 },
                    { 34, 4, 1 },
                    { 36, 1, 1 }
                });

            migrationBuilder.InsertData(
                table: "CouponUsages",
                columns: new[] { "Id", "CouponId", "CreatedAt", "DiscountAmount", "OrderId", "UserId" },
                values: new object[,]
                {
                    { 1, 8, new DateTime(2026, 11, 15, 14, 30, 0, 0, DateTimeKind.Utc), 75m, null, 4 },
                    { 2, 9, new DateTime(2026, 11, 16, 16, 0, 0, 0, DateTimeKind.Utc), 45m, null, 4 },
                    { 3, 9, new DateTime(2026, 11, 17, 11, 0, 0, 0, DateTimeKind.Utc), 25m, null, 4 },
                    { 4, 2, new DateTime(2026, 11, 18, 11, 0, 0, 0, DateTimeKind.Utc), 100m, null, 5 },
                    { 5, 35, new DateTime(2026, 11, 19, 11, 0, 0, 0, DateTimeKind.Utc), 60m, null, 4 }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "OrderId", "ProductId", "ProductName", "ProductPrice", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, "Kablosuz Bluetooth Kulaklık", 899.89999999999998, 1 },
                    { 1, 3, "27 inç 165Hz Oyuncu Monitörü", 6499.0, 3 },
                    { 2, 1, "Kablosuz Bluetooth Kulaklık", 899.89999999999998, 5 },
                    { 3, 10, "Hakiki Deri Klasik Erkek Kemeri", 280.0, 4 },
                    { 3, 15, "Su Geçirmez Erkek Trekking Botu", 2750.0, 2 }
                });

            migrationBuilder.InsertData(
                table: "OrderStatuHistories",
                columns: new[] { "OrderId", "OrderStatuId", "CreatedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 11, 6, 5, 45, 10, 0, DateTimeKind.Utc) },
                    { 2, 1, new DateTime(2026, 11, 7, 7, 45, 10, 0, DateTimeKind.Utc) },
                    { 3, 1, new DateTime(2026, 11, 7, 9, 45, 18, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Carts_ProductId",
                table: "Carts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_CouponRules_CouponTypeId",
                table: "CouponRules",
                column: "CouponTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Coupons_UserId",
                table: "Coupons",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CouponUsages_CouponId",
                table: "CouponUsages",
                column: "CouponId");

            migrationBuilder.CreateIndex(
                name: "IX_CouponUsages_OrderId",
                table: "CouponUsages",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_CouponUsages_UserId",
                table: "CouponUsages",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_ProductId",
                table: "Favorites",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderStatuId",
                table: "Orders",
                column: "OrderStatuId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_PaymentMethodId",
                table: "Orders",
                column: "PaymentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderStatuHistories_OrderStatuId",
                table: "OrderStatuHistories",
                column: "OrderStatuId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductFiles_FileId",
                table: "ProductFiles",
                column: "FileId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SellerId",
                table: "Products",
                column: "SellerId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserId",
                table: "UserRoles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransactions_OrderId",
                table: "WalletTransactions",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransactions_UserId",
                table: "WalletTransactions",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "CouponRules");

            migrationBuilder.DropTable(
                name: "CouponUsages");

            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "OrderStatuHistories");

            migrationBuilder.DropTable(
                name: "ProductFiles");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "WalletTransactions");

            migrationBuilder.DropTable(
                name: "CouponTypes");

            migrationBuilder.DropTable(
                name: "Coupons");

            migrationBuilder.DropTable(
                name: "Files");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "OrderStatus");

            migrationBuilder.DropTable(
                name: "PaymentMethods");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
