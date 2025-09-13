using ADOTTA.Backend.Shared.DTOs.SAP;
using ADOTTA.Backend.Core.Models;

namespace ADOTTA.Backend.Core.Interfaces;

public interface ISAPB1ServiceLayerService
{
    Task<SAPB1SessionDto> AuthenticateAsync();
    Task<T> GetAsync<T>(string endpoint, Dictionary<string, string>? queryParams = null);
    Task<T> PostAsync<T>(string endpoint, object data);
    Task<T> PutAsync<T>(string endpoint, object data);
    Task<T> PatchAsync<T>(string endpoint, object data);
    Task DeleteAsync(string endpoint);
    Task LogoutAsync();
}

public interface ISAPB1ODBCService
{
    Task<List<T>> ExecuteQueryAsync<T>(string query, Dictionary<string, object>? parameters = null);
    Task<int> ExecuteNonQueryAsync(string query, Dictionary<string, object>? parameters = null);
    Task<T> ExecuteScalarAsync<T>(string query, Dictionary<string, object>? parameters = null);
    Task<bool> TestConnectionAsync();
}

public interface ISAPB1HybridService
{
    // Metodi per clienti
    Task<List<Customer>> GetCustomersAsync();
    Task<Customer?> GetCustomerAsync(int id);
    Task<Customer> CreateCustomerAsync(Customer customer);
    Task<Customer> UpdateCustomerAsync(int id, Customer customer);
    Task<bool> DeleteCustomerAsync(int id);
    
    // Metodi per progetti
    Task<List<Project>> GetProjectsAsync();
    Task<Project?> GetProjectAsync(int id);
    Task<Project> CreateProjectAsync(Project project);
    Task<Project> UpdateProjectAsync(int id, Project project);
    Task<bool> DeleteProjectAsync(int id);
    
    // Metodi per materiali
    Task<List<Material>> GetMaterialsAsync();
    Task<Material?> GetMaterialAsync(int id);
    Task<Material> CreateMaterialAsync(Material material);
    Task<Material> UpdateMaterialAsync(int id, Material material);
    Task<bool> DeleteMaterialAsync(int id);
    
    // Metodi per ordini
    Task<List<Order>> GetOrdersAsync();
    Task<Order?> GetOrderAsync(int id);
    Task<Order> CreateOrderAsync(Order order);
    Task<Order> UpdateOrderAsync(int id, Order order);
    Task<bool> DeleteOrderAsync(int id);
    
    // Metodi per timesheet
    Task<List<TimesheetEntry>> GetTimesheetsAsync();
    Task<TimesheetEntry?> GetTimesheetAsync(int id);
    Task<TimesheetEntry> CreateTimesheetAsync(TimesheetEntry timesheet);
    Task<TimesheetEntry> UpdateTimesheetAsync(int id, TimesheetEntry timesheet);
    Task<bool> DeleteTimesheetAsync(int id);
    
    // Metodi per utenti
    Task<List<User>> GetUsersAsync();
    Task<User?> GetUserAsync(int id);
    Task<User> CreateUserAsync(User user);
    Task<User> UpdateUserAsync(int id, User user);
    Task<bool> DeleteUserAsync(int id);
    
    // Metodi per team
    Task<List<Team>> GetTeamsAsync();
    Task<Team?> GetTeamAsync(int id);
    Task<Team> CreateTeamAsync(Team team);
    Task<Team> UpdateTeamAsync(int id, Team team);
    Task<bool> DeleteTeamAsync(int id);
    
    // Metodi di configurazione
    Task<bool> TestConnectionAsync();
    Task<SAPB1ConfigurationDto> GetConfigurationAsync();
    Task<bool> UpdateConfigurationAsync(SAPB1ConfigurationDto config);
    
    // Metodi di sincronizzazione
    Task<SAPB1SyncResultDto> SyncCustomersAsync();
    Task<SAPB1SyncResultDto> SyncProjectsAsync();
    Task<SAPB1SyncResultDto> SyncMaterialsAsync();
    Task<SAPB1SyncResultDto> SyncOrdersAsync();
    Task<SAPB1SyncResultDto> SyncAllAsync();
}
