namespace ADOTTA.Backend.Shared.Constants;

public static class ApiConstants
{
    public const string API_VERSION = "v1";
    public const string API_PREFIX = "api";
    
    // Pagination
    public const int DEFAULT_PAGE_SIZE = 20;
    public const int MAX_PAGE_SIZE = 100;
    
    // Cache Keys
    public const string CACHE_KEY_USERS = "users";
    public const string CACHE_KEY_CUSTOMERS = "customers";
    public const string CACHE_KEY_PROJECTS = "projects";
    public const string CACHE_KEY_MATERIALS = "materials";
    public const string CACHE_KEY_ORDERS = "orders";
    public const string CACHE_KEY_TEAMS = "teams";
    public const string CACHE_KEY_LOOKUPS = "lookups";
    
    // Cache Duration (in minutes)
    public const int CACHE_DURATION_SHORT = 5;
    public const int CACHE_DURATION_MEDIUM = 30;
    public const int CACHE_DURATION_LONG = 120;
    
    // File Upload
    public const int MAX_FILE_SIZE = 10 * 1024 * 1024; // 10MB
    public const string ALLOWED_FILE_EXTENSIONS = ".pdf,.doc,.docx,.xls,.xlsx,.jpg,.jpeg,.png,.gif";
    
    // SAP B1
    public const string SAP_B1_SESSION_COOKIE = "B1SESSION";
    public const string SAP_B1_ROUTE_ID_COOKIE = "ROUTEID";
    
    // Audit
    public const string AUDIT_SOURCE_API = "API";
    public const string AUDIT_SOURCE_SAP_B1 = "SAP_B1";
}
