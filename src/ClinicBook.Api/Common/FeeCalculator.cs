namespace ClinicBook.Api.Common;

public class FeeCalculator
{
    public const decimal RegistrationFee = 100m;

    public decimal CalculateTotal(
        decimal consultationFee,
        int age,
        bool isStudent)
    {
        if (consultationFee <= 0)
        {
            throw new ArgumentException(
                "Consultation fee must be greater than zero.");
        }

        if (age < 1 || age > 120)
        {
            throw new ArgumentException(
                "Age must be between 1 and 120.");
        }

        decimal discountRate = 0m;

        if (age >= 60)
        {
            discountRate = 0.10m;
        }
        else if (isStudent)
        {
            discountRate = 0.05m;
        }

        decimal discount = consultationFee * discountRate;

        decimal total = consultationFee - discount + RegistrationFee;

        return total;
    }
}
