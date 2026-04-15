namespace ProTools.SaveCore
{
    public interface ISaveDeliminator
    {
        string PrefixHasher { get; set; } 
        string PrexfixElementDeliminator { get; set; } 
        string SaveableIdDeliminator { get; set; }
        string VariableIndexDeliminator { get; set; } 
        string CollectionFractionDeliminator { get; set; }
        string PrefixVariableNameIndexDeliminator { get; set; }
        string UnityObjectClassNameDeliminator {get; set; }
        string KeyValueDeliminator { get; set; }
        string CollectionEntryDeliminator { get; set; }
        string CollectionEntryOfEntryDeliminator { get; set; }
        string VectorDeliminator { get; set; }
        string IndicesAndDataDeliminator { get; set; }
        string DataEntryDeliminator { get; set;}
        string NullValue {get; set;}
        string EmptyValue {get; set;} 
    }
}
