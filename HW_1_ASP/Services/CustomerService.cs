using Microsoft.EntityFrameworkCore;
using HW_1_ASP.Contexts;
using HW_1_ASP.Interfaces;
using HW_1_ASP.Models;

namespace HW_1_ASP.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllSortedByNameAsync()
        {
            return await _context.Customers
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Customer>> GetBornAfter2000Async()
        {
            return await _context.Customers
                .Where(c => c.birthYear > 2000)
                .ToListAsync();
        }

        public async Task AddAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(Customer customer)
        {
            var existing = await _context.Customers.FindAsync(customer.Id);
            if (existing != null)
            {
                existing.Name = customer.Name;
                existing.Surname = customer.Surname;
                existing.Email = customer.Email;
                existing.birthYear = customer.birthYear;
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateBirthYearAsync(int id, int newYear)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                customer.birthYear = newYear;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteManyAsync(List<int> ids)
        {
            var customersToDelete = await _context.Customers
                .Where(c => ids.Contains(c.Id))
                .ToListAsync();

            if (customersToDelete.Any())
            {
                _context.Customers.RemoveRange(customersToDelete);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<string>> GetUniqueNamesAsync()
        {
            return await _context.Customers
                .Select(c => c.Name)
                .Distinct()
                .ToListAsync();
        }
    }
}