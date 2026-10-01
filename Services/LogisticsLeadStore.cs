using Npgsql;
using Website.Models;

namespace Website.Services;

public sealed class LogisticsLeadStore
{
    private readonly string? _connectionString;

    public LogisticsLeadStore(IConfiguration configuration)
    {
        var configuredConnection = configuration.GetConnectionString("Logistics")
            ?? Environment.GetEnvironmentVariable("DATABASE_URL");

        if (!string.IsNullOrWhiteSpace(configuredConnection))
        {
            _connectionString = NormalizeConnectionString(configuredConnection);
            return;
        }

        var host = Environment.GetEnvironmentVariable("PGHOST");
        var database = Environment.GetEnvironmentVariable("PGDATABASE");
        var username = Environment.GetEnvironmentVariable("PGUSER");
        var password = Environment.GetEnvironmentVariable("PGPASSWORD");

        if (!string.IsNullOrWhiteSpace(host)
            && !string.IsNullOrWhiteSpace(database)
            && !string.IsNullOrWhiteSpace(username)
            && password is not null)
        {
            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = host,
                Port = int.TryParse(Environment.GetEnvironmentVariable("PGPORT"), out var port) ? port : 5432,
                Database = database,
                Username = username,
                Password = password,
                SslMode = SslMode.Require,
                Timeout = 15,
                CommandTimeout = 15
            };

            _connectionString = builder.ConnectionString;
        }
    }

    public async Task SaveAsync(LogisticsLeadRequest lead, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_connectionString))
            throw new InvalidOperationException("The logistics submissions database is not configured.");

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        const string sql = """
            INSERT INTO logistics_demo_requests
                (full_name, email, phone, company_name, company_type, interest, challenge,
                 utm_source, utm_medium, utm_campaign, page_url)
            VALUES
                (@full_name, @email, @phone, @company_name, @company_type, @interest, @challenge,
                 @utm_source, @utm_medium, @utm_campaign, @page_url);
            """;

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("full_name", lead.FullName.Trim());
        command.Parameters.AddWithValue("email", lead.Email.Trim());
        command.Parameters.AddWithValue("phone", lead.Phone.Trim());
        command.Parameters.AddWithValue("company_name", lead.CompanyName.Trim());
        command.Parameters.AddWithValue("company_type", lead.CompanyType);
        command.Parameters.AddWithValue("interest", lead.Interest);
        command.Parameters.AddWithValue("challenge", lead.Challenge?.Trim() ?? "");
        command.Parameters.AddWithValue("utm_source", lead.UtmSource?.Trim() ?? "");
        command.Parameters.AddWithValue("utm_medium", lead.UtmMedium?.Trim() ?? "");
        command.Parameters.AddWithValue("utm_campaign", lead.UtmCampaign?.Trim() ?? "");
        command.Parameters.AddWithValue("page_url", lead.PageUrl.Trim());
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static string NormalizeConnectionString(string connectionString)
    {
        if (!Uri.TryCreate(connectionString, UriKind.Absolute, out var uri)
            || (uri.Scheme != "postgres" && uri.Scheme != "postgresql"))
            return connectionString;

        var userInfo = uri.UserInfo.Split(':', 2);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort ? 5432 : uri.Port,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(userInfo[0]),
            SslMode = SslMode.Require,
            Timeout = 15,
            CommandTimeout = 15
        };

        if (userInfo.Length > 1)
            builder.Password = Uri.UnescapeDataString(userInfo[1]);

        foreach (var item in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = item.Split('=', 2);
            var key = Uri.UnescapeDataString(pair[0]);
            var value = pair.Length > 1 ? Uri.UnescapeDataString(pair[1]) : "";

            if (key.Equals("sslmode", StringComparison.OrdinalIgnoreCase)
                && Enum.TryParse<SslMode>(value, true, out var sslMode))
                builder.SslMode = sslMode;
        }

        return builder.ConnectionString;
    }
}