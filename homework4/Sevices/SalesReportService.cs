namespace homework4.Services;

public class SalesReportService : IReportService
{
    public string Name => "Отчёт по продажам";
    public string GetReport()
    {
        return "Общая сумма продаж: 150 000 рублей";
    }
}