public class Developer : Employee
{
    public int LinesOfCodeWritten { get; set; }
    private const decimal RatePerLine = 0.5m; 

    public Developer(string name, decimal baseSalary, int linesOfCode)
        : base(name, baseSalary)
    {
        LinesOfCodeWritten = linesOfCode;
    }

    public override decimal CalculateMonthlySalary()
    {
        return BaseSalary + (decimal)LinesOfCodeWritten * RatePerLine;
    }
}