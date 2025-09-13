namespace ADOTTA.Backend.Shared.DTOs.SAP;

public class SAPB1ConfigurationDto
{
    public string BaseUrl { get; set; } = string.Empty;
    public string CompanyDB { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int Timeout { get; set; } = 30000;
    public bool UseServiceLayer { get; set; } = true;
    public bool UseODBC { get; set; } = false;
    public string? ODBCConnectionString { get; set; }
}

public class SAPB1SessionDto
{
    public string SessionId { get; set; } = string.Empty;
    public string RouteId { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public string CompanyDB { get; set; } = string.Empty;
}

public class SAPB1CustomerDto
{
    public string CardCode { get; set; } = string.Empty;
    public string CardName { get; set; } = string.Empty;
    public string CardType { get; set; } = string.Empty;
    public string Phone1 { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string VatNum { get; set; } = string.Empty;
    public string FederalTaxID { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string Block { get; set; } = string.Empty;
    public List<SAPB1BPAddressDto> BPAddresses { get; set; } = new();
    public List<SAPB1ContactEmployeeDto> ContactEmployees { get; set; } = new();
    public string CreateDate { get; set; } = string.Empty;
    public string UpdateDate { get; set; } = string.Empty;
}

public class SAPB1BPAddressDto
{
    public string AddressName { get; set; } = string.Empty;
    public string AddressType { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
}

public class SAPB1ContactEmployeeDto
{
    public string Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string E_Mail { get; set; } = string.Empty;
    public string Phone1 { get; set; } = string.Empty;
    public string Phone2 { get; set; } = string.Empty;
}

public class SAPB1ProjectDto
{
    public string ProjectCode { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string U_CustomerCode { get; set; } = string.Empty;
    public string U_CustomerName { get; set; } = string.Empty;
    public string U_LocationCity { get; set; } = string.Empty;
    public string U_LocationCountry { get; set; } = string.Empty;
    public string U_GlobalStatus { get; set; } = string.Empty;
    public int U_CountdownWeeks { get; set; }
    public string U_Description { get; set; } = string.Empty;
    public string U_StartDate { get; set; } = string.Empty;
    public string U_EndDate { get; set; } = string.Empty;
    public decimal U_Budget { get; set; }
    public decimal U_ActualCost { get; set; }
    public int U_Progress { get; set; }
    public string U_ProjectManager { get; set; } = string.Empty;
    public int U_TeamId { get; set; }
    public string U_Notes { get; set; } = string.Empty;
    public string Active { get; set; } = string.Empty;
    public string CreateDate { get; set; } = string.Empty;
    public string UpdateDate { get; set; } = string.Empty;
}

public class SAPB1MaterialDto
{
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string ItemDescription { get; set; } = string.Empty;
    public string ItemGroup { get; set; } = string.Empty;
    public string UoMGroupEntry { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal OnHand { get; set; }
    public decimal MinStock { get; set; }
    public string SupplierCatalogNo { get; set; } = string.Empty;
    public string LeadTime { get; set; } = string.Empty;
    public string WarehouseLocation { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string Valid { get; set; } = string.Empty;
    public string CreateDate { get; set; } = string.Empty;
    public string UpdateDate { get; set; } = string.Empty;
}

public class SAPB1OrderDto
{
    public string DocEntry { get; set; } = string.Empty;
    public string DocNum { get; set; } = string.Empty;
    public string CardCode { get; set; } = string.Empty;
    public string CardName { get; set; } = string.Empty;
    public string DocDate { get; set; } = string.Empty;
    public string DocDueDate { get; set; } = string.Empty;
    public string DocStatus { get; set; } = string.Empty;
    public decimal DocTotal { get; set; }
    public string Comments { get; set; } = string.Empty;
    public string U_ProjectCode { get; set; } = string.Empty;
    public string U_ProjectName { get; set; } = string.Empty;
    public List<SAPB1OrderItemDto> DocumentLines { get; set; } = new();
    public string CreateDate { get; set; } = string.Empty;
    public string UpdateDate { get; set; } = string.Empty;
}

public class SAPB1OrderItemDto
{
    public string ItemCode { get; set; } = string.Empty;
    public string ItemDescription { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public decimal DeliveredQuantity { get; set; }
    public decimal RemainingQuantity { get; set; }
}

public class SAPB1SyncResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int RecordsProcessed { get; set; }
    public int RecordsCreated { get; set; }
    public int RecordsUpdated { get; set; }
    public int RecordsSkipped { get; set; }
    public List<string> Errors { get; set; } = new();
    public DateTime SyncDate { get; set; } = DateTime.UtcNow;
}
