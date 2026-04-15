using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using System.Text;
using ProTools.Extensions;
using System.Collections;

namespace ProTools.SaveCore
{
    
    public class InstanceRetuner 
    {
        string fullVarId;
        Type atType;
        public InstanceRetuner(ISaveable initializer, string fullVarId, Type atType)
        {
            this.initializer = initializer;
            this.fullVarId = fullVarId;
            this.atType = atType;
        }

        private ISaveable initializer;



        public FieldInfo ReturnFieldInfo(ISaveDeliminator deliminator)
        {
            string varId = ReturnVarId(deliminator);

            FieldInfo[] fields = ReturnSaveMeFields();

            foreach(FieldInfo fi in fields)
            {
                object[] arrs = fi.GetCustomAttributes(atType, false);

                if(arrs.Length > 0)
                {
                    ISaveMe saveMe = (ISaveMe)arrs[0];

                    if(saveMe.FieldId == varId)
                    {
                        return fi;
                    }
                } 
            }

            Type initType = initializer.GetType();

            if(initializer is SaveableFacade)
                initType = ((SaveableFacade)initializer).Variable.GetType();


            throw new Exception("field not found in " + initType.Name + " for var id " + varId);
        } 

        FieldInfo[] ReturnSaveMeFields()
        {
            List<FieldInfo> fieldInfos = new List<FieldInfo>();

            Type initType = initializer.GetType();

            if(initializer is SaveableFacade)
                initType = ((SaveableFacade)initializer).Variable.GetType();

            List<FieldInfo> fields = new List<FieldInfo>();
            fields.AddRange(initType.GetFields());
            fields.AddRange(initType.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance));

            foreach(FieldInfo fi in fields)
            {
                object[] arrs = fi.GetCustomAttributes(atType, false);

                if(arrs.Length > 0)
                {
                    fieldInfos.Add(fi);
                }

            }

            return fieldInfos.ToArray();

        }

        public string ReturnVarId(ISaveDeliminator deliminator)
        {

            string[] varIdSplit = fullVarId.Split(new string[] {deliminator.SaveableIdDeliminator }, StringSplitOptions.RemoveEmptyEntries);
            string varId = varIdSplit.Last();

            if(varId.Contains(deliminator.CollectionFractionDeliminator))
            {
                string[] secondSplit = varId.Split(new string[] {deliminator.CollectionFractionDeliminator} , StringSplitOptions.RemoveEmptyEntries);
                varId = secondSplit.First();
            }

            if(varId.Contains(deliminator.VariableIndexDeliminator))
            {
                string[] secondSplit = varId.Split(new string[] {deliminator.VariableIndexDeliminator} , StringSplitOptions.RemoveEmptyEntries);
                varId = secondSplit.Last();
            }

            return varId;

        }



        public bool IsPartOfEnumeration(ISaveDeliminator deliminator)
        {
            string[] varIdSplit = fullVarId.Split(new string[] {deliminator.SaveableIdDeliminator }, StringSplitOptions.RemoveEmptyEntries);
            string varId = varIdSplit.Last();

            if(varId.Contains(deliminator.VariableIndexDeliminator))
            {
                return true;
            }

            return false;
        }

        public object ConvertData(string data, ISaveDeliminator deliminator, Type type)
        {
            if(data == deliminator.NullValue)
                return null;

            if(type == typeof(bool))
                return data == "t" ? true : false; 

            if(type == typeof(int))   
                return int.Parse(data);

            if(type ==  typeof(byte))
                return byte.Parse(data);
            
            if(type == typeof(char))
                return char.Parse(data);
            
            if(type == typeof(decimal))
                return decimal.Parse(data);

            if(type == typeof(double))
                return double.Parse(data);
            
            if(type == typeof(long))
                return long.Parse(data);

            if(type == typeof(float))
                return float.Parse(data);
            
            if(type == typeof(sbyte))
                return sbyte.Parse(data);
            
            if(type == typeof(short))
                return short.Parse(data);

            if(type == typeof(string))
            {
                if(data == deliminator.EmptyValue)
                    return "";
                else 
                    return data;
            }
               
            if(type == typeof(uint))
                return uint.Parse(data);
            
            if(type == typeof(ulong))
                return ulong.Parse(data);

            if(type == typeof(ushort))
                return ushort.Parse(data);

            if(type == typeof(Vector2))
                return DecodeVector2(data, deliminator);

            if(type == typeof(Vector3))
                return DecodeVector3(data, deliminator);

            if(type == typeof(Vector4))
                return DecodeVector4(data, deliminator);

            if(type == typeof(Color))
                return DecodeVector4(data, deliminator).ConvertToColor();
            
            if(type == typeof(Quaternion))
                return DecodeVector4(data, deliminator).ConvertToQuaternion();

            if(type == typeof(DateTime))
                return DecodeDateTime(data, deliminator);
            
            if(type == typeof(Color32))
                return DecodeColor32(data, deliminator);
            
            if(type.IsEnum)
            {
                 Type eType = Enum.GetUnderlyingType(type);

                if(eType == typeof(sbyte))
                    return Enum.ToObject(type, sbyte.Parse(data));

                if(eType == typeof(byte))
                    return Enum.ToObject(type, byte.Parse(data));
                
                if(eType == typeof(short))
                    return Enum.ToObject(type, short.Parse(data));

                if(eType == typeof(ushort))
                    return  Enum.ToObject(type, ushort.Parse(data));
                
                if(eType == typeof(int))
                    return Enum.ToObject(type, int.Parse(data));

                if(eType == typeof(uint))
                    return Enum.ToObject(type, uint.Parse(data));
                
                if(eType == typeof(long))
                    return Enum.ToObject(type, long.Parse(data));
                
                if(eType == typeof(ulong))
                    return Enum.ToObject(type, ulong.Parse(data));
            }

            
               object obj = Activator.CreateInstance(type);
               return obj;
        }
             


        public string ConvertObjectToData(object variable, Type type, ISaveDeliminator deliminator)
        {
            if(variable == null)
                return deliminator.NullValue;

            if(type == typeof(string))
            {
                string s = (string)variable;

                if(s == "")
                    return deliminator.EmptyValue;
            }

            if(type == typeof(bool))
                return ((bool)variable).ToChar().ToString();

            if(type == typeof(Vector2))
                return EncodeVector2((Vector2)variable, deliminator);

            if(type == typeof(Vector3))
                return EncodeVector3((Vector3)variable, deliminator);

            if(type == typeof(Vector4))
                return EncodeVector4((Vector4)variable, deliminator);

            if(type == typeof(Color))
            {
                Vector4 v4 = ((Color)variable).ConvertToVector4();
                return EncodeVector4(v4, deliminator);
            }

            if(type == typeof(Quaternion))
            {
                Vector4 v4 = ((Quaternion)variable).ConvertToVector4();
                return EncodeVector4(v4, deliminator);
            }

            if(type == typeof(Color32))
                return EncodeColor32((Color32)variable, deliminator);

            if(type == typeof(DateTime))
            {
                DateTime dateTime = (DateTime)variable;
                return EncodeDateTime(dateTime, deliminator);
            }

            if(type.IsEnum)
            {
                Enum e = (Enum)variable;
                Type eType = Enum.GetUnderlyingType(type);

                if(eType == typeof(sbyte))
                    return ((sbyte)variable).ToString();
                
                if(eType == typeof(byte))
                    return ((byte)variable).ToString();
                
                if(eType == typeof(short))
                    return ((short)variable).ToString();

                if(eType == typeof(ushort))
                    return ((ushort)variable).ToString();
                
                if(eType == typeof(int))
                    return ((int)variable).ToString();

                if(eType == typeof(uint))
                    return ((uint)variable).ToString();
                
                if(eType == typeof(long))
                    return ((long)variable).ToString();
                
                if(eType == typeof(ulong))
                    return ((ulong)variable).ToString();
            }
             
            return variable.ToString();
        }



        public bool IsDefaultType(Type fieldType)
        {
            if(
                fieldType == typeof(bool)    || fieldType == typeof(byte)     ||
                fieldType == typeof(char)    || fieldType == typeof(decimal)  ||
                fieldType == typeof(double)  || fieldType == typeof(float)    ||
                fieldType == typeof(int)     || fieldType == typeof(long)     ||
                fieldType == typeof(sbyte)   || fieldType == typeof(short)    ||
                fieldType == typeof(string)  || fieldType == typeof(uint)     ||
                fieldType == typeof(ulong)   || fieldType == typeof(ushort)   ||
                fieldType == typeof(Vector2) || fieldType == typeof(Vector3)  ||
                fieldType == typeof(Vector4) || fieldType == typeof(Quaternion) ||
                fieldType.IsEnum             || fieldType == typeof(DateTime)   ||
                fieldType == typeof(Color)   || fieldType == typeof(Color32)    
               )
                   return true;
               

            Type[] interfaces = fieldType.GetInterfaces();

            if(interfaces.Contains(typeof(IDictionary)))
                return true;         

            if(!fieldType.IsArray && interfaces.Contains(typeof(IList)))
                return true;
            
            if(fieldType.IsArray)
                return true;

            return false;

        }  

