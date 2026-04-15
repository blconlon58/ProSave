using System;
using System.Reflection;
using ProTools.SaveCore;


namespace ProTools.Saver
{
    [System.AttributeUsage(System.AttributeTargets.Field,  
                       AllowMultiple = true)  // multiuse attribute  
    ]  
    /// <summary>
    /// Apply this attribute to any field you would like to save and load.
    /// </summary>
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class SaveMeAttribute : Attribute, ISaveMe
    { 
        /// <summary>
        /// This is used to identify the field for the purpose of saving and loading its data.
        /// No two fields in the same class can have the same FieldId. 
        /// </summary>
        /// <value></value>
        public string FieldId { get; }
        public SaveMeAttribute(string fieldId)
        {
            FieldId = fieldId;
        }
    } 
}
