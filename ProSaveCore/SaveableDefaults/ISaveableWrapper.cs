using System.Text;

namespace ProTools.SaveCore
{

    public interface ISaveableWrapper : ISaveableFacade
    {
        int IdIndex { get; }

        ISaveable Initializer {get;}
       
        void AddDataToSave(StringBuilder prefixBuilder, StringBuilder dataBuilder, ISaveDeliminator deliminator, ISaveableCollection collection);

        void LoadData(string data, int? fracNum, ISaveDeliminator deliminator, ISaveableCollection collection);
        
        ISaveableWrapper CreateDuplicant(int idIndex, string variableName, int extraWeight);
    }
}