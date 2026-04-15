using System;
using System.IO;
using UnityEngine;
using ProTools.SaveCore;
using System.Reflection;

namespace ProTools.Saver
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    /// <summary>
    /// The paths for saves and encryption keys.
    /// </summary>
    public class SavePather : ISavePather
    {
        
        /// <summary>
        /// The path to the directory in which your game is saved. Default is Application.persistentDataPath.
        /// </summary>
        /// <value></value>
        public string FilePath {get; set;} = Application.persistentDataPath;

        
        /// <summary>
        /// The game saves file name. Default is Application.productName.
        /// </summary>
        /// <value></value>
        public string FileName {get; set;} = Application.productName;


        /// <summary>
        /// The game saves file extension. Default is ".game".
        /// </summary>
        /// <value></value>
        public string FileExtension {get; set;} = ".game";
        private int saveFileNum = 1;

        
        /// <summary>
        /// The games saves file number. Change this number to allow for multiple saves of your game. Note, that this applies Mathf.Abs(value)
        /// to any value you pass, so that this number can not be negative.
        /// </summary>
        /// <returns></returns>
        public int SaveFileNum { get => saveFileNum; set => saveFileNum = Math.Abs(value); }
        private string SaveFileNumToString()
        {
            switch(SaveFileNum)
            {
                case 0:
                    return "00";
                case 1:
                    return "01";
                case 2:
                    return "02";
                case 3:
                    return "03";
                case 4: 
                    return "04";
                case 5:
                    return "05";
                case 6:
                    return "06";
                case 7:
                    return "07";
                case 8: 
                    return "08";
                case 9:
                    return "09";
                default :
                    return SaveFileNum.ToString();
            }
        }
        
        /// <summary>
        /// The full name of the save game file. (FileName + SaveFileNum + FileExtension).
        /// </summary>
        /// <returns></returns>
        public string FullSaveFileName => FileName + SaveFileNumToString() + FileExtension;


        
        /// <summary>
        /// The full path to save files. code => Path.Combine(FilePath, FullName).
        /// </summary>
        /// <returns></returns>
        public string FullSaveFilePath => Path.Combine(FilePath, FullSaveFileName);


        
        /// <summary>
        /// The path to the directory where your game save's encryption key is located. Default is Application.persistentDataPath.
        /// </summary>
        /// <value></value>
        public string EncryptionKeyPath  {get; set;}  = Application.persistentDataPath;


        
        /// <summary>
        ///  The encryption key's file name. Default is Application.productName + "EncKey".
        /// </summary>
        /// <value></value>
        public string EncryptionKeyFileName  {get; set;}  = Application.productName + "EncKey";



        /// <summary>
        /// The encryption keys file extension. Default is ".enky".
        /// </summary>
        /// <value></value>
        public string EncryptionKeyFileExtension  {get; set;}  = ".enky";


        /// <summary>
        /// The full name of the encryption key file. (EncryptionKeyFileName  + EncyrptionKeyFileExtension).
        /// </summary>
        public string FullEncryptionKeyFileName => EncryptionKeyFileName + EncryptionKeyFileExtension;

        
        /// <summary>
        /// The full path to load the saves encryption key. Path.Combine(EncryptionKeyPath, FullEncryptionKeyFileName).
        /// </summary>
        /// <returns></returns>
        public string FullEncryptionKeyFilePath => Path.Combine(EncryptionKeyPath, FullEncryptionKeyFileName);

        
        /// <summary>
        /// Returns true if a save is found at the save games file path, and false if none is found.
        /// </summary>
        /// <returns></returns>
        public bool FilePathExists()
        {
            try
            {
                using (var fileStream = new FileStream(FullSaveFilePath, FileMode.Open, FileAccess.Read))
                {
                    return true;
                }
            }
            catch (FileNotFoundException)
            {
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }


        
        /// <summary>
        /// Returns true is an encryption key is found at encryption keys file path, and false if none is found.
        /// </summary>
        /// <returns></returns>
        public bool EncryptionKeyPathExists()
        {
            try
            {
                using (var fileStream = new FileStream(FullEncryptionKeyFilePath, FileMode.Open, FileAccess.Read))
                {
                    return true;
                }
            }
            catch (FileNotFoundException)
            {
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}