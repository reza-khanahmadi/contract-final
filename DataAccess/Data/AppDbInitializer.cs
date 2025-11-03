using DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Data
{
    public class AppDbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await context.Database.MigrateAsync();

            if (!context.Departments.Any())
            {
                var department = new List<Department>
                {
                    new Department
                    {
                        Id= "1084d447-a11d-478f-b5f7-13ab53c49ff1",
                        DepartmentName= "فناوری اطلاعات",
                    },
                    new Department
                    {
                        Id= "1f6f79d2-11c7-492b-a517-c88900149593",
                        DepartmentName= "حسابرسی داخلی",
                    },
                    new Department
                    {
                        Id= "24061735-e23a-480a-b3bf-af5c0badeed1",
                        DepartmentName= "مدیریت تحلیل"
                    },
                    new Department
                    {
                        Id= "3a32d5f9-20a4-44af-8a7a-88ac11d3a681",
                        DepartmentName= "مدیریت مالی و اجرایی صندوق‌های سرمایه‌گذاری",
                    },
                    new Department
                    {
                        Id= "4062a375-de8b-4914-8a64-7cab5bddf899",
                        DepartmentName= "مدیریت"
                    },
                    new Department
                    {
                        Id= "4d1dcad9-f3ed-4c6f-9f49-41692e020aa2",
                        DepartmentName= "بازاریابی و فروش",
                    },
                    new Department
                    {
                        Id= "4eda953c-f565-4dd0-ae47-381b8886e55f",
                        DepartmentName= "خدمات مشاوره مالی",
                    },
                    new Department
                    {
                        Id= "738ad692-b038-46df-89c0-02cb4720f2af",
                        DepartmentName= "سرمایه‌گذاری و بازارگردانی",
                    },
                    new Department
                    {
                        Id= "8648168b-dbcb-4cc4-88b1-f00a14b762d8",
                        DepartmentName= "مالی"
                    },
                    new Department
                    {
                        Id= "8a7fd26e-1244-4653-bf3c-34e86ea440b1",
                        DepartmentName= "ارتباط با مشتریان - CRM",
                    },
                    new Department
                    {
                        Id= "8d029600-3a87-4446-a379-5a299763289f",
                        DepartmentName= "حقوقی و قراردادها",
                    },
                    new Department
                    {
                        Id= "b60950aa-6ba2-46c5-b582-92a8d55f9e31",
                        DepartmentName= "سیستم‌ها و روش‌ها",
                    },
                    new Department
                    {
                        Id= "dc21a982-c2a7-42e5-bfb1-4fa3d50f0221",
                        DepartmentName= "مدیریت دارایی‌ها",
                    },
                    new Department
                    {
                        Id="dd56e238-1fe4-4125-82ca-bb89ce082423",
                        DepartmentName= "اداری و منابع انسانی",
                    },
                    new Department
                    {
                        Id= "e23efa9b-2ae3-493f-b2e4-de74a5a1eae0",
                        DepartmentName= "توسعه بازار",
                    },
                    new Department
                    {
                        Id= "e8b76c5f-db49-4c53-bf73-a89cd5f71617",
                        DepartmentName= "تأمین مالی داخلی",
                    },
                    new()
                    {
                        Id= "b209f810-d636-41f2-8b81-b2d5404a5eac",
                        DepartmentName= "مهندسی مالی و مدیریت ریسک"
                    },
                    new()
                    {
                        Id= "c9e961c4-7d8a-491c-97d5-155f9f7be69c",
                        DepartmentName= "سایر"
                    },
                    new()
                    {
                        Id= "aad23860-614f-4f19-9340-f68262856fe4",
                        DepartmentName= "تجهیز منابع مالی"
                    },

                };
                context.Departments.AddRange(department);
            }


            if (!context.Users.Any())
            {
                var user = new AppUser
                {
                    Id = "f7856aa1-a7de-485a-92ec-ea48472211f9",
                    FirstName = "رضا",
                    LastName = "خان احمدی",
                    DepartmentId = "1084d447-a11d-478f-b5f7-13ab53c49ff1",
                    PersonnelId = "100137",
                    UserName = "100137",
                    NormalizedEmail = "100137",
                    NormalizedUserName= "100137",
                    Email = "100137",
                    IsActive = true,
                    PasswordHash = "AQAAAAIAAYagAAAAEIXQ4MSwmOX0hRelfBTlH1eRiDM29cZGIo5IB6kDGwEH+HIYIv+RsplHOgXQaJctcA==",
                };
                context.Users.AddRange(user);
            }


            if (!context.Roles.Any())
            {
                var roles = new List<IdentityRole>
                {
                    new()
                    {
                        Id= "68521f2b-a9bc-4e8c-a829-8f6fc8a7810a",
                        Name = "SuperAdmin",
                        NormalizedName = "SUPERADMIN"
                    },
                    new()
                    {
                        Id= "51bbf1de-86da-49d5-b79b-ca2bc4226e5e",
                        Name = "User",
                        NormalizedName = "USER"
                    },
                    new()
                    {
                        Id= "08c2c0ab-2a26-449f-bcf9-c9dbcc7c3eb5",
                        Name = "Admin",
                        NormalizedName = "ADMIN"
                    }
                };

                context.Roles.AddRange(roles);
            }

            //if (!context.UserRoles.Any())
            //{
            //    var userRoles=new List<IdentityUserRole>
            //    {

            //    }
            //}

            //if (!context)
            //{

            //}

            //if (!context)
            //{

            //}


            await context.SaveChangesAsync();
        }
    }
}
