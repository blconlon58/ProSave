namespace ProTools.SaveCore
{
    public interface ISaveableFacade : ISaveable  
    {
        object Variable { get; }
        string FullVarId {get;  }
    }
} 