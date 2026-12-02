using Database.Context;
using Database.Entities;
using Helpers.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Model.Dtos.Responses.Employee;
using Model.Utilities;
using Services.Interfaces;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace Services.Services
{
    public class SecretSantaService : ISecretSantaService
    {
        private readonly SSContext _context;
        private readonly UserManager<User> _userManager;
        public SecretSantaService(SSContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public async Task<EmployeeCreatedAccountsResponse> GenerateSecretSantaPairsAsync(IFormFile file)
        {
            var employeeAccounts = await CreateEmployeeAccounts(file);

            if (employeeAccounts.TotalEmployeesInFile != employeeAccounts.Employees.Count)
            {
                throw new UserException("Not all employee accounts were created successfully");
            }

            if (employeeAccounts.TotalEmployeesInFile < 2)
            {
                throw new UserException("At least two employees are required for secret santa");
            }

            var employees = employeeAccounts.Employees.ToList();

            var previousList = await _context.SecretSantaLists
                .AsNoTracking()
                .Include(x => x.Pairs)
                .Where(x => x.CreatedAt.Date == DateTime.Today)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();

            var previousPairs = previousList?.Pairs
                .Select(x => (x.GiverId, x.ReceiverId))
                .ToHashSet();

            const int maxAttempts = 100;

            var pairs = new List<SecretSantaPair>();

            bool isDifferent = false;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                pairs = GeneratePairs(employees);

                if (previousPairs == null ||
                    !previousPairs.SetEquals(pairs.Select(x => (x.GiverId, x.ReceiverId))))
                {
                    isDifferent = true;
                    break;
                }

                if (employees.Count == 2)
                {
                    break;
                }
            }

            if (!isDifferent)
            {
                throw new UserException("Unable to generate a different combination of pairs, try again later");
            }

            var secretSantaList = new SecretSantaList
            {
                CreatedAt = DateTime.Now,
                Pairs = pairs
            };

            _context.SecretSantaLists.Add(secretSantaList);

            await _context.SaveChangesAsync();

            var result = new EmployeeCreatedAccountsResponse
            {
                SecretSantaListId = secretSantaList.Id,
                Employees = employees
            };

            return result;
        }

        public async Task<(int TotalEmployees, int TotalGeneratedLists)> GetAdminDashboardStatsAsync()
        {
            int secretSantaListsCount = await _context.SecretSantaLists.CountAsync();
            int employeesCount = await _context.Employees.CountAsync();

            return (employeesCount, secretSantaListsCount);
        }

        private async Task<EmployeeCreatedAccountsResponse> CreateEmployeeAccounts(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new UserException("File is empty");

            if (Path.GetExtension(file.FileName).ToLowerInvariant() != ".txt")
                throw new UserException("Invalid TXT file");

            using var reader = new StreamReader(file.OpenReadStream());

            var response = new EmployeeCreatedAccountsResponse();

            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();

                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                response.TotalEmployeesInFile++;

                var parts = line.Trim().Split(' ', 2);

                if (parts.Length != 2)
                {
                    throw new UserException("Some records do not have a full name in the correct format");
                }

                var firstName = parts[0].Trim();
                var lastName = parts[1].Trim();

                var userName = Regex
                    .Replace($"{firstName}_{lastName}".Trim(), @"\s+", "_")
                    .ToLowerInvariant();

                var userAccount = await _userManager.FindByNameAsync(userName);

                if (userAccount != null)
                {
                    response.EmployeesWithAccounts++;

                    var employee = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == userAccount.Id);

                    response.Employees.Add(new Model.Entities.Employee
                    {
                        Id = employee.Id
                    });

                    continue;
                }

                var password = GeneratePassword();

                var user = new User
                {
                    FirstName = firstName,
                    LastName = lastName,
                    UserName = userName
                };

                var newUser = await _userManager.CreateAsync(user, password);

                if (newUser.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Employee");

                    var employee = new Database.Entities.Employee
                    {
                        FullName = $"{firstName} {lastName}",
                        UserId = user.Id
                    };

                    _context.Employees.Add(employee);
                    await _context.SaveChangesAsync();

                    response.Employees.Add(new Model.Entities.Employee
                    {
                        Id = employee.Id,
                        FullName = $"{firstName} {lastName}",
                        Password = password,
                        UserId = user.Id,
                        UserName = userName
                    });
                }
            }

            return response;
        }
        private List<SecretSantaPair> GeneratePairs(List<Model.Entities.Employee> employees)
        {
            employees.Shuffle();

            var usedReceivers = new HashSet<int>();
            var pairs = new List<SecretSantaPair>();

            foreach (var giver in employees)
            {
                var availableReceivers = employees
                    .Where(e => e.Id != giver.Id)
                    .Where(e => !usedReceivers.Contains(e.Id))
                    .ToList();

                availableReceivers.Shuffle();

                var receiver = availableReceivers.FirstOrDefault();

                if (receiver != null)
                    usedReceivers.Add(receiver.Id);

                pairs.Add(new SecretSantaPair
                {
                    GiverId = giver.Id,
                    ReceiverId = receiver?.Id
                });
            }

            return pairs;
        }
        private string GeneratePassword()
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

            return RandomNumberGenerator.GetString(choices: chars, length: 6);
        }
    }
}
