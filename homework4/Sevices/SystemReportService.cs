namespace homework4.Services;

public class SystemReportService : IReportService
{
    public string Name => "Системный отчёт";
    public string GetReport()
    {
        return "Система работает исправно";
    }
}