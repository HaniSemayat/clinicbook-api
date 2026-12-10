using System.ComponentModel.DataAnnotations;

namespace ClinicBook.Api.Common.Validation;

public class EthiopianPhoneNumberAttribute : ValidationAttribute
{
    private const string PhonePattern =
        @"^(?:(?:09|07)\d{8}|\+251[79]\d{8})$";

    public EthiopianPhoneNumberAttribute()
    {
        ErrorMessage = "Enter a valid Ethiopian phone number (09..., 07..., +2519..., or +2517...).";
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
            return false;

        if (value is not string phoneNumber)
            return false;

        return System.Text.RegularExpressions.Regex.IsMatch(
            phoneNumber,
            PhonePattern);
    }
}
