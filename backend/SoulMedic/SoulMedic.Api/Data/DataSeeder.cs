using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using SoulMedic.Api.Domain.Entities;
using SoulMedic.Api.Domain.Enums;

namespace SoulMedic.Api.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(
            ApplicationDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            await UpgradeLegacyPasswordsAsync(context, passwordHasher);

            if (!await context.Users.AnyAsync() && await context.Patients.AnyAsync() && await context.Specialists.AnyAsync())
            {
                var firstPatient = await context.Patients.FirstAsync();
                var firstSpecialist = await context.Specialists.FirstAsync();

                var patientUser = new User
                {
                    Email = "patient@soulmedic.pl",
                    PasswordHash = string.Empty,
                    Role = UserRole.Patient,
                    PatientId = firstPatient.Id
                };
                patientUser.PasswordHash = passwordHasher.HashPassword(patientUser, "Test123!");

                var specialistUser = new User
                {
                    Email = "specialist@soulmedic.pl",
                    PasswordHash = string.Empty,
                    Role = UserRole.Specialist,
                    SpecialistId = firstSpecialist.Id
                };
                specialistUser.PasswordHash = passwordHasher.HashPassword(specialistUser, "Test123!");

                var authUsers = new List<User> { patientUser, specialistUser };

                context.Users.AddRange(authUsers);
                await context.SaveChangesAsync();
            }

            if (await context.Specialists.AnyAsync())
                return;

            var specializations = new List<Specialization>
            {
                new() { Name = "Psycholog", Description = "Wsparcie psychologiczne, konsultacje i diagnoza psychologiczna." },
                new() { Name = "Psychiatra", Description = "Diagnoza psychiatryczna, leczenie farmakologiczne i konsultacje lekarskie." },
                new() { Name = "Psychoterapeuta", Description = "Terapia indywidualna, długoterminowa praca terapeutyczna i wsparcie emocjonalne." }
            };

            context.Specializations.AddRange(specializations);

            var services = new List<Service>
            {
                new() { Name = "Konsultacja psychologiczna", Description = "Pierwsza konsultacja psychologiczna online lub stacjonarnie." },
                new() { Name = "Diagnoza psychologiczna", Description = "Diagnoza problemów emocjonalnych, stresu, lęku i trudności adaptacyjnych." },
                new() { Name = "Konsultacja psychiatryczna", Description = "Konsultacja lekarska z możliwością omówienia leczenia farmakologicznego." },
                new() { Name = "Kontrola psychiatryczna", Description = "Wizyta kontrolna w trakcie leczenia psychiatrycznego." },
                new() { Name = "Psychoterapia indywidualna", Description = "Regularna sesja psychoterapii indywidualnej." },
                new() { Name = "Psychoterapia par", Description = "Sesja terapeutyczna dla par." },
                new() { Name = "Terapia kryzysowa", Description = "Wsparcie w sytuacjach nagłego kryzysu emocjonalnego." },
                new() { Name = "Konsultacja online", Description = "Zdalna konsultacja przez komunikator wideo." }
            };

            context.Services.AddRange(services);

            var rooms = new List<Room>
            {
                new() { Name = "Gabinet 101", Floor = 1 },
                new() { Name = "Gabinet 102", Floor = 1 },
                new() { Name = "Gabinet 201", Floor = 2 },
                new() { Name = "Gabinet 202", Floor = 2 }
            };

            context.Rooms.AddRange(rooms);

            await context.SaveChangesAsync();

            var psychologId = specializations.First(s => s.Name == "Psycholog").Id;
            var psychiatraId = specializations.First(s => s.Name == "Psychiatra").Id;
            var psychoterapeutaId = specializations.First(s => s.Name == "Psychoterapeuta").Id;

            var specialists = new List<Specialist>();

            var psycholodzy = new[]
            {
                ("Anna", "Kowalska"), ("Piotr", "Zieliński"), ("Agnieszka", "Dąbrowska"), ("Paweł", "Mazur"),
                ("Ewa", "Szymańska"), ("Michał", "Wójcik"), ("Karolina", "Kaczmarek"), ("Tomasz", "Król")
            };

            var psychiatrzy = new[]
            {
                ("Marta", "Wiśniewska"), ("Tomasz", "Kamiński"), ("Karolina", "Lis"), ("Adam", "Grabowski"),
                ("Monika", "Pawlak"), ("Robert", "Michalski"), ("Joanna", "Wróbel"), ("Krzysztof", "Nowicki")
            };

            var terapeuci = new[]
            {
                ("Jan", "Nowak"), ("Katarzyna", "Lewandowska"), ("Michał", "Wójcik"), ("Natalia", "Kamińska"),
                ("Barbara", "Cieślak"), ("Marcin", "Jankowski"), ("Aleksandra", "Piotrowska"), ("Łukasz", "Sikora")
            };

            for (int i = 0; i < 8; i++)
            {
                specialists.Add(new Specialist
                {
                    FirstName = psycholodzy[i].Item1,
                    LastName = psycholodzy[i].Item2,
                    Email = $"psycholog{i + 1}@soulmedic.pl",
                    PhoneNumber = $"50010010{i}",
                    SpecializationId = psychologId,
                    Bio = "Psycholog wspierający pacjentów w radzeniu sobie ze stresem, lękiem i trudnościami emocjonalnymi.",
                    ProfilePictureUrl = $"/images/psycholodzy/zdj_psycholog{i + 1}.png"
                });

                specialists.Add(new Specialist
                {
                    FirstName = psychiatrzy[i].Item1,
                    LastName = psychiatrzy[i].Item2,
                    Email = $"psychiatra{i + 1}@soulmedic.pl",
                    PhoneNumber = $"50020010{i}",
                    SpecializationId = psychiatraId,
                    Bio = "Lekarz psychiatra zajmujący się diagnozą, leczeniem farmakologicznym oraz kontrolą przebiegu terapii.",
                    ProfilePictureUrl = $"/images/psychiatrzy/zdj_psychiatra{i + 1}.png"
                });

                specialists.Add(new Specialist
                {
                    FirstName = terapeuci[i].Item1,
                    LastName = terapeuci[i].Item2,
                    Email = $"terapeuta{i + 1}@soulmedic.pl",
                    PhoneNumber = $"50030010{i}",
                    SpecializationId = psychoterapeutaId,
                    Bio = "Psychoterapeuta prowadzący terapię indywidualną, terapię par oraz wsparcie w kryzysie.",
                    ProfilePictureUrl = $"/images/terapeuci/zdj_terapeuta{i + 1}.png"
                });
            }

            context.Specialists.AddRange(specialists);
            await context.SaveChangesAsync();



            var specialistServices = new List<SpecialistService>();

            foreach (var specialist in specialists)
            {
                if (specialist.SpecializationId == psychologId)
                {
                    AddSpecialistService(specialist, "Konsultacja psychologiczna", 50, 180);
                    AddSpecialistService(specialist, "Diagnoza psychologiczna", 60, 220);
                    AddSpecialistService(specialist, "Konsultacja online", 50, 160);
                }

                if (specialist.SpecializationId == psychiatraId)
                {
                    AddSpecialistService(specialist, "Konsultacja psychiatryczna", 45, 280);
                    AddSpecialistService(specialist, "Kontrola psychiatryczna", 30, 200);
                    AddSpecialistService(specialist, "Konsultacja online", 45, 250);
                }

                if (specialist.SpecializationId == psychoterapeutaId)
                {
                    AddSpecialistService(specialist, "Psychoterapia indywidualna", 50, 200);
                    AddSpecialistService(specialist, "Psychoterapia par", 75, 300);
                    AddSpecialistService(specialist, "Terapia kryzysowa", 60, 230);
                }
            }

            context.SpecialistServices.AddRange(specialistServices);
            await context.SaveChangesAsync();

            var patients = new List<Patient>
            {
                new()
                {
                 FirstName = "Marek",
                 LastName = "Nowak",
                 Gender = Gender.Male,
                 DateOfBirth = new DateTime(1994, 4, 12),
                 Email = "marek.nowak@test.pl",
                 PhoneNumber = "600100100",
                 Address = "Lublin, ul. Lipowa 12"
                },

                new()
                {
                FirstName = "Julia",
                LastName = "Kowalczyk",
                 Gender = Gender.Female,
                    DateOfBirth = new DateTime(1998, 9, 3),
                Email = "julia.kowalczyk@test.pl",
                 PhoneNumber = "600100101",
                Address = "Warszawa, ul. Prosta 8"
                },

                new()
                {
                FirstName = "Adam",
                LastName = "Wiśniewski",
                Gender = Gender.Male,
                DateOfBirth = new DateTime(1988, 1, 20),
                 Email = "adam.w@test.pl",
                PhoneNumber = "600100102",
                Address = "Kraków, ul. Długa 5"
                },

                new()
                {
                    FirstName = "Natalia",
                 LastName = "Mazur",
                 Gender = Gender.Female,
                 DateOfBirth = new DateTime(2001, 6, 17),
                    Email = "natalia.mazur@test.pl",
                PhoneNumber = "600100103",
                 Address = "Rzeszów, ul. Zielona 22"
                },

                new()
                 {
                 FirstName = "Tomasz",
                 LastName = "Lewicki",
                 Gender = Gender.Male,
                 DateOfBirth = new DateTime(1979, 11, 2),
                 Email = "tomasz.lewicki@test.pl",
                 PhoneNumber = "600100104",
                Address = "Lublin, ul. Główna 44"
                }
            };

            context.Patients.AddRange(patients);
            await context.SaveChangesAsync();

            var patientUser = new User
            {
                Email = "patient@soulmedic.pl",
                PasswordHash = string.Empty,
                Role = UserRole.Patient,
                PatientId = patients[0].Id
            };
            patientUser.PasswordHash = passwordHasher.HashPassword(patientUser, "Test123!");

            var specialistUser = new User
            {
                Email = "specialist@soulmedic.pl",
                PasswordHash = string.Empty,
                Role = UserRole.Specialist,
                SpecialistId = specialists[0].Id
            };
            specialistUser.PasswordHash = passwordHasher.HashPassword(specialistUser, "Test123!");

            var users = new List<User>
            {
                patientUser,
                specialistUser
            };

            context.Users.AddRange(users);
            await context.SaveChangesAsync();

            var availabilitySlots = new List<AvailabilitySlot>();
            var today = DateTime.Today.AddDays(1).AddHours(9);

            foreach (var specialist in specialists)
            {
                for (int day = 0; day < 5; day++)
                {
                    availabilitySlots.Add(new AvailabilitySlot
                    {
                        SpecialistId = specialist.Id,
                        StartTime = today.AddDays(day),
                        EndTime = today.AddDays(day).AddMinutes(50)
                    });

                    availabilitySlots.Add(new AvailabilitySlot
                    {
                        SpecialistId = specialist.Id,
                        StartTime = today.AddDays(day).AddHours(2),
                        EndTime = today.AddDays(day).AddHours(2).AddMinutes(50)
                    });

                    availabilitySlots.Add(new AvailabilitySlot
                    {
                        SpecialistId = specialist.Id,
                        StartTime = today.AddDays(day).AddHours(4),
                        EndTime = today.AddDays(day).AddHours(4).AddMinutes(50)
                    });
                }
            }

            context.AvailabilitySlots.AddRange(availabilitySlots);
            await context.SaveChangesAsync();

            var firstSlots = availabilitySlots.Take(5).ToList();
            var appointments = new List<Appointment>();

            for (int i = 0; i < firstSlots.Count; i++)
            {
                var slot = firstSlots[i];
                var specialistService = specialistServices.First(ss => ss.SpecialistId == slot.SpecialistId);

                slot.IsAvailable = false;

                appointments.Add(new Appointment
                {
                    PatientId = patients[i].Id,
                    SpecialistServiceId = specialistService.Id,
                    AvailabilitySlotId = slot.Id,
                    RoomId = rooms[i % rooms.Count].Id,

                    
                    Form = AppointmentForm.VideoCall,
                    Status = AppointmentStatus.Scheduled
                });
            }

            context.Appointments.AddRange(appointments);
            await context.SaveChangesAsync();

            var notes = appointments.Take(3).Select((appointment, index) => new AppointmentNote
            {
                AppointmentId = appointment.Id,
                Content = $"Notatka testowa z wizyty numer {index + 1}. Pacjent zgłasza trudności emocjonalne i potrzebuje dalszej obserwacji."
            }).ToList();

            var recommendations = appointments.Take(3).Select((appointment, index) => new AppointmentRecommendation
            {
                AppointmentId = appointment.Id,
                Content = $"Rekomendacja testowa numer {index + 1}: kontynuacja pracy terapeutycznej oraz obserwacja objawów."
            }).ToList();

            context.AppointmentNotes.AddRange(notes);
            context.AppointmentRecommendations.AddRange(recommendations);

            await context.SaveChangesAsync();

            void AddSpecialistService(Specialist specialist, string serviceName, int duration, decimal price)
            {
                var service = services.First(s => s.Name == serviceName);

                specialistServices.Add(new SpecialistService
                {
                    SpecialistId = specialist.Id,
                    ServiceId = service.Id,
                    DurationInMinutes = duration,
                    Price = price
                });
            }
        }

        private static async Task UpgradeLegacyPasswordsAsync(
            ApplicationDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            var users = await context.Users.ToListAsync();
            var changed = false;

            foreach (var user in users.Where(user => !IsIdentityPasswordHash(user.PasswordHash)))
            {
                user.PasswordHash = passwordHasher.HashPassword(user, user.PasswordHash);
                changed = true;
            }

            if (changed)
            {
                await context.SaveChangesAsync();
            }
        }

        private static bool IsIdentityPasswordHash(string value)
        {
            try
            {
                var decoded = Convert.FromBase64String(value);
                return decoded.Length > 0 && decoded[0] is 0x00 or 0x01;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
