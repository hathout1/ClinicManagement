namespace ClinicManagementSystem.DTOs.Clinics
{
    public class UpdateClinicDto
    {
        public string Name { get; set; } = default!;
        public string Specialty { get; set; } = default!;
        public string Location { get; set; } = default!;
        public string Phone { get; set; } = default!;
    }
}
