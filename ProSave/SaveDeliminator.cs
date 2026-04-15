using System.Reflection;
using ProTools.SaveCore;


namespace ProTools.Saver
{
    
    /// <summary>
    /// The deliminators used to divide up data when encoded or saved. There is little reason to bother changing anything in this class 
    /// unless there is a very particular requirement for how data is written for your game.
    /// </summary>
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class SaveDeliminator  : ISaveDeliminator
    {
       
        /// <summary>
        /// Divides prefix from suffix in save file. Also used by binary serializer in verification.
        /// </summary>
        /// <value></value>
        public string PrefixHasher { get; set; } = "/:PD:/"; 

        /// <summary>
        /// Divides prefix entries from each other in save file.
        /// </summary>
        /// <value></value>
        public string PrexfixElementDeliminator { get; set; } = "/:P:/"; 

        
        /// <summary>
        /// Used to divide elements within a saveable's id in save file.
        /// </summary>
        /// <value></value>
        public string SaveableIdDeliminator { get; set; } = "/:/"; 

        
        /// <summary>
        /// Used to divide varId from index number in save file.
        /// </summary>
        /// <value></value>
        public string VariableIndexDeliminator { get; set; } = "/:VI:/"; 
        
        /// <summary>
        /// Used to help determine the collection fraction point for encoding long collections in save file.
        /// </summary>
        /// <value></value>
        public string CollectionFractionDeliminator { get; set; } = "/:CF:/";

       
        /// <summary>
        /// Used to divide name and index in save file.
        /// </summary>
        /// <value></value>
        public string PrefixVariableNameIndexDeliminator { get; set; } = "/:NI:/";

        
        /// <summary>
        /// Used to divide a unity object name from a class name in a varId in save file.
        /// </summary>
        /// <value></value>
        public string UnityObjectClassNameDeliminator {get; set; } = "/:O:/";

        
        /// <summary>
        /// Used to divide the key from the value when encoding dictionaries in save file.
        /// </summary>
        /// <value></value>
        public string KeyValueDeliminator { get; set; } = "/:K:/";

        
        /// <summary>
        /// Used to divide one entry from another when encoding arrays, lists and dictionaries in save file.
        /// </summary>
        /// <value></value>
        public string CollectionEntryDeliminator { get; set; } = "/:A:/";

        
        /// <summary>
        /// Used to divide one entry from another when encoding array of arrays, and list of lists in save file.
        /// </summary>
        /// <value></value>
        public string CollectionEntryOfEntryDeliminator { get; set; } = "/:AA:/";

        
        /// <summary>
        /// Used to divide entries for vectors and other complex default object types in save files.
        /// </summary>
        /// <value></value>
        public string VectorDeliminator { get; set; } ="/:V:/";


        /// <summary>
        /// Used to divide index numbers from data when encoding in save files.
        /// </summary>
        /// <value></value>
        public string IndicesAndDataDeliminator { get; set; } ="/:I:/";

        
        /// <summary>
        /// Used to divide data entries from each other in save files.
        /// </summary>
        /// <value></value>
        public string DataEntryDeliminator { get; set;} = "/::/";

        
        /// <summary>
        /// Used to encode null values for null entries in save files.
        /// </summary>
        /// <value></value>
        public string NullValue {get; set;} = "[NULL]";

        
        /// <summary>
        /// Used to encode empty values for empty entries in save files.
        /// </summary>
        /// <value></value>
        public string EmptyValue {get; set;} = "[EMPTY]";
    }

}