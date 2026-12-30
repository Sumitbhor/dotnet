namespace ProductsAPI;

/// <summary>Represents a flower product stored by the API.</summary>
public sealed record Product(int Id, string Title, string Description, int Stock);
