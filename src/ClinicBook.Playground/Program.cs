using ClinicBook.Api.Common;

var calculator = new FeeCalculator();

var patients = new[]
{
    new { Name = "Abebe", Fee = 300m, Age = 35, IsStudent = false },
    new { Name = "Mimi", Fee = 400m, Age = 22, IsStudent = true },
    new { Name = "Tadesse", Fee = 500m, Age = 65, IsStudent = false },
    new { Name = "Sara", Fee = 600m, Age = 65, IsStudent = true },

    new { Name = "Invalid Fee", Fee = -100m, Age = 30, IsStudent = false },
    new { Name = "Invalid Age", Fee = 300m, Age = -5, IsStudent = false },
    new { Name = "Impossible Age", Fee = 400m, Age = 130, IsStudent = false }
};

Console.WriteLine("===== CLINICBOOK FEE CALCULATOR =====\n");

foreach (var patient in patients)
{
    try
    {
        decimal total = calculator.CalculateTotal(
            patient.Fee,
            patient.Age,
            patient.IsStudent);

        Console.WriteLine(
            $"{patient.Name}: ACCEPTED | Total: {total:N2} ETB");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(
            $"{patient.Name}: REJECTED | {ex.Message}");
    }
}

Console.WriteLine("\n===== TESTING COMPLETE =====");
