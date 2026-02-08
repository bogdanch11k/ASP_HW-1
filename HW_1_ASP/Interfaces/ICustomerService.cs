using HW_1_ASP.Models;

namespace HW_1_ASP.Interfaces;

public interface ICustomerService
{
    Task<IEnumerable<Customer>> GetAllSortedByNameAsync();
    Task<Customer> GetByIdAsync(int id);
    Task<IEnumerable<Customer>> GetBornAfter2000Async();
    Task AddAsync(Customer customer);
    Task DeleteAsync(int id);
    Task UpdateAsync(Customer customer);
    
    Task UpdateBirthYearAsync(int id, int birthYear);
    Task DeleteManyAsync(List<int> ids);
    Task<IEnumerable<string>> GetUniqueNamesAsync();
}