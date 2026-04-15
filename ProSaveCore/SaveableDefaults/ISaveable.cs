namespace ProTools.SaveCore
{
    public interface ISaveable  
    {
        int SaveGameWeight { get; set; }
        int LoadGameWeight { get; set; } 
    }
}