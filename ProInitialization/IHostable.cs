namespace ProTools.Initialization
{

    public interface IHostable : IInitializable  
    {
        bool CanHost { get; }
    }
}