
namespace ProTools.Initialization
{   

    public interface ILateInitializable  
    {
        bool IncludeInLateInitialization { get; }
        int LateInitializationWeight { get; }
        void LateInitialize();
    }
}