using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicManagementSystem.DataSeeding
{
    public class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext, string filesPath, ILogger logger, CancellationToken ct = default)
        {
            if(! await dbContext.Clinics.AnyAsync(ct))
            {
                var clinics = LoadFromJson<Clinic>(filesPath, "clinics.json");
                dbContext.Clinics.AddRange(clinics);
                logger.LogInformation($"{clinics.Count} Clinics Seeded Successfully.");
            }

            if (!await dbContext.Doctors.AnyAsync(ct))
            {
                var doctors = LoadFromJson<Doctor>(filesPath, "doctors.json");
                dbContext.Doctors.AddRange(doctors);
                logger.LogInformation($"{doctors.Count} Doctors Seeded Successfully.");
            }

            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(ct);
        }

        private static List<T> LoadFromJson<T>(string folder, string fileName)
        {
            var filePath = Path.Combine(folder, fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Sedding file {filePath} not found!");

            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
            ;
        }
    }
}
