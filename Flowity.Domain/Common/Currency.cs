namespace Flowity.Domain.Common;

public record Currency
{
    internal static readonly Currency None = new("");
    public static readonly Currency Usd = new("USD");
    public static readonly Currency Chf = new("CHF");
    public static readonly Currency Eur = new("EUR");
    private Currency(string code) => Code = code;
    public string Code { get; init; }

    public static Currency FromCode(string code)
    {
        return All.FirstOrDefault(x => x.Code == code) ?? throw new Exception($"Unknown currency code: {code}");
    }

    public static readonly IReadOnlyCollection<Currency> All = new [] {Usd, Chf, Eur};
};