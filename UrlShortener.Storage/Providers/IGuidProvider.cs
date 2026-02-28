namespace UrlShortener.Storage.Providers;

public interface IGuidProvider
{
    Guid Create { get; }
}
public class GuidProvider:IGuidProvider
{
    public Guid Create => Guid.NewGuid(); 
}