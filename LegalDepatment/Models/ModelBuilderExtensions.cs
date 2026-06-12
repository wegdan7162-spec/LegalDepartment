using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using System.Xml;

namespace LegalDepatment.Models
{
    public static class ModelBuilderExtensions
    {
       
            public static void Seed(this ModelBuilder modelBuilder)

            {
                modelBuilder.Entity<SiteInfo>().HasData(
                      new SiteInfo()
                      {
                          Id = Guid.Parse("bd907d6f-2617-4b15-86a2-aacd26573649"),
                          Name = "الادارة القانونية",
                          Activity = "منظومة الادارة القانونية",
                          About = "منظومة إدارة قانونية متكاملة تُعنى بإدارة ومتابعة القضاياالمرفوعة أمام المحاكم الجزئية والاستئنافية والعليا، مع تنظيم وتنفيذ حجوزات المصارف بكفاءة واتعاب ادارة القضايا بدقة عالية",
                          Created = Convert.ToDateTime("1/12/2025")
                      });

                modelBuilder.Entity<Contact>().HasData(
                  new Contact()
                  {
                      Id = Guid.Parse("c6133ca8-fb15-481a-98fb-5b3b9836cf9b"),
                      Email = "LegalDepartment@gmail.com",
                      Phone = "00218214444178",
                      Facebook = "LegalDepartment Facebook",
                      Twitter = "LegalDepartment Twitter",
                      Instagram = "LegalDepartment Instagram",
                      Created = Convert.ToDateTime("2025-12-1 ")

                  });
                modelBuilder.Entity<SiteState>().HasData(
                 new SiteState()
                 {
                     Id = Guid.Parse("832b2f46-984b-4273-8384-897c1bb33904"),
                     State = true,
                     ClosingMessage = " الموقع مغلق لغرض تطويروصيانة",
                     Created = Convert.ToDateTime("2025-10-10 ")

                 });

                //--------------------Roles-----------------------------

                var progRoleId = "2cdc7bbd-550b-4fa5-87c7-4d8cf0683bea";
                var programmerId = "a1b495e6-dcb6-4763-9994-a4d74b93105c";
                var concurrencyStampRole = "a1404a92-2514-4989-8c46-5922377cb2d0";
                var concurrencyStampUser = "f67b0714-171b-6b5f-a433-817a40f3041d";
                var SecurityStamp = "1d4afc4a-ef8a-4e5e-a09a-7ee028521e41";


                modelBuilder.Entity<IdentityRole>().HasData(
                    new IdentityRole
                    {
                        Id = progRoleId,
                        Name = "Prog",
                        NormalizedName = "Prog".ToUpper(),
                        ConcurrencyStamp = concurrencyStampRole
                    }
                );

                //-------------------Programmer-----------------------------

                 string programmerName = "Programmer@Gmail.com";
                //string programmerName = "Programmer@ly.com";
                // وقفت الكود لين انزل المستخدم//
                //////////var Programmer = new ApplicationUser
                //////////{
                //////////    Id = programmerId,
                //////////    UserName = programmerName,
                //////////    NormalizedUserName = programmerName.ToUpper(),
                //////////    Email = programmerName,
                //////////    NormalizedEmail = programmerName.ToUpper(),
                //////////    EmailConfirmed = true,
                //////////    PhoneNumberConfirmed = true,
                //////////    LockoutEnabled = true,
                //////////    SecurityStamp = SecurityStamp,
                //////////    ConcurrencyStamp = concurrencyStampUser,
                //////////    //CreatedDate = DateTime.UtcNow,
                //////////    CreatedDate = Convert.ToDateTime("1/1/2025"),
                //////////    Age = 0,
                //////////    //هذا الهاش الخاص بالباسوورد 111
                //////////    PasswordHash = "AQAAAAIAAYagAAAAENggG9+6Z01XNeB9YmF/XmQybN3d/MpCrkCkJ58k03l2udJQx0IaIujsHHxHRpulzQ=="
                //////////};

                //////////modelBuilder.Entity<ApplicationUser>().HasData(Programmer);


                ////////////-------------Add User to Role--------------------
                //////////modelBuilder.Entity<IdentityUserRole<string>>().HasData(
                //////////    new IdentityUserRole<string>
                //////////    {
                //////////        RoleId = progRoleId,
                //////////        UserId = programmerId
                //////////    });
                //-----------------------------------------------------


            }

        }
    }
