using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace ProTools.SaveCore
{

    public class SaveableCollection : ISaveableCollection, ICloneable
    {
        private int saveableCounter = 0;
        private int SavableCounter 
        {
            get 
            {
                int n = saveableCounter;
                saveableCounter ++;
                return n;
            }
        }
        ISaveDeliminator deliminator;
        
        public int CollectionAddToSaveableThreshold { get; set; } = 10;
        Dictionary<string, ISaveableWrapper> saveables;  
        Dictionary<string, int> saveableIndicies; 
        public SaveableCollection(ISaveDeliminator deliminator)
        {
            this.deliminator = deliminator;
            saveables = new Dictionary<string, ISaveableWrapper>();
            saveableIndicies =  new Dictionary<string, int>();
        }

        public SaveableCollection(ISaveDeliminator deliminator, Dictionary<string, ISaveableWrapper> saveables,  Dictionary<string, int> saveableIndicies)
        {
            this.deliminator = deliminator;
            this.saveables = new Dictionary<string, ISaveableWrapper>(saveables);
            this.saveableIndicies =  new Dictionary<string, int>(saveableIndicies);
        }

        public int SaveableCount => saveables.Count;
        public bool ContainsSaveable(string saveId) 
        {   
            return saveables.ContainsKey(saveId);
        } 
        public string[] ReturnAllSaveIds() => saveables.Keys.ToArray(); 
        public bool SaveableEncoded(string saveId) => saveableIndicies.ContainsKey(saveId);
        public ISaveableWrapper ReturnISaveable(string saveId)
        {
            if(saveables.Keys.Contains(saveId))
                return saveables[saveId];
            else 
                return null;
        }

        public void AddSaveable(ISaveableWrapper saveable)
        {
            saveableIndicies.Add(saveable.FullVarId, saveable.IdIndex);
            saveables.Add(saveable.FullVarId, saveable);
        }

        public void AddSaveable(ISaveable initializer, string personalVarSnippet, Type variableType, object variable, Type atType)
        {    
            Type[] interfaces = variableType.GetInterfaces();

            if(interfaces.Contains(typeof(IDictionary)))
            {
                AddDictionarySaveable(initializer, personalVarSnippet, variableType, (IDictionary)variable, atType);
                return;
            }

            if(interfaces.Contains(typeof(IList)) && !variableType.IsArray)
            {
                AddListSaveable(initializer, personalVarSnippet, variableType, (IList)variable, atType);
                return;
            }

            if(variableType.IsArray)
            {
                AddArraySaveable(initializer, personalVarSnippet, variableType, (Array)variable, atType);
                return;
            }

                AddSubSaveable(initializer, personalVarSnippet, 0, variableType, variable, atType);
                return;
       
        }

        private void AddDictionarySaveable(ISaveable initializer, string personalVarSnippet, Type variableType, IDictionary dic, Type atType)
        {
            if(dic == null)
            {
                AddSubSaveable(initializer, personalVarSnippet, 0, variableType, null, atType);
            }
            else if (dic.Count < CollectionAddToSaveableThreshold)
            {
                AddSubSaveable(initializer, personalVarSnippet, 0, variableType, dic, atType);
            }
            else
            {
              
               IDictionary currentDicFrac = (IDictionary)Activator.CreateInstance(variableType);

               Type listOfDicitionaryType = typeof(List<>).MakeGenericType(variableType);
               IList dicFracs = (IList)Activator.CreateInstance(listOfDicitionaryType);


                foreach (var k in dic.Keys)
                {
                    if (currentDicFrac.Count < CollectionAddToSaveableThreshold)
                        currentDicFrac.Add(k, dic[k]);
                    else
                    {
                        IDictionary newDic = (IDictionary)Activator.CreateInstance(variableType);

                        foreach(var kQ in currentDicFrac.Keys)
                            newDic.Add(kQ, currentDicFrac[kQ]);
                        
                        dicFracs.Add(newDic);
                        currentDicFrac.Clear();
                        currentDicFrac.Add(k, dic[k]);
                    }
                }

                if (currentDicFrac.Count > 0)
                {
                    IDictionary newDic = (IDictionary)Activator.CreateInstance(variableType);

                        foreach(var kQ in currentDicFrac.Keys)
                            newDic.Add(kQ, currentDicFrac[kQ]);

                     dicFracs.Add(newDic);
                }
                   

                int n = 0;
                StringBuilder stb = new StringBuilder();
                foreach (var d in dicFracs)
                {
                    stb.Append(personalVarSnippet);
                    stb.Append(deliminator.CollectionFractionDeliminator);
                    stb.Append(n);
                    AddSubSaveable(initializer, stb.ToString(), n, variableType, d, atType);
                    n++;
                    stb.Clear();
                }
            }
        }
        private void AddListSaveable(ISaveable initializer, string personalVarSnippet, Type variableType, IList list, Type atType)
        {
            if(list == null)
            {
                AddSubSaveable(initializer, personalVarSnippet, 0, variableType, null, atType);
            }
            else if (list.Count <= CollectionAddToSaveableThreshold)
            {
                AddSubSaveable(initializer, personalVarSnippet, 0, variableType, list, atType);
            }
            else
            {
                IList currentList = (IList)Activator.CreateInstance(variableType);
                Type listOfListType = typeof(List<>).MakeGenericType(variableType);
                IList listFracs = (IList)Activator.CreateInstance(listOfListType);

                foreach (var v in list)
                {
                    if (currentList.Count < CollectionAddToSaveableThreshold)
                        currentList.Add(v);
                    else
                    {
                        IList clone = (IList)Activator.CreateInstance(variableType);

                        foreach(var cl in currentList)
                            clone.Add(cl);

                        listFracs.Add(clone);

                        currentList.Clear();
                        currentList.Add(v);
                    }
                }

                if (currentList.Count > 0)
                {
                    IList clone = (IList)Activator.CreateInstance(variableType);

                    foreach(var cl in currentList)
                        clone.Add(cl);

                    listFracs.Add(clone);
                }
                    

                int n = 0;
                StringBuilder stringBuilder = new StringBuilder();
                foreach (var l in listFracs)
                {
                    stringBuilder.Append(personalVarSnippet);
                    stringBuilder.Append(deliminator.CollectionFractionDeliminator);
                    stringBuilder.Append(n);
                    AddSubSaveable(initializer, stringBuilder.ToString(), n, variableType, l, atType);
                    n++;
                    stringBuilder.Clear();
                }
            }
        }
        private void AddArraySaveable(ISaveable initializer, string personalVarSnippet, Type variableType, Array array, Type atType)
        {
            StringBuilder stringBuilder = new StringBuilder();

            if(array == null)
            {
                AddSubSaveable(initializer, personalVarSnippet, 0, variableType, null, atType);
            }
            else if (array.Length <= CollectionAddToSaveableThreshold)
            {
                AddSubSaveable(initializer, personalVarSnippet, 0, variableType, array, atType);
            }
            else
            {
                Type listType = typeof(List<>).MakeGenericType(variableType.GetElementType());
                IList currentList = (IList)Activator.CreateInstance(listType);

                Type listOfArrayType = typeof(List<>).MakeGenericType(variableType);
                IList arrFracs = (IList)Activator.CreateInstance(listOfArrayType);



                foreach (var v in array)
                {
                    
                    if (currentList.Count < CollectionAddToSaveableThreshold)
                    {
                        currentList.Add(v);
                    }
                    else
                    {
                        var arr =  Array.CreateInstance(variableType.GetElementType(), currentList.Count);
                        
                        for (int i = 0; i < currentList.Count; i ++)
                            arr.SetValue(currentList[i], i);

                        arrFracs.Add(arr);

                        currentList.Clear();
                        currentList.Add(v);
                    }
                }

                if (currentList.Count > 0)
                {
                    var arr =  Array.CreateInstance(variableType.GetElementType(), currentList.Count);
                    for (int i = 0; i < currentList.Count; i ++)
                        arr.SetValue(currentList[i], i);

                    arrFracs.Add(arr);
                }

                int n = 0;
                foreach (var arr in arrFracs)
                {
                    stringBuilder.Append(personalVarSnippet);
                    stringBuilder.Append(deliminator.CollectionFractionDeliminator);
                    stringBuilder.Append(n);
                    AddSubSaveable(initializer, stringBuilder.ToString(), n, variableType, arr, atType);
                    n++;
                    stringBuilder.Clear();
                }
            }
        }
        private void AddSubSaveable(ISaveable initializer, string personalVarSnippet, int extraWeight, Type variableType, object variable, Type atType)
        {

            string fullVarId = ReturnFullSaveableId(initializer, personalVarSnippet);
            int index = SavableCounter;
            ISaveableWrapper saveable = AddNewSaveable(index, initializer, fullVarId, extraWeight, variableType, variable, atType);

            if(saveableIndicies.ContainsKey(fullVarId))
            {
                if(Application.isEditor)
                {
                    string name;
                    if(initializer is Component)
                    {
                        name = ((Component)initializer).gameObject.name;
                        Debug.LogWarning("You are attempting to add mulitple instances of " + initializer.GetType().Name + " on different gameObejcts all named " + name + " to the save. This is not permitted. Give each gameObject a different name.");
                    }

                    else if(initializer is  UnityEngine.Object)
                    {
                        name = ((UnityEngine.Object)initializer).name;
                        Debug.LogWarning("You are attempting to add mulitple instances UnityEngine.Object " + initializer.GetType().Name + " all named " + name + " to the save. This is not permitted. Give each UnityEngine.Object a different name.");
                    }
                }

                return;
            }
            else 
            {
                saveableIndicies.Add(fullVarId, index);
                saveables.Add(fullVarId, saveable);
            }

        }
        

        public string ReturnFullSaveableId(ISaveable initializer, string personalVarSnippet)
        {
            StringBuilder stb = new StringBuilder();

            if(initializer is ISaveableFacade)
            {
                ISaveableFacade sAL = (ISaveableFacade)initializer;
                stb.Append(sAL.FullVarId);
            }
            else 
            {
                string name = "";
                if(initializer is Component)
                    name =  ((Component)initializer).gameObject.name;

                else if(initializer is UnityEngine.Object)
                    name = ((UnityEngine.Object)initializer).name;
                
                stb.Append(name + deliminator.UnityObjectClassNameDeliminator +  initializer.GetType().Name);
            }
            
            stb.Append(deliminator.SaveableIdDeliminator);
            stb.Append(personalVarSnippet);

            return stb.ToString();

        }

        private ISaveableWrapper AddNewSaveable(int idIndex, ISaveable initializer, string fullVariableId, int extraWeight, Type variableType, object variable, Type atType)
        {
            if(
                variableType == typeof(bool)    || variableType == typeof(byte)     ||
                variableType == typeof(char)    || variableType == typeof(decimal)  ||
                variableType == typeof(double)  || variableType == typeof(float)    ||
                variableType == typeof(int)     || variableType == typeof(long)     ||
                variableType == typeof(sbyte)   || variableType == typeof(short)    ||
                variableType == typeof(string)  || variableType == typeof(uint)     ||
                variableType == typeof(ulong)   || variableType == typeof(ushort)   ||
                variableType == typeof(Vector2) || variableType == typeof(Vector3)  ||
                variableType == typeof(Vector4) || variableType == typeof(Quaternion) ||
                variableType.IsEnum             || variableType == typeof(DateTime)   ||
                variableType == typeof(Color)   || variableType == typeof(Color32)    
               )
               {
                    return new SaveablePrimiativeWrapper(idIndex, initializer, fullVariableId, variableType, variable, atType);
               }

            Type[] interfaces = variableType.GetInterfaces();

            if(interfaces.Contains(typeof(IDictionary)))
            {
                return new SaveableDictionaryWrapper(idIndex, initializer, fullVariableId, extraWeight, variableType,  (IDictionary)variable, atType);
            }

            if(!variableType.IsArray && interfaces.Contains(typeof(IList)))
            {
                Type[] args = variableType.GetGenericArguments();
                if(args != null)
                    if(args.Length > 0)
                        if(args[0].GetInterfaces().Contains(typeof(IList)))
                            return new SaveableListListWrapper(idIndex, initializer, fullVariableId, extraWeight, variableType, (IList)variable, atType);
                   
                               
                return new SaveableListWrapper(idIndex, initializer, fullVariableId,  extraWeight, variableType, (IList)variable, atType);
            }


            if(variableType.IsArray)
            {
                Type element = variableType.GetElementType();

                if(element != null)
                {
                    if(element.IsArray)
                        return new SaveableArrayArrayWrapper(idIndex, initializer, fullVariableId, extraWeight, variableType, (Array[])variable, atType);
         
                }

                return new SaveableArrayWrapper(idIndex, initializer, fullVariableId, extraWeight, variableType, (Array)variable, atType);
                
            }

            return new SaveableWrapper(idIndex, initializer, fullVariableId, variableType, variable, atType);
        }

        


        public void RemoveSaveable(string saveableId)
        {
            if (saveables.Keys.Contains(saveableId))
                saveables.Remove(saveableId);
            else
                throw new Exception("saveableId not found");
        }
        
        public void ClearSaveables()
        {
            saveables.Clear();
            saveableIndicies.Clear();
        }

        

        public object Clone() => new SaveableCollection(deliminator, saveables, saveableIndicies);
        

        public string[] ReturnSortedList(IComparer<ISaveableWrapper> saveableComp)
        {
           List<ISaveableWrapper> saveableList = saveables.Values.ToList();
           saveableList.Sort(saveableComp);

            List<string> saveableIds = new List<string>();
            foreach(ISaveableWrapper sv in saveableList)
                saveableIds.Add(sv.FullVarId);
                
            return saveableIds.ToArray();
        }


    }
}