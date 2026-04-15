namespace ProTools.SaveCore
{
    public class SaveableFacade : ISaveableFacade
    {
        public SaveableFacade(object variable, string fullVarId)
        {
            Variable = variable;
            FullVarId = fullVarId;
        }
        public int SaveGameWeight { get; set; }
        public int LoadGameWeight { get; set; }
        public string FullVarId {get; }

        public object Variable { get; }
    }
}