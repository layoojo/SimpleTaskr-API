using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SimpleTaskr.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUserEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH(N'dbo.Users', N'Email') IS NOT NULL
                BEGIN
                    DECLARE @constraint sysname;
                    SELECT @constraint = dc.name
                    FROM sys.default_constraints AS dc
                    INNER JOIN sys.columns AS c ON c.default_object_id = dc.object_id
                    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.Users') AND c.name = N'Email';
                    IF @constraint IS NOT NULL
                    BEGIN
                        DECLARE @sql nvarchar(max) = N'ALTER TABLE [dbo].[Users] DROP CONSTRAINT ' + QUOTENAME(@constraint);
                        EXEC sp_executesql @sql;
                    END
                    ALTER TABLE [dbo].[Users] DROP COLUMN [Email];
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(320)",
                maxLength: 320,
                nullable: true);
        }
    }
}
