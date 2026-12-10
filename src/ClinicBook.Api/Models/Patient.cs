using System.ComponentModel.DataAnnotations;
using ClinicBook.Api.Common.Validation;

namespace ClinicBook.Api.Models;

public class Patient
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Patient name is required.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Patient name must be between 2 and 100 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [EthiopianPhoneNumber]
    public string PhoneNumber { get; set; } = string.Empty;
}
