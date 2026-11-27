using Microsoft.Extensions.Configuration;

namespace MaomaoPlay.Web.Data;

public class DatabaseProviderState
{
    private readonly object _lock = new();
    private string _activeProvider;

    public DatabaseProviderState(IConfiguration configuration)
    {
        var configured = configuration["ActiveDatabase"];
        _activeProvider = string.Equals(configured, "PostgreSQL", StringComparison.OrdinalIgnoreCase)
            ? "PostgreSQL"
            : "SqlServer";
    }

    public string ActiveProvider
    {
        get
        {
            lock (_lock)
            {
                return _activeProvider;
            }
        }
    }

    public bool IsPostgres => string.Equals(ActiveProvider, "PostgreSQL", StringComparison.OrdinalIgnoreCase);

    public string DisplayName => IsPostgres
        ? "PostgreSQL 16+ (Hot Swap)"
        : "SQL Server 2022 (Hot Swap)";

    public string SwitchProvider(string? targetProvider = null)
    {
        lock (_lock)
        {
            if (!string.IsNullOrWhiteSpace(targetProvider))
            {
                _activeProvider = string.Equals(targetProvider, "PostgreSQL", StringComparison.OrdinalIgnoreCase)
                    ? "PostgreSQL"
                    : "SqlServer";
            }
            else
            {
                _activeProvider = string.Equals(_activeProvider, "PostgreSQL", StringComparison.OrdinalIgnoreCase)
                    ? "SqlServer"
                    : "PostgreSQL";
            }

            return _activeProvider;
        }
    }
}
