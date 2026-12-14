using System.Globalization;
using System.Xml.Linq;

namespace CurrencyWorker.Cbr;

public static class CbrXmlParser
{
    public static IReadOnlyList<CbrCurrency> Parse(string xml)
    {
        var document = XDocument.Parse(xml);
        var result = new List<CbrCurrency>();

        foreach (var element in document.Descendants("Valute"))
        {
            var charCode = element.Element("CharCode")?.Value.Trim();
            var nominalText = element.Element("Nominal")?.Value;
            var valueText = element.Element("Value")?.Value;

            if (string.IsNullOrWhiteSpace(charCode)
                || !int.TryParse(nominalText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var nominal)
                || nominal <= 0
                || string.IsNullOrWhiteSpace(valueText))
            {
                continue;
            }

            var normalizedValue = valueText.Replace(',', '.');

            if (!decimal.TryParse(
                    normalizedValue,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out var value)
                || value <= 0)
            {
                continue;
            }

            var rate = Math.Round(value / nominal, 6, MidpointRounding.AwayFromZero);
            result.Add(new CbrCurrency(charCode.ToUpperInvariant(), rate));
        }

        return result;
    }
}
