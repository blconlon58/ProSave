namespace ProTools.Initialization
{

    public interface IInitializable  
    {
        bool IncludeInInitialization { get; }
        int InitializationWeight { get; }
        void Initialize();
    }
}