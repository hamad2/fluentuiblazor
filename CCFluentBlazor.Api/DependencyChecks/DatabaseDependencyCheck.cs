using CCSystemStatus.Interfaces;
using CCSystemStatus.Models;
using Microsoft.Data.SqlClient;
using DependencyStatus = CCSystemStatus.Enums.SystemStatus;

namespace CCFluentBlazor.Api.DependencyChecks
{
    public sealed class DatabaseDependencyCheck : IDependencyCheck
    {
        public const string DependencyName = "CCFluentBlazor Database";

        private readonly string? _connectionString;
        private readonly int _timeoutSeconds;
        private readonly ILogger<DatabaseDependencyCheck> _logger;

        public DatabaseDependencyCheck(
            string? connectionString,
            int timeoutSeconds,
            ILogger<DatabaseDependencyCheck> logger)
        {
            _connectionString = connectionString;
            _timeoutSeconds = timeoutSeconds;
            _logger = logger;
        }

        public async Task<DependencyResult> GetDependencyResultFromEndpoint()
        {
            string? connectionString = _connectionString;
            var target = GetDatabaseTarget(connectionString);

            try
            {
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException(
                        "The CCFluentBlazor database connection string is not configured.");
                }

                await using var connection = new SqlConnection(connectionString);
                await using var command = connection.CreateCommand();

                command.CommandText = "SELECT 1;";
                command.CommandTimeout = _timeoutSeconds;

                using var timeoutCancellation = new CancellationTokenSource(
                    TimeSpan.FromSeconds(_timeoutSeconds));

                await connection.OpenAsync(timeoutCancellation.Token);
                await command.ExecuteScalarAsync(timeoutCancellation.Token);

                return new DependencyResult
                {
                    Name = DependencyName,
                    Status = DependencyStatus.Healthy
                };
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "CCFluentBlazor database system-status check failed for {DatabaseTarget}.",
                    target);

                return new DependencyResult
                {
                    Name = DependencyName,
                    Status = DependencyStatus.Unhealthy,
                    Notes = BuildFailureNotes(target, exception)
                };
            }
        }

        private static string GetDatabaseTarget(string? connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return "unconfigured database";
            }

            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString);

                string server = string.IsNullOrWhiteSpace(builder.DataSource)
                    ? "unknown server"
                    : builder.DataSource;

                string database = string.IsNullOrWhiteSpace(builder.InitialCatalog)
                    ? "unknown database"
                    : builder.InitialCatalog;

                return $"{server}/{database}";
            }
            catch (ArgumentException)
            {
                return "invalid database configuration";
            }
        }

        private static string BuildFailureNotes(
            string target,
            Exception exception)
        {
            string exceptionDetails = exception switch
            {
                SqlException sqlException =>
                    $"{nameof(SqlException)} {sqlException.Number}: {sqlException.Message}",

                OperationCanceledException =>
                    $"Timeout after the configured dependency timeout.",

                InvalidOperationException =>
                    exception.Message,

                ArgumentException =>
                    "The CCFluentBlazor database connection configuration is invalid.",

                _ =>
                    $"Unexpected {exception.GetType().Name} while checking the database."
            };

            return $"CCFluentBlazor database check failed for {target}. {exceptionDetails}";
        }
    }
}
