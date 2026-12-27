using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using ValidationException = Apex.Shared.Core.Exceptions.ValidationException;

namespace Apex.Shared.Core.Extensions;

public static class CsvExtension
{
    public static async Task<List<T>> ParseCsvAsync<T>(
        this string csv,
        ClassMap<T>? map = null,
        Func<T, string?>? validateRow = null) where T : class, new()
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = ";",
            HasHeaderRecord = true,
            MissingFieldFound = null,
            TrimOptions = TrimOptions.Trim,
        };

        var records = new List<T>();
        var errors = new List<string>();

        using var reader = new StringReader(csv);
        using var parser = new CsvReader(reader, config);

        if (map is not null)
            parser.Context.RegisterClassMap(map);

        var row = 0;

        while (await parser.ReadAsync())
        {
            row++;

            T record;

            try
            {
                record = parser.GetRecord<T>();
            }
            catch (CsvHelperException)
            {
                errors.Add($"Row {row}: invalid values.");
                continue;
            }

            var error = validateRow?.Invoke(record);

            if (error is not null)
                errors.Add($"Row {row}: {error}");
            else
                records.Add(record);
        }

        if (records.Count == 0)
            errors.Add("No valid rows found.");

        if (errors.Count > 0)
            throw new ValidationException(new Dictionary<string, string[]> { ["Csv"] = [.. errors] });

        return records;
    }
}
