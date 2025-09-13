using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.DTOs.SAP;
using ADOTTA.Backend.Shared.Exceptions;
using ADOTTA.Backend.Shared.Enums;
using Microsoft.Extensions.Configuration;

namespace ADOTTA.Backend.Infrastructure.Services;

public class SAPB1HybridService : ISAPB1HybridService
{
    private readonly ISAPB1ServiceLayerService _serviceLayerService;
    private readonly ISAPB1ODBCService _odbcService;
    private readonly IConfiguration _configuration;
    private readonly IUnitOfWork _unitOfWork;

    public SAPB1HybridService(
        ISAPB1ServiceLayerService serviceLayerService,
        ISAPB1ODBCService odbcService,
        IConfiguration configuration,
        IUnitOfWork unitOfWork)
    {
        _serviceLayerService = serviceLayerService;
        _odbcService = odbcService;
        _configuration = configuration;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<Customer>> GetCustomersAsync()
    {
        try
        {
            if (UseServiceLayer())
            {
                return await GetCustomersFromServiceLayerAsync();
            }
            else
            {
                return await GetCustomersFromODBCAsync();
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to get customers: {ex.Message}");
        }
    }

    public async Task<Customer?> GetCustomerAsync(int id)
    {
        var customers = await GetCustomersAsync();
        return customers.FirstOrDefault(c => c.Id == id);
    }

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        try
        {
            if (UseServiceLayer())
            {
                return await CreateCustomerViaServiceLayerAsync(customer);
            }
            else
            {
                return await CreateCustomerViaODBCAsync(customer);
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to create customer: {ex.Message}");
        }
    }

    public async Task<Customer> UpdateCustomerAsync(int id, Customer customer)
    {
        try
        {
            if (UseServiceLayer())
            {
                return await UpdateCustomerViaServiceLayerAsync(id, customer);
            }
            else
            {
                return await UpdateCustomerViaODBCAsync(id, customer);
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to update customer: {ex.Message}");
        }
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        try
        {
            if (UseServiceLayer())
            {
                return await DeleteCustomerViaServiceLayerAsync(id);
            }
            else
            {
                return await DeleteCustomerViaODBCAsync(id);
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to delete customer: {ex.Message}");
        }
    }

    public async Task<List<Project>> GetProjectsAsync()
    {
        try
        {
            if (UseServiceLayer())
            {
                return await GetProjectsFromServiceLayerAsync();
            }
            else
            {
                return await GetProjectsFromODBCAsync();
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to get projects: {ex.Message}");
        }
    }

    public async Task<Project?> GetProjectAsync(int id)
    {
        var projects = await GetProjectsAsync();
        return projects.FirstOrDefault(p => p.Id == id);
    }

    public async Task<Project> CreateProjectAsync(Project project)
    {
        try
        {
            if (UseServiceLayer())
            {
                return await CreateProjectViaServiceLayerAsync(project);
            }
            else
            {
                return await CreateProjectViaODBCAsync(project);
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to create project: {ex.Message}");
        }
    }

    public async Task<Project> UpdateProjectAsync(int id, Project project)
    {
        try
        {
            if (UseServiceLayer())
            {
                return await UpdateProjectViaServiceLayerAsync(id, project);
            }
            else
            {
                return await UpdateProjectViaODBCAsync(id, project);
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to update project: {ex.Message}");
        }
    }

    public async Task<bool> DeleteProjectAsync(int id)
    {
        try
        {
            if (UseServiceLayer())
            {
                return await DeleteProjectViaServiceLayerAsync(id);
            }
            else
            {
                return await DeleteProjectViaODBCAsync(id);
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to delete project: {ex.Message}");
        }
    }

    public async Task<List<Material>> GetMaterialsAsync()
    {
        try
        {
            if (UseServiceLayer())
            {
                return await GetMaterialsFromServiceLayerAsync();
            }
            else
            {
                return await GetMaterialsFromODBCAsync();
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to get materials: {ex.Message}");
        }
    }

    public async Task<Material?> GetMaterialAsync(int id)
    {
        var materials = await GetMaterialsAsync();
        return materials.FirstOrDefault(m => m.Id == id);
    }

    public async Task<Material> CreateMaterialAsync(Material material)
    {
        try
        {
            if (UseServiceLayer())
            {
                return await CreateMaterialViaServiceLayerAsync(material);
            }
            else
            {
                return await CreateMaterialViaODBCAsync(material);
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to create material: {ex.Message}");
        }
    }

    public async Task<Material> UpdateMaterialAsync(int id, Material material)
    {
        try
        {
            if (UseServiceLayer())
            {
                return await UpdateMaterialViaServiceLayerAsync(id, material);
            }
            else
            {
                return await UpdateMaterialViaODBCAsync(id, material);
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to update material: {ex.Message}");
        }
    }

    public async Task<bool> DeleteMaterialAsync(int id)
    {
        try
        {
            if (UseServiceLayer())
            {
                return await DeleteMaterialViaServiceLayerAsync(id);
            }
            else
            {
                return await DeleteMaterialViaODBCAsync(id);
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to delete material: {ex.Message}");
        }
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        try
        {
            if (UseServiceLayer())
            {
                return await GetOrdersFromServiceLayerAsync();
            }
            else
            {
                return await GetOrdersFromODBCAsync();
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to get orders: {ex.Message}");
        }
    }

    public async Task<Order?> GetOrderAsync(int id)
    {
        var orders = await GetOrdersAsync();
        return orders.FirstOrDefault(o => o.Id == id);
    }

    public async Task<Order> CreateOrderAsync(Order order)
    {
        try
        {
            if (UseServiceLayer())
            {
                return await CreateOrderViaServiceLayerAsync(order);
            }
            else
            {
                return await CreateOrderViaODBCAsync(order);
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to create order: {ex.Message}");
        }
    }

    public async Task<Order> UpdateOrderAsync(int id, Order order)
    {
        try
        {
            if (UseServiceLayer())
            {
                return await UpdateOrderViaServiceLayerAsync(id, order);
            }
            else
            {
                return await UpdateOrderViaODBCAsync(id, order);
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to update order: {ex.Message}");
        }
    }

    public async Task<bool> DeleteOrderAsync(int id)
    {
        try
        {
            if (UseServiceLayer())
            {
                return await DeleteOrderViaServiceLayerAsync(id);
            }
            else
            {
                return await DeleteOrderViaODBCAsync(id);
            }
        }
        catch (Exception ex)
        {
            throw new SAPB1Exception($"Failed to delete order: {ex.Message}");
        }
    }

    public async Task<List<TimesheetEntry>> GetTimesheetsAsync()
    {
        // Timesheet entries are typically managed locally, not in SAP B1
        return (await _unitOfWork.TimesheetEntries.GetAllAsync()).ToList();
    }

    public async Task<TimesheetEntry?> GetTimesheetAsync(int id)
    {
        return await _unitOfWork.TimesheetEntries.GetByIdAsync(id);
    }

    public async Task<TimesheetEntry> CreateTimesheetAsync(TimesheetEntry timesheet)
    {
        return await _unitOfWork.TimesheetEntries.AddAsync(timesheet);
    }

    public async Task<TimesheetEntry> UpdateTimesheetAsync(int id, TimesheetEntry timesheet)
    {
        await _unitOfWork.TimesheetEntries.UpdateAsync(timesheet);
        return timesheet;
    }

    public async Task<bool> DeleteTimesheetAsync(int id)
    {
        await _unitOfWork.TimesheetEntries.DeleteByIdAsync(id);
        return true;
    }

    public async Task<List<User>> GetUsersAsync()
    {
        // Users are typically managed locally, not in SAP B1
        return (await _unitOfWork.Users.GetAllAsync()).ToList();
    }

    public async Task<User?> GetUserAsync(int id)
    {
        return await _unitOfWork.Users.GetByIdAsync(id);
    }

    public async Task<User> CreateUserAsync(User user)
    {
        return await _unitOfWork.Users.AddAsync(user);
    }

    public async Task<User> UpdateUserAsync(int id, User user)
    {
        await _unitOfWork.Users.UpdateAsync(user);
        return user;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        await _unitOfWork.Users.DeleteByIdAsync(id);
        return true;
    }

    public async Task<List<Team>> GetTeamsAsync()
    {
        // Teams are typically managed locally, not in SAP B1
        return (await _unitOfWork.Teams.GetAllAsync()).ToList();
    }

    public async Task<Team?> GetTeamAsync(int id)
    {
        return await _unitOfWork.Teams.GetByIdAsync(id);
    }

    public async Task<Team> CreateTeamAsync(Team team)
    {
        return await _unitOfWork.Teams.AddAsync(team);
    }

    public async Task<Team> UpdateTeamAsync(int id, Team team)
    {
        await _unitOfWork.Teams.UpdateAsync(team);
        return team;
    }

    public async Task<bool> DeleteTeamAsync(int id)
    {
        await _unitOfWork.Teams.DeleteByIdAsync(id);
        return true;
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            if (UseServiceLayer())
            {
                await _serviceLayerService.AuthenticateAsync();
                return true;
            }
            else
            {
                return await _odbcService.TestConnectionAsync();
            }
        }
        catch
        {
            return false;
        }
    }

    public async Task<SAPB1ConfigurationDto> GetConfigurationAsync()
    {
        return new SAPB1ConfigurationDto
        {
            BaseUrl = _configuration["SAPB1:BaseUrl"] ?? string.Empty,
            CompanyDB = _configuration["SAPB1:CompanyDB"] ?? string.Empty,
            Username = _configuration["SAPB1:Username"] ?? string.Empty,
            Password = _configuration["SAPB1:Password"] ?? string.Empty,
            Timeout = _configuration.GetValue<int>("SAPB1:Timeout", 30000),
            UseServiceLayer = _configuration.GetValue<bool>("SAPB1:UseServiceLayer", true),
            UseODBC = _configuration.GetValue<bool>("SAPB1:UseODBC", false),
            ODBCConnectionString = _configuration.GetConnectionString("SAPHANA")
        };
    }

    public async Task<bool> UpdateConfigurationAsync(SAPB1ConfigurationDto config)
    {
        // In a real implementation, you would update the configuration
        // This could involve updating appsettings.json or a configuration database
        return true;
    }

    public async Task<SAPB1SyncResultDto> SyncCustomersAsync()
    {
        var result = new SAPB1SyncResultDto();
        
        try
        {
            var sapCustomers = await GetCustomersAsync();
            var localCustomers = await _unitOfWork.Customers.GetAllAsync();

            foreach (var sapCustomer in sapCustomers)
            {
                var existingCustomer = localCustomers.FirstOrDefault(c => c.Email == sapCustomer.Email);
                
                if (existingCustomer == null)
                {
                    await _unitOfWork.Customers.AddAsync(sapCustomer);
                    result.RecordsCreated++;
                }
                else
                {
                    // Update existing customer
                    existingCustomer.Name = sapCustomer.Name;
                    existingCustomer.CompanyName = sapCustomer.CompanyName;
                    existingCustomer.Phone = sapCustomer.Phone;
                    existingCustomer.VatNumber = sapCustomer.VatNumber;
                    existingCustomer.UpdatedAt = DateTime.UtcNow;
                    
                    await _unitOfWork.Customers.UpdateAsync(existingCustomer);
                    result.RecordsUpdated++;
                }
                
                result.RecordsProcessed++;
            }

            await _unitOfWork.SaveChangesAsync();
            result.Success = true;
            result.Message = "Customer sync completed successfully";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = ex.Message;
            result.Errors.Add(ex.Message);
        }

        return result;
    }

    public async Task<SAPB1SyncResultDto> SyncProjectsAsync()
    {
        var result = new SAPB1SyncResultDto();
        
        try
        {
            var sapProjects = await GetProjectsAsync();
            var localProjects = await _unitOfWork.Projects.GetAllAsync();

            foreach (var sapProject in sapProjects)
            {
                var existingProject = localProjects.FirstOrDefault(p => p.CommessaNumber == sapProject.CommessaNumber);
                
                if (existingProject == null)
                {
                    await _unitOfWork.Projects.AddAsync(sapProject);
                    result.RecordsCreated++;
                }
                else
                {
                    // Update existing project
                    existingProject.Name = sapProject.Name;
                    existingProject.Description = sapProject.Description;
                    existingProject.GlobalStatus = sapProject.GlobalStatus;
                    existingProject.UpdatedAt = DateTime.UtcNow;
                    
                    await _unitOfWork.Projects.UpdateAsync(existingProject);
                    result.RecordsUpdated++;
                }
                
                result.RecordsProcessed++;
            }

            await _unitOfWork.SaveChangesAsync();
            result.Success = true;
            result.Message = "Project sync completed successfully";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = ex.Message;
            result.Errors.Add(ex.Message);
        }

        return result;
    }

    public async Task<SAPB1SyncResultDto> SyncMaterialsAsync()
    {
        var result = new SAPB1SyncResultDto();
        
        try
        {
            var sapMaterials = await GetMaterialsAsync();
            var localMaterials = await _unitOfWork.Materials.GetAllAsync();

            foreach (var sapMaterial in sapMaterials)
            {
                var existingMaterial = localMaterials.FirstOrDefault(m => m.Code == sapMaterial.Code);
                
                if (existingMaterial == null)
                {
                    await _unitOfWork.Materials.AddAsync(sapMaterial);
                    result.RecordsCreated++;
                }
                else
                {
                    // Update existing material
                    existingMaterial.Name = sapMaterial.Name;
                    existingMaterial.Description = sapMaterial.Description;
                    existingMaterial.UnitPrice = sapMaterial.UnitPrice;
                    existingMaterial.StockQuantity = sapMaterial.StockQuantity;
                    existingMaterial.UpdatedAt = DateTime.UtcNow;
                    
                    await _unitOfWork.Materials.UpdateAsync(existingMaterial);
                    result.RecordsUpdated++;
                }
                
                result.RecordsProcessed++;
            }

            await _unitOfWork.SaveChangesAsync();
            result.Success = true;
            result.Message = "Material sync completed successfully";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = ex.Message;
            result.Errors.Add(ex.Message);
        }

        return result;
    }

    public async Task<SAPB1SyncResultDto> SyncOrdersAsync()
    {
        var result = new SAPB1SyncResultDto();
        
        try
        {
            var sapOrders = await GetOrdersAsync();
            var localOrders = await _unitOfWork.Orders.GetAllAsync();

            foreach (var sapOrder in sapOrders)
            {
                var existingOrder = localOrders.FirstOrDefault(o => o.OrderNumber == sapOrder.OrderNumber);
                
                if (existingOrder == null)
                {
                    await _unitOfWork.Orders.AddAsync(sapOrder);
                    result.RecordsCreated++;
                }
                else
                {
                    // Update existing order
                    existingOrder.Status = sapOrder.Status;
                    existingOrder.TotalAmount = sapOrder.TotalAmount;
                    existingOrder.DeliveryDate = sapOrder.DeliveryDate;
                    existingOrder.UpdatedAt = DateTime.UtcNow;
                    
                    await _unitOfWork.Orders.UpdateAsync(existingOrder);
                    result.RecordsUpdated++;
                }
                
                result.RecordsProcessed++;
            }

            await _unitOfWork.SaveChangesAsync();
            result.Success = true;
            result.Message = "Order sync completed successfully";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = ex.Message;
            result.Errors.Add(ex.Message);
        }

        return result;
    }

    public async Task<SAPB1SyncResultDto> SyncAllAsync()
    {
        var result = new SAPB1SyncResultDto();
        
        try
        {
            var customerResult = await SyncCustomersAsync();
            var projectResult = await SyncProjectsAsync();
            var materialResult = await SyncMaterialsAsync();
            var orderResult = await SyncOrdersAsync();

            result.Success = customerResult.Success && projectResult.Success && materialResult.Success && orderResult.Success;
            result.RecordsProcessed = customerResult.RecordsProcessed + projectResult.RecordsProcessed + materialResult.RecordsProcessed + orderResult.RecordsProcessed;
            result.RecordsCreated = customerResult.RecordsCreated + projectResult.RecordsCreated + materialResult.RecordsCreated + orderResult.RecordsCreated;
            result.RecordsUpdated = customerResult.RecordsUpdated + projectResult.RecordsUpdated + materialResult.RecordsUpdated + orderResult.RecordsUpdated;
            
            result.Message = result.Success ? "All sync operations completed successfully" : "Some sync operations failed";
            result.Errors.AddRange(customerResult.Errors);
            result.Errors.AddRange(projectResult.Errors);
            result.Errors.AddRange(materialResult.Errors);
            result.Errors.AddRange(orderResult.Errors);
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = ex.Message;
            result.Errors.Add(ex.Message);
        }

        return result;
    }

    private bool UseServiceLayer()
    {
        return _configuration.GetValue<bool>("SAPB1:UseServiceLayer", true);
    }

    // Service Layer implementations
    private async Task<List<Customer>> GetCustomersFromServiceLayerAsync()
    {
        var sapCustomers = await _serviceLayerService.GetAsync<List<SAPB1CustomerDto>>("/BusinessPartners");
        return sapCustomers.Select(MapSAPCustomerToCustomer).ToList();
    }

    private async Task<Customer> CreateCustomerViaServiceLayerAsync(Customer customer)
    {
        var sapCustomer = MapCustomerToSAPCustomer(customer);
        var result = await _serviceLayerService.PostAsync<SAPB1CustomerDto>("/BusinessPartners", sapCustomer);
        return MapSAPCustomerToCustomer(result);
    }

    private async Task<Customer> UpdateCustomerViaServiceLayerAsync(int id, Customer customer)
    {
        var sapCustomer = MapCustomerToSAPCustomer(customer);
        var result = await _serviceLayerService.PutAsync<SAPB1CustomerDto>($"/BusinessPartners('{id}')", sapCustomer);
        return MapSAPCustomerToCustomer(result);
    }

    private async Task<bool> DeleteCustomerViaServiceLayerAsync(int id)
    {
        await _serviceLayerService.DeleteAsync($"/BusinessPartners('{id}')");
        return true;
    }

    // ODBC implementations
    private async Task<List<Customer>> GetCustomersFromODBCAsync()
    {
        const string query = @"
            SELECT CardCode, CardName, CardType, Phone1, EmailAddress, 
                   VatNum, FederalTaxID, ContactPerson, Notes,
                   Country, State, City, Address, ZipCode, Block,
                   CreateDate, UpdateDate
            FROM OCRD 
            WHERE CardType = 'C' AND Block = 'N'
            ORDER BY CardName";

        var sapCustomers = await _odbcService.ExecuteQueryAsync<SAPB1CustomerDto>(query);
        return sapCustomers.Select(MapSAPCustomerToCustomer).ToList();
    }

    private async Task<Customer> CreateCustomerViaODBCAsync(Customer customer)
    {
        // Implementation would depend on SAP B1 ODBC schema
        // This is a simplified example
        return customer;
    }

    private async Task<Customer> UpdateCustomerViaODBCAsync(int id, Customer customer)
    {
        // Implementation would depend on SAP B1 ODBC schema
        // This is a simplified example
        return customer;
    }

    private async Task<bool> DeleteCustomerViaODBCAsync(int id)
    {
        // Implementation would depend on SAP B1 ODBC schema
        // This is a simplified example
        return true;
    }

    // Project implementations (similar pattern)
    private async Task<List<Project>> GetProjectsFromServiceLayerAsync()
    {
        var sapProjects = await _serviceLayerService.GetAsync<List<SAPB1ProjectDto>>("/Projects");
        return sapProjects.Select(MapSAPProjectToProject).ToList();
    }

    private async Task<Project> CreateProjectViaServiceLayerAsync(Project project)
    {
        var sapProject = MapProjectToSAPProject(project);
        var result = await _serviceLayerService.PostAsync<SAPB1ProjectDto>("/Projects", sapProject);
        return MapSAPProjectToProject(result);
    }

    private async Task<Project> UpdateProjectViaServiceLayerAsync(int id, Project project)
    {
        var sapProject = MapProjectToSAPProject(project);
        var result = await _serviceLayerService.PutAsync<SAPB1ProjectDto>($"/Projects('{id}')", sapProject);
        return MapSAPProjectToProject(result);
    }

    private async Task<bool> DeleteProjectViaServiceLayerAsync(int id)
    {
        await _serviceLayerService.DeleteAsync($"/Projects('{id}')");
        return true;
    }

    private async Task<List<Project>> GetProjectsFromODBCAsync()
    {
        const string query = @"
            SELECT ProjectCode, ProjectName, U_CustomerCode, U_CustomerName,
                   U_LocationCity, U_LocationCountry, U_GlobalStatus,
                   U_CountdownWeeks, U_Description, U_StartDate, U_EndDate,
                   U_Budget, U_ActualCost, U_Progress, U_ProjectManager,
                   U_TeamId, U_Notes, Active, CreateDate, UpdateDate
            FROM OPRJ
            WHERE Active = 'Y'
            ORDER BY ProjectName";

        var sapProjects = await _odbcService.ExecuteQueryAsync<SAPB1ProjectDto>(query);
        return sapProjects.Select(MapSAPProjectToProject).ToList();
    }

    private async Task<Project> CreateProjectViaODBCAsync(Project project)
    {
        return project;
    }

    private async Task<Project> UpdateProjectViaODBCAsync(int id, Project project)
    {
        return project;
    }

    private async Task<bool> DeleteProjectViaODBCAsync(int id)
    {
        return true;
    }

    // Material implementations (similar pattern)
    private async Task<List<Material>> GetMaterialsFromServiceLayerAsync()
    {
        var sapMaterials = await _serviceLayerService.GetAsync<List<SAPB1MaterialDto>>("/Items");
        return sapMaterials.Select(MapSAPMaterialToMaterial).ToList();
    }

    private async Task<Material> CreateMaterialViaServiceLayerAsync(Material material)
    {
        var sapMaterial = MapMaterialToSAPMaterial(material);
        var result = await _serviceLayerService.PostAsync<SAPB1MaterialDto>("/Items", sapMaterial);
        return MapSAPMaterialToMaterial(result);
    }

    private async Task<Material> UpdateMaterialViaServiceLayerAsync(int id, Material material)
    {
        var sapMaterial = MapMaterialToSAPMaterial(material);
        var result = await _serviceLayerService.PutAsync<SAPB1MaterialDto>($"/Items('{id}')", sapMaterial);
        return MapSAPMaterialToMaterial(result);
    }

    private async Task<bool> DeleteMaterialViaServiceLayerAsync(int id)
    {
        await _serviceLayerService.DeleteAsync($"/Items('{id}')");
        return true;
    }

    private async Task<List<Material>> GetMaterialsFromODBCAsync()
    {
        const string query = @"
            SELECT ItemCode, ItemName, ItemDescription, ItemGroup, UoMGroupEntry,
                   UnitPrice, OnHand, MinStock, SupplierCatalogNo, LeadTime,
                   WarehouseLocation, Notes, Valid, CreateDate, UpdateDate
            FROM OITM
            WHERE Valid = 'Y'
            ORDER BY ItemName";

        var sapMaterials = await _odbcService.ExecuteQueryAsync<SAPB1MaterialDto>(query);
        return sapMaterials.Select(MapSAPMaterialToMaterial).ToList();
    }

    private async Task<Material> CreateMaterialViaODBCAsync(Material material)
    {
        return material;
    }

    private async Task<Material> UpdateMaterialViaODBCAsync(int id, Material material)
    {
        return material;
    }

    private async Task<bool> DeleteMaterialViaODBCAsync(int id)
    {
        return true;
    }

    // Order implementations (similar pattern)
    private async Task<List<Order>> GetOrdersFromServiceLayerAsync()
    {
        var sapOrders = await _serviceLayerService.GetAsync<List<SAPB1OrderDto>>("/Orders");
        return sapOrders.Select(MapSAPOrderToOrder).ToList();
    }

    private async Task<Order> CreateOrderViaServiceLayerAsync(Order order)
    {
        var sapOrder = MapOrderToSAPOrder(order);
        var result = await _serviceLayerService.PostAsync<SAPB1OrderDto>("/Orders", sapOrder);
        return MapSAPOrderToOrder(result);
    }

    private async Task<Order> UpdateOrderViaServiceLayerAsync(int id, Order order)
    {
        var sapOrder = MapOrderToSAPOrder(order);
        var result = await _serviceLayerService.PutAsync<SAPB1OrderDto>($"/Orders('{id}')", sapOrder);
        return MapSAPOrderToOrder(result);
    }

    private async Task<bool> DeleteOrderViaServiceLayerAsync(int id)
    {
        await _serviceLayerService.DeleteAsync($"/Orders('{id}')");
        return true;
    }

    private async Task<List<Order>> GetOrdersFromODBCAsync()
    {
        const string query = @"
            SELECT DocEntry, DocNum, CardCode, CardName, DocDate, DocDueDate,
                   DocStatus, DocTotal, Comments, U_ProjectCode, U_ProjectName,
                   CreateDate, UpdateDate
            FROM ORDR
            ORDER BY DocDate DESC";

        var sapOrders = await _odbcService.ExecuteQueryAsync<SAPB1OrderDto>(query);
        return sapOrders.Select(MapSAPOrderToOrder).ToList();
    }

    private async Task<Order> CreateOrderViaODBCAsync(Order order)
    {
        return order;
    }

    private async Task<Order> UpdateOrderViaODBCAsync(int id, Order order)
    {
        return order;
    }

    private async Task<bool> DeleteOrderViaODBCAsync(int id)
    {
        return true;
    }

    // Mapping methods
    private Customer MapSAPCustomerToCustomer(SAPB1CustomerDto sapCustomer)
    {
        return new Customer
        {
            Name = sapCustomer.CardName,
            CompanyName = sapCustomer.CardName,
            Email = sapCustomer.EmailAddress,
            Phone = sapCustomer.Phone1,
            VatNumber = sapCustomer.VatNum,
            FiscalCode = sapCustomer.FederalTaxID,
            ContactPerson = sapCustomer.ContactPerson,
            Notes = sapCustomer.Notes,
            AddressCity = sapCustomer.City,
            AddressCountry = sapCustomer.Country,
            AddressStreet = sapCustomer.Address,
            AddressPostalCode = sapCustomer.ZipCode,
            CreatedAt = DateTime.TryParse(sapCustomer.CreateDate, out var createDate) ? createDate : DateTime.UtcNow,
            UpdatedAt = DateTime.TryParse(sapCustomer.UpdateDate, out var updateDate) ? updateDate : null
        };
    }

    private SAPB1CustomerDto MapCustomerToSAPCustomer(Customer customer)
    {
        return new SAPB1CustomerDto
        {
            CardCode = customer.Id.ToString(),
            CardName = customer.Name,
            CardType = "C",
            EmailAddress = customer.Email ?? string.Empty,
            Phone1 = customer.Phone ?? string.Empty,
            VatNum = customer.VatNumber ?? string.Empty,
            FederalTaxID = customer.FiscalCode ?? string.Empty,
            ContactPerson = customer.ContactPerson ?? string.Empty,
            Notes = customer.Notes ?? string.Empty,
            City = customer.AddressCity ?? string.Empty,
            Country = customer.AddressCountry ?? string.Empty,
            Address = customer.AddressStreet ?? string.Empty,
            ZipCode = customer.AddressPostalCode ?? string.Empty
        };
    }

    private Project MapSAPProjectToProject(SAPB1ProjectDto sapProject)
    {
        return new Project
        {
            CommessaNumber = sapProject.ProjectCode,
            Name = sapProject.ProjectName,
            Description = sapProject.U_Description,
            GlobalStatus = sapProject.U_GlobalStatus,
            CountdownWeeks = sapProject.U_CountdownWeeks,
            LocationCity = sapProject.U_LocationCity,
            LocationCountry = sapProject.U_LocationCountry,
            Budget = sapProject.U_Budget,
            ActualCost = sapProject.U_ActualCost,
            Progress = sapProject.U_Progress,
            ProjectManagerName = sapProject.U_ProjectManager,
            TeamId = sapProject.U_TeamId,
            Notes = sapProject.U_Notes,
            StartDate = DateTime.TryParse(sapProject.U_StartDate, out var startDate) ? startDate : null,
            EndDate = DateTime.TryParse(sapProject.U_EndDate, out var endDate) ? endDate : null,
            CreatedAt = DateTime.TryParse(sapProject.CreateDate, out var createDate) ? createDate : DateTime.UtcNow,
            UpdatedAt = DateTime.TryParse(sapProject.UpdateDate, out var updateDate) ? updateDate : null
        };
    }

    private SAPB1ProjectDto MapProjectToSAPProject(Project project)
    {
        return new SAPB1ProjectDto
        {
            ProjectCode = project.CommessaNumber,
            ProjectName = project.Name,
            U_Description = project.Description ?? string.Empty,
            U_GlobalStatus = project.GlobalStatus ?? string.Empty,
            U_CountdownWeeks = project.CountdownWeeks ?? 0,
            U_LocationCity = project.LocationCity ?? string.Empty,
            U_LocationCountry = project.LocationCountry ?? string.Empty,
            U_Budget = project.Budget ?? 0,
            U_ActualCost = project.ActualCost ?? 0,
            U_Progress = project.Progress ?? 0,
            U_ProjectManager = project.ProjectManagerName ?? string.Empty,
            U_TeamId = project.TeamId ?? 0,
            U_Notes = project.Notes ?? string.Empty,
            U_StartDate = project.StartDate?.ToString("yyyy-MM-dd") ?? string.Empty,
            U_EndDate = project.EndDate?.ToString("yyyy-MM-dd") ?? string.Empty
        };
    }

    private Material MapSAPMaterialToMaterial(SAPB1MaterialDto sapMaterial)
    {
        return new Material
        {
            Code = sapMaterial.ItemCode,
            Name = sapMaterial.ItemName,
            Description = sapMaterial.ItemDescription,
            Category = Enum.TryParse<MaterialCategory>(sapMaterial.ItemGroup, out var category) ? category : MaterialCategory.Other,
            Unit = sapMaterial.UoMGroupEntry,
            UnitPrice = sapMaterial.UnitPrice,
            StockQuantity = sapMaterial.OnHand,
            MinStockLevel = sapMaterial.MinStock,
            SupplierCode = sapMaterial.SupplierCatalogNo,
            LeadTime = int.TryParse(sapMaterial.LeadTime, out var leadTime) ? leadTime : 0,
            Location = sapMaterial.WarehouseLocation,
            Notes = sapMaterial.Notes,
            IsActive = sapMaterial.Valid == "Y",
            CreatedAt = DateTime.TryParse(sapMaterial.CreateDate, out var createDate) ? createDate : DateTime.UtcNow,
            UpdatedAt = DateTime.TryParse(sapMaterial.UpdateDate, out var updateDate) ? updateDate : null
        };
    }

    private SAPB1MaterialDto MapMaterialToSAPMaterial(Material material)
    {
        return new SAPB1MaterialDto
        {
            ItemCode = material.Code,
            ItemName = material.Name,
            ItemDescription = material.Description ?? string.Empty,
            ItemGroup = material.Category.ToString(),
            UoMGroupEntry = material.Unit ?? string.Empty,
            UnitPrice = material.UnitPrice,
            OnHand = material.StockQuantity,
            MinStock = material.MinStockLevel,
            SupplierCatalogNo = material.SupplierCode ?? string.Empty,
            LeadTime = material.LeadTime.ToString(),
            WarehouseLocation = material.Location ?? string.Empty,
            Notes = material.Notes ?? string.Empty,
            Valid = material.IsActive ? "Y" : "N"
        };
    }

    private Order MapSAPOrderToOrder(SAPB1OrderDto sapOrder)
    {
        return new Order
        {
            OrderNumber = sapOrder.DocNum,
            ProjectName = sapOrder.U_ProjectName,
            CustomerName = sapOrder.CardName,
            OrderDate = DateTime.TryParse(sapOrder.DocDate, out var orderDate) ? orderDate : DateTime.UtcNow,
            DeliveryDate = DateTime.TryParse(sapOrder.DocDueDate, out var deliveryDate) ? deliveryDate : null,
            Status = Enum.TryParse<OrderStatus>(sapOrder.DocStatus, out var status) ? status : OrderStatus.Draft,
            TotalAmount = sapOrder.DocTotal,
            Notes = sapOrder.Comments,
            CreatedAt = DateTime.TryParse(sapOrder.CreateDate, out var createDate) ? createDate : DateTime.UtcNow,
            UpdatedAt = DateTime.TryParse(sapOrder.UpdateDate, out var updateDate) ? updateDate : null
        };
    }

    private SAPB1OrderDto MapOrderToSAPOrder(Order order)
    {
        return new SAPB1OrderDto
        {
            DocNum = order.OrderNumber,
            CardName = order.CustomerName ?? string.Empty,
            DocDate = order.OrderDate.ToString("yyyy-MM-dd"),
            DocDueDate = order.DeliveryDate?.ToString("yyyy-MM-dd") ?? string.Empty,
            DocStatus = order.Status.ToString(),
            DocTotal = order.TotalAmount,
            Comments = order.Notes ?? string.Empty,
            U_ProjectName = order.ProjectName ?? string.Empty
        };
    }
}
