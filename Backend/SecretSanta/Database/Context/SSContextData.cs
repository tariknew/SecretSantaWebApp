using Database.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Database.Context
{
    public partial class SSContext
    {
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
            //IdentityUsers
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                UserName = "tariks",
                NormalizedUserName = "TARIKS",
                FirstName = "Tarik",
                LastName = "Smajlovic",
                Email = "test@test.com",
                NormalizedEmail = "TEST@TEST.COM",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAEAACcQAAAAEJUkMFSXrboURChAEJiqUu1pLXzvH61yPUTqsdQk0P+6c4XkL24mAg4uTtrs2BdHsA==", // Password = test
                SecurityStamp = "d3a50ebf-5215-4039-9e5e-134405f033a6",
                ConcurrencyStamp = "f8761f6c-a02d-4e48-81da-95585f418954",
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = false,
                LockoutEnabled = true,
                AccessFailedCount = 0
            },
            new User
            {
                Id = 2,
                UserName = "perop",
                NormalizedUserName = "PEROP",
                FirstName = "Pero",
                LastName = "Peric",
                Email = "test@test.com",
                NormalizedEmail = "TEST@TEST.COM",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAEAACcQAAAAEJUkMFSXrboURChAEJiqUu1pLXzvH61yPUTqsdQk0P+6c4XkL24mAg4uTtrs2BdHsA==", // Password = test
                SecurityStamp = "d3a50ebf-5215-4039-9e5e-134405f033a6",
                ConcurrencyStamp = "f8761f6c-a02d-4e48-81da-95585f418954",
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = false,
                LockoutEnabled = true,
                AccessFailedCount = 0
            },
            new User
            {
                Id = 3,
                UserName = "testa",
                NormalizedUserName = "TESTA",
                FirstName = "Test",
                LastName = "Test",
                Email = "test@test.com",
                NormalizedEmail = "TEST@TEST.COM",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAEAACcQAAAAEJUkMFSXrboURChAEJiqUu1pLXzvH61yPUTqsdQk0P+6c4XkL24mAg4uTtrs2BdHsA==", // Password = test
                SecurityStamp = "d3a50ebf-5215-4039-9e5e-134405f033a6",
                ConcurrencyStamp = "f8761f6c-a02d-4e48-81da-95585f418954",
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = false,
                LockoutEnabled = true,
                AccessFailedCount = 0
            });

            //Roles
            modelBuilder.Entity<IdentityRole<int>>().HasData(new IdentityRole<int>
            {
                Id = 1,
                Name = "Administrator",
                NormalizedName = "ADMINISTRATOR",
                ConcurrencyStamp = "1954fd8e-8fe0-48e9-836c-2cdcccf89ef0"
            },
            new IdentityRole<int>
            {
                Id = 2,
                Name = "Employee",
                NormalizedName = "EMPLOYEE",
                ConcurrencyStamp = "31d72aba-bc66-414c-979b-ed57c9a247b0"
            },
            new IdentityRole<int>
            {
                Id = 3,
                Name = "Test",
                NormalizedName = "TEST",
                ConcurrencyStamp = "31d72aba-bc66-414c-979b-ed57c9a247b0"
            });

            //UserRoles
            modelBuilder.Entity<IdentityUserRole<int>>().HasData(new IdentityUserRole<int>
            {
                RoleId = 1,
                UserId = 1
            },
            new IdentityUserRole<int>
            {
                RoleId = 2,
                UserId = 2
            },
            new IdentityUserRole<int>
            {
                RoleId = 3,
                UserId = 3
            });

            //Employees
            modelBuilder.Entity<Employee>().HasData(new Employee
            {
                Id = 1,
                FullName = "Tarik Smajlovic",
                UserId = 1
            },
            new Employee
            {
                Id = 2,
                FullName = "Pero Peric",
                UserId = 2
            },
            new Employee
            {
                Id = 3,
                FullName = "Test Test",
                UserId = 3
            });
        }
    }
}
