namespace CurrencyWorker;

public sealed class CbrOptions
{
    public const string SectionName = "Cbr";

    public string Url { get; set; } = "https://www.cbr.ru/scripts/XML_daily.asp";

    public int IntervalMinutes { get; set; } = 60;
}
