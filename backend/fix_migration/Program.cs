using System;
using MySqlConnector;
using System.Threading.Tasks;

class Program {
    static async Task Main() {
        var connStr = "Server=192.168.31.107;Port=3306;Database=minbok;User=minbok;Password=ZTyWXbcRMwXQQf8A;Charset=utf8mb4";
        var conn = new MySqlConnection(connStr);
        await conn.OpenAsync();

        // Check all biz_tenant columns
        Console.WriteLine("=== biz_tenant columns ===");
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COLUMN_NAME, COLUMN_TYPE, IS_NULLABLE FROM information_schema.COLUMNS WHERE TABLE_SCHEMA='minbok' AND TABLE_NAME='biz_tenant' ORDER BY ORDINAL_POSITION";
        var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            Console.WriteLine($"  {reader.GetString(0),-20} {reader.GetString(1),-20} nullable={reader.GetString(2)}");
        await reader.CloseAsync();

        // Check all tables
        Console.WriteLine("\n=== All minbok tables ===");
        var cmd2 = conn.CreateCommand();
        cmd2.CommandText = "SELECT TABLE_NAME, TABLE_ROWS FROM information_schema.TABLES WHERE TABLE_SCHEMA='minbok' ORDER BY TABLE_NAME";
        var reader2 = await cmd2.ExecuteReaderAsync();
        while (await reader2.ReadAsync())
            Console.WriteLine($"  {reader2.GetString(0),-40} rows≈{reader2.GetInt64(1)}");
        await reader2.CloseAsync();

        await conn.CloseAsync();
        Console.WriteLine("\nAll checks passed");
    }
}
