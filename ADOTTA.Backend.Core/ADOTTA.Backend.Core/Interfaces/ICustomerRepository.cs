using ADOTTA.Backend.Core.Models;

namespace ADOTTA.Backend.Core.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByEmailAsync(string email);
    Task<IEnumerable<Customer>> SearchAsync(string searchTerm);
}
