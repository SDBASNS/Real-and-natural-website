using RealAndNatural.Domain;
namespace RealAndNatural.Application;
public record ProductFilter(string? Search, int? Category, string? Color, int? Grams, decimal? Min, decimal? Max, bool? InStock, string? Sort, int Page=1);
public record CatalogPage(IReadOnlyList<ProductVariant> Items,int Total,int Page);
public interface ICatalog { Task<CatalogPage> SearchAsync(ProductFilter filter); }
public static class Pricing { public static decimal LineTotal(decimal price,int quantity) { if(price<0 || quantity<1 || quantity>99) throw new ArgumentOutOfRangeException(); return price*quantity; } }
