using ADOTTA.Backend.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.Odbc;

namespace ADOTTA.Backend.Infrastructure.Services;

public class SAPB1ODBCService : ISAPB1ODBCService
{
    private readonly string _connectionString;

    public SAPB1ODBCService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("SAPHANA") ?? 
                           configuration["SAPB1:ODBCConnectionString"] ?? 
                           throw new InvalidOperationException("SAP HANA connection string not configured");
    }

    public async Task<List<T>> ExecuteQueryAsync<T>(string query, Dictionary<string, object>? parameters = null)
    {
        var results = new List<T>();

        using var connection = new OdbcConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new OdbcCommand(query, connection);
        
        if (parameters != null)
        {
            foreach (var param in parameters)
            {
                command.Parameters.AddWithValue(param.Key, param.Value);
            }
        }

        using var reader = await command.ExecuteReaderAsync();
        
        while (await reader.ReadAsync())
        {
            var obj = Activator.CreateInstance<T>();
            var properties = typeof(T).GetProperties();

            foreach (var property in properties)
            {
                try
                {
                    var value = reader[property.Name];
                    if (value != DBNull.Value)
                    {
                        property.SetValue(obj, Convert.ChangeType(value, property.PropertyType));
                    }
                }
                catch
                {
                    // Skip properties that don't exist in the result set
                }
            }

            results.Add(obj);
        }

        return results;
    }

    public async Task<int> ExecuteNonQueryAsync(string query, Dictionary<string, object>? parameters = null)
    {
        using var connection = new OdbcConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new OdbcCommand(query, connection);
        
        if (parameters != null)
        {
            foreach (var param in parameters)
            {
                command.Parameters.AddWithValue(param.Key, param.Value);
            }
        }

        return await command.ExecuteNonQueryAsync();
    }

    public async Task<T> ExecuteScalarAsync<T>(string query, Dictionary<string, object>? parameters = null)
    {
        using var connection = new OdbcConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new OdbcCommand(query, connection);
        
        if (parameters != null)
        {
            foreach (var param in parameters)
            {
                command.Parameters.AddWithValue(param.Key, param.Value);
            }
        }

        var result = await command.ExecuteScalarAsync();
        
        if (result == null || result == DBNull.Value)
        {
            return default(T)!;
        }

        return (T)Convert.ChangeType(result, typeof(T));
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            using var connection = new OdbcConnection(_connectionString);
            await connection.OpenAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
