namespace ClinicBook.Api.DTOs.Doctors;

public class DoctorResponseDto
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Specialization { get; set; } = string.Empty;

    public decimal ConsultationFee { get; set; }

    public string Address { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