        string EncodeVector2(Vector2 v2, ISaveDeliminator deliminator)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append(deliminator.VectorDeliminator);
            stringBuilder.Append(v2.x);
            stringBuilder.Append(deliminator.VectorDeliminator);
            stringBuilder.Append(v2.y); 
            return stringBuilder.ToString();
        }

        Vector2 DecodeVector2(string v2Data, ISaveDeliminator deliminator)
        {
            string[] floatData = v2Data.Split(new string[] {deliminator.VectorDeliminator }, StringSplitOptions.RemoveEmptyEntries);
            return new Vector2(float.Parse(floatData[0]), float.Parse(floatData[1]));
        }

        string EncodeVector3(Vector3 v3, ISaveDeliminator deliminator)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append(deliminator.VectorDeliminator);
            stringBuilder.Append(v3.x);
            stringBuilder.Append(deliminator.VectorDeliminator);
            stringBuilder.Append(v3.y); 
            stringBuilder.Append(deliminator.VectorDeliminator);
            stringBuilder.Append(v3.z);
            return stringBuilder.ToString();
        }

        Vector3 DecodeVector3(string v3Data, ISaveDeliminator deliminator)
        {
            string[] floatData = v3Data.Split(new string[] {deliminator.VectorDeliminator }, StringSplitOptions.RemoveEmptyEntries);
            return new Vector3(float.Parse(floatData[0]), float.Parse(floatData[1]), float.Parse(floatData[2]));
        }

        string EncodeVector4(Vector4 v4, ISaveDeliminator deliminator)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append(deliminator.VectorDeliminator);
            stringBuilder.Append(v4.x);
            stringBuilder.Append(deliminator.VectorDeliminator);
            stringBuilder.Append(v4.y); 
            stringBuilder.Append(deliminator.VectorDeliminator);
            stringBuilder.Append(v4.z);
            stringBuilder.Append(deliminator.VectorDeliminator);
            stringBuilder.Append(v4.w); 
            return stringBuilder.ToString();
        }
        Vector4 DecodeVector4(string v4Data, ISaveDeliminator deliminator)
        {
            string[] floatData = v4Data.Split(new string[] {deliminator.VectorDeliminator }, StringSplitOptions.RemoveEmptyEntries);
            return new Vector4(float.Parse(floatData[0]), float.Parse(floatData[1]), float.Parse(floatData[2]), float.Parse(floatData[3]));
        }


        string EncodeColor32(Color32 c32, ISaveDeliminator deliminator)
        {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append(deliminator.VectorDeliminator);
                stringBuilder.Append(c32.r);
                stringBuilder.Append(deliminator.VectorDeliminator);
                stringBuilder.Append(c32.g); 
                stringBuilder.Append(deliminator.VectorDeliminator);
                stringBuilder.Append(c32.b);
                stringBuilder.Append(deliminator.VectorDeliminator);
                stringBuilder.Append(c32.a); 

            return stringBuilder.ToString();
        }

        Color32 DecodeColor32(string c32Data, ISaveDeliminator deliminator)
        {
            string[] data = c32Data.Split(new string[] {deliminator.VectorDeliminator }, StringSplitOptions.RemoveEmptyEntries);
            return new Color32(byte.Parse(data[0]), byte.Parse(data[1]), byte.Parse(data[2]), byte.Parse(data[3]));
        }

        string EncodeDateTime(DateTime dateTime, ISaveDeliminator deliminator)
        {
             StringBuilder stringBuilder = new StringBuilder();

                stringBuilder.Append(deliminator.VectorDeliminator);
                stringBuilder.Append(dateTime.Year);
                stringBuilder.Append(deliminator.VectorDeliminator);
                stringBuilder.Append(dateTime.Month); 
                stringBuilder.Append(deliminator.VectorDeliminator);
                stringBuilder.Append(dateTime.Day);
                stringBuilder.Append(deliminator.VectorDeliminator);
                stringBuilder.Append(dateTime.Hour);
                stringBuilder.Append(deliminator.VectorDeliminator);
                stringBuilder.Append(dateTime.Minute);
                stringBuilder.Append(deliminator.VectorDeliminator);
                stringBuilder.Append(dateTime.Second);
                stringBuilder.Append(deliminator.VectorDeliminator);
                stringBuilder.Append(dateTime.Millisecond);
                stringBuilder.Append(deliminator.VectorDeliminator);
                stringBuilder.Append((int)dateTime.Kind);

            return stringBuilder.ToString();

        }

        DateTime DecodeDateTime(string dtData, ISaveDeliminator deliminator)
        {
            string[] data = dtData.Split(new string[] {deliminator.VectorDeliminator }, StringSplitOptions.RemoveEmptyEntries);
            return new DateTime(int.Parse(data[0]), int.Parse(data[1]), int.Parse(data[2]), int.Parse(data[3]), int.Parse(data[4]), int.Parse(data[5]), int.Parse(data[6]), (DateTimeKind)int.Parse(data[7]));
        }


    }

}