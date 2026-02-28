namespace UrlShortener.Storage.Providers;

public interface IMomentProvider
{
    DateTime GetDate { get; }
}
public class MomentProvider:IMomentProvider
{
    public DateTime GetDate => DateTime.Now; 
}