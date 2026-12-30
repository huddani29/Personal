namespace QuantAI.Domain.Entities;

public sealed class Instrument
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Symbol { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string AssetClass { get; private set; } = string.Empty;
    public string Exchange { get; private set; } = string.Empty;
    public string Currency { get; private set; } = "USD";
    public bool IsActive { get; private set; } = true;

    private Instrument() { }

    public Instrument(string symbol, string name, string assetClass,
        string exchange, string currency = "USD")
    {
        if (string.IsNullOrWhiteSpace(symbol))
            throw new ArgumentException("Symbol is required.", nameof(symbol));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        Symbol = symbol.Trim().ToUpperInvariant();
        Name = name.Trim();
        AssetClass = assetClass.Trim();
        Exchange = exchange.Trim();
        Currency = currency.Trim().ToUpperInvariant();
    }
}
