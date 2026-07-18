using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Golabgiri.Infrastracture.Migrations
{
    /// <inheritdoc />
    public partial class Create : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivitiesItems_Productions_ProductionId",
                table: "ActivitiesItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivitiesItems_Products_ProductId1",
                table: "ActivitiesItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivitiesItems_Transactions_TransactionId",
                table: "ActivitiesItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivitiesItems_Units_UnitId",
                table: "ActivitiesItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Units_UnitId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_UnitId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_ActivitiesItems_ProductId1",
                table: "ActivitiesItems");

            migrationBuilder.DropIndex(
                name: "IX_ActivitiesItems_ProductionId",
                table: "ActivitiesItems");

            migrationBuilder.DropIndex(
                name: "IX_ActivitiesItems_TransactionId",
                table: "ActivitiesItems");

            migrationBuilder.DropIndex(
                name: "IX_ActivitiesItems_UnitId",
                table: "ActivitiesItems");

            migrationBuilder.DropColumn(
                name: "UnitId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ProductId1",
                table: "ActivitiesItems");

            migrationBuilder.DropColumn(
                name: "ProductionId",
                table: "ActivitiesItems");

            migrationBuilder.DropColumn(
                name: "TransactionId",
                table: "ActivitiesItems");

            migrationBuilder.DropColumn(
                name: "UnitId",
                table: "ActivitiesItems");

            migrationBuilder.AlterColumn<long>(
                name: "ProductUnitId",
                table: "Products",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "ProductUnitId",
                table: "ActivitiesItems",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "ProductId",
                table: "ActivitiesItems",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "ActivityId",
                table: "ActivitiesItems",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ProductUnitId",
                table: "Products",
                column: "ProductUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivitiesItems_ActivityId",
                table: "ActivitiesItems",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivitiesItems_ProductId",
                table: "ActivitiesItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivitiesItems_ProductUnitId",
                table: "ActivitiesItems",
                column: "ProductUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_ActivitiesItems_Productions_ActivityId",
                table: "ActivitiesItems",
                column: "ActivityId",
                principalTable: "Productions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivitiesItems_Products_ProductId",
                table: "ActivitiesItems",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivitiesItems_Transactions_ActivityId",
                table: "ActivitiesItems",
                column: "ActivityId",
                principalTable: "Transactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivitiesItems_Units_ProductUnitId",
                table: "ActivitiesItems",
                column: "ProductUnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Units_ProductUnitId",
                table: "Products",
                column: "ProductUnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivitiesItems_Productions_ActivityId",
                table: "ActivitiesItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivitiesItems_Products_ProductId",
                table: "ActivitiesItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivitiesItems_Transactions_ActivityId",
                table: "ActivitiesItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivitiesItems_Units_ProductUnitId",
                table: "ActivitiesItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Units_ProductUnitId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_ProductUnitId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_ActivitiesItems_ActivityId",
                table: "ActivitiesItems");

            migrationBuilder.DropIndex(
                name: "IX_ActivitiesItems_ProductId",
                table: "ActivitiesItems");

            migrationBuilder.DropIndex(
                name: "IX_ActivitiesItems_ProductUnitId",
                table: "ActivitiesItems");

            migrationBuilder.AlterColumn<int>(
                name: "ProductUnitId",
                table: "Products",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "UnitId",
                table: "Products",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<int>(
                name: "ProductUnitId",
                table: "ActivitiesItems",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "ProductId",
                table: "ActivitiesItems",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "ActivityId",
                table: "ActivitiesItems",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "ProductId1",
                table: "ActivitiesItems",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "ProductionId",
                table: "ActivitiesItems",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "TransactionId",
                table: "ActivitiesItems",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "UnitId",
                table: "ActivitiesItems",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_Products_UnitId",
                table: "Products",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivitiesItems_ProductId1",
                table: "ActivitiesItems",
                column: "ProductId1");

            migrationBuilder.CreateIndex(
                name: "IX_ActivitiesItems_ProductionId",
                table: "ActivitiesItems",
                column: "ProductionId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivitiesItems_TransactionId",
                table: "ActivitiesItems",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivitiesItems_UnitId",
                table: "ActivitiesItems",
                column: "UnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_ActivitiesItems_Productions_ProductionId",
                table: "ActivitiesItems",
                column: "ProductionId",
                principalTable: "Productions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivitiesItems_Products_ProductId1",
                table: "ActivitiesItems",
                column: "ProductId1",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivitiesItems_Transactions_TransactionId",
                table: "ActivitiesItems",
                column: "TransactionId",
                principalTable: "Transactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivitiesItems_Units_UnitId",
                table: "ActivitiesItems",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Units_UnitId",
                table: "Products",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
