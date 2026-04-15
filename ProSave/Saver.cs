using System;
using UnityEngine;
using ProTools.Initialization;
using ProTools.SaveCore;
using System.Text;
using System.IO;
using System.Reflection;

namespace ProTools.Saver
{
    /// <summary>
    /// This class manages saving and loading.
    /// </summary>
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class Saver : ILateInitializationTrigger, IDisposable
    {       
        /// <summary>
        /// An action called when the game starts saving.
        /// </summary>
        public event Action WhenSaveStarts;

        
        /// <summary>
        /// An action called when the game finishes saving. 
        /// </summary>
        public event Action WhenSaveFinished;

        
        /// <summary>
        /// An action called when the game starts loading.
        /// </summary>
        public event Action WhenLoadStarts;

        
        /// <summary>
        /// An action called when the game finishes loading.
        /// </summary>
        public event Action WhenLoadFinished;

        /// <summary>
        /// An action called when the game starts encoding.
        /// </summary>
        public event Action WhenEncodingStarts;

        /// <summary>
        /// An action called when the game completes encoding. 
        /// </summary>
        public event Action WhenEncodingFinished;


        /// <summary>
        /// An action called when the game starts decoding. 
        /// </summary>
        public event Action WhenDecodingStarts;

        /// <summary>
        /// An action called when the game finishes decoding. 
        /// </summary>
        public event Action WhenDecodingFinished;

        /// <summary>
        /// An action called when late initialization starts.
        /// </summary>
        public event Action WhenLateIntializationTriggered;

        ISaveDeliminator deliminators;
        SaveableCollection initialCollection;
        ISerializerWriter writer;
        ISerializerWriter binaryWriter;
        ISerializerWriter xmlWriter;

        ISerializerWriter encryptionWriter;
        ISerializerWriter binaryEncryptedWriter;
        ISerializerWriter xmlEncryptedWriter;

        private SerializerType serializerType = SerializerType.BinarySerializer;


        /// <summary>
        /// Changing this changes the save files format. Additionally you can select an encryption option to encrypt your games save data.
        /// </summary>
        /// <value></value>
        public SerializerType SerializerType 
        {
            get => serializerType;
            set 
            {
                serializerType = value;
                if(serializerType == SerializerType.BinarySerializer)
                {
                    writer = binaryWriter;
                    encryptionWriter = binaryEncryptedWriter;
                }
                else 
                {
                    writer = xmlWriter;
                    encryptionWriter = xmlEncryptedWriter;
                }
            }
        }

        EncoderType encoderType = EncoderType.UTF8; 

        IByteEncoder byteEncoder;

        ASCIIEncoder aSCIIEncoder = new ASCIIEncoder();
        UnicodeEncoder unicodeEncoder = new UnicodeEncoder();
        UTF7Encoder uTF7Encoder = new UTF7Encoder();
        UTF8Encoder uTF8Encoder = new UTF8Encoder();
        UTF32Encoder uTF32Encoder = new UTF32Encoder();

        IEncryptedByteEncoder encryptedByteEncoder;
        EncryptedASCIIEncoder encryptedASCIIEncoder = new EncryptedASCIIEncoder();
        EncryptedUnicodeEncoder encryptedUnicodeEncoder = new EncryptedUnicodeEncoder();
        EncryptedUTF7Encoder encryptedUTF7Encoder = new EncryptedUTF7Encoder();
        EncryptedUTF8Encoder encryptedUTF8Encoder = new EncryptedUTF8Encoder();
        EncryptedUTF32Encoder encryptedUTF32Encoder = new EncryptedUTF32Encoder();
        public EncoderType EncoderType
        {
            get => encoderType;

            set 
            {
                encoderType = value;

                if(encoderType == EncoderType.ASCII)
                {
                    byteEncoder = aSCIIEncoder;
                    encryptedByteEncoder = encryptedASCIIEncoder;
                }
                else if(encoderType == EncoderType.Unicode)
                {
                   
                    byteEncoder = unicodeEncoder;
                    encryptedByteEncoder = encryptedUnicodeEncoder;
                }
                else if(encoderType == EncoderType.UTF7)
                {
                   
                    byteEncoder = uTF7Encoder;
                    encryptedByteEncoder = encryptedUTF7Encoder;
                }
                else if(encoderType == EncoderType.UTF8)
                {
                   
                    byteEncoder = uTF8Encoder;
                    encryptedByteEncoder = encryptedUTF8Encoder;
                }
                else 
                {
                    byteEncoder = uTF32Encoder;
                    encryptedByteEncoder = encryptedUTF32Encoder;
                }
            }
        }

        
        /// <summary>
        /// Contains the paths to where the game and encryption keys are saved. Additionally, contains the save file number for specific saves.  
        /// Altering this can used to add or alter game save slots.
        /// </summary>
        /// <value></value>
        public ISavePather SavePather {get; private set;}

        
        /// <summary>
        /// The number of things that are saved within 1 update loop. 
        /// The greater the number the faster the save but the greater the tendency for the game to freeze durring saving.  
        /// </summary>
        public int SaveUpdateThreshold = 10;

        
        /// <summary>
        /// The number of things that are loaded within 1 update loop. 
        /// The greater the number the faster the load but the greater the tendency for the game to freeze durring loading.  
        /// </summary>
        public int LoadUpdateThreshold = 10;


        private SaveEncoder saveEncoder;
        private Coroutine saveCoroutine;
        private SaveGameLooper saveGameLooper;
        private SaveDecoder saveDecoder;
        private LoadGameLooper loadGameLooper;
        private Coroutine loadCoroutine;





        /// <summary>
        /// Returns true if a game load has beed attempted since the game booted.
        /// </summary>
        public bool LoadAttempted = false;

        /// <summary>
        /// Return true if data has been loaded since the game started.
        /// </summary>
        public bool DataLoaded = false;


        /// <summary>
        /// Data encoded by Encoder of currently Selected EncoderType is placed here. Make sure you have called EncodeGame(mono, false), or this will be null. Additionally, if you encrypted while encoding get data from EncrypedAndEncodedData instead.
        /// </summary>
        public byte[] EcondedData => byteEncoder.EncodedData;

        /// <summary>
        /// Data encrypted and encoded by Encoder of currently selected EncoderType is placed here. Make sure you have called EncodeGame(mono, true) and that Encrypt == true, or this will be null. byte[0][] is data, byte[1[] is key and byte[2][] is iv.
        /// </summary>
        public byte[][] EncryptedAndEncodedData => encryptedByteEncoder.EncryptedEncodedData; 


        /// <summary>
        /// If true encrypts data before saving or encoding and attempts to decrypt data when loading or decoding.
        /// </summary>
        /// <value></value>
        public bool Encrypt {get; set;}

        /// <summary>
        /// Creates a saver with default save/load file paths and default save deliminators
        /// </summary>
        public Saver()
        {
            SavePather = new SavePather();
            deliminators = new SaveDeliminator();
            initialCollection = new SaveableCollection(deliminators);

            WhenLoadFinished += () => WhenLateIntializationTriggered?.Invoke();
            CreateWriters();
        }

        
        /// <summary>
        /// Create a saver with default save/load file paths but passes a save deliminators
        /// </summary>
        /// <param name="deliminators">The specified save deliminators</param>
        public Saver(ISaveDeliminator deliminators)
        {
            SavePather = new SavePather();
            this.deliminators = deliminators;
            initialCollection = new SaveableCollection(this.deliminators);
            CreateWriters();
        }
        
        
        /// <summary>
        /// Create a saver with custom save/load file paths but defualt deliminators
        /// </summary>
        /// <param name="pather"></param>
        public Saver(ISavePather pather)
        {
            SavePather = pather;
            deliminators = new SaveDeliminator();
            initialCollection = new SaveableCollection(deliminators);
            CreateWriters();
        }


        /// <summary>
        /// Create a saver with custom save/load file paths and custom deliminators
        /// </summary>
        /// <param name="deliminators"></param>
        /// <param name="pather"></param>
        public Saver(ISaveDeliminator deliminators, ISavePather pather)
        {
            SavePather = pather;
            this.deliminators = deliminators;
            initialCollection = new SaveableCollection(this.deliminators);
            CreateWriters();
        }


        private void CreateWriters()
        {
            BinarySerializerHelper binaryHelper = new BinarySerializerHelper(deliminators);
            XmlSerializerHelper xmlHelper = new XmlSerializerHelper();

            binaryWriter = new DefaultWriter(binaryHelper, SavePather);
            xmlWriter = new DefaultWriter(xmlHelper, SavePather);
            binaryEncryptedWriter = new EncryptionWriter(deliminators, binaryHelper, SavePather);
            xmlEncryptedWriter = new EncryptionWriter(deliminators, xmlHelper, SavePather);
            writer = binaryWriter;
            encryptionWriter = binaryEncryptedWriter;
            
            byteEncoder = uTF8Encoder;
            encryptedByteEncoder = encryptedUTF8Encoder;
            
        }

        
        /// <summary>
        /// Pass an ISaveable through this class to add it to the list of things to be saved. 
        /// </summary>
        /// <param name="saveable">The ISaveable being added</param>
        public void AddToSave(ISaveable saveable)
        {
            bool isNull;

            try
            {
                isNull = saveable == null ? true : false;
            }
            catch
            {
                isNull = true;
            }


            if(isNull)
            {
                if(Application.isEditor)
                {
                   throw new Exception("An ISavebale you are trying to add is null.");
                }

                return;
            }

            string fullId = initialCollection.ReturnFullSaveableId(saveable, "");

            if(SaveIncludes(saveable))
            {
                if(Application.isEditor)
                {
                    if(saveable is UnityEngine.Object)
                    {
                        string objName = ((UnityEngine.Object)saveable).name;

                        Debug.LogWarning("Unity object " + objName + " of saveable type " + saveable.GetType().Name + " has already been added to save");
                    }

                    if(saveable is Component)
                    {
                        string gameObjectName = ((Component)saveable).gameObject.name;

                        Debug.LogWarning("A saveable of type " + saveable.GetType().Name 
                        + " on gameObject " + gameObjectName + " has already been added to save! "
                        + "If this is a different instance than the one already added to save, change the name of the gameObject it is on " 
                        + "to somethine unique.");
                    }
                }
            }        
            else 
                initialCollection.AddSaveable(saveable, "", typeof(ISaveable), saveable, typeof(SaveMeAttribute));
             
           
          

        }

        /// <summary>
        /// Remove an ISaveable from the list of things to be saved.
        /// </summary>
        /// <param name="saveable">The ISaveable being removed</param>
        public void RemoveFromSave(ISaveable saveable)
        {
            bool isNull;

            try
            {
                isNull = saveable == null ? true : false;
            }
            catch
            {
                isNull = true;
            }


            if(isNull)
            {
                if(Application.isEditor)
                {
                   throw new Exception("An ISavebale you are trying to remove is null.");
                }

                return;
            }

            string fullId = initialCollection.ReturnFullSaveableId(saveable, "");
            if(SaveIncludes(saveable))
                initialCollection.RemoveSaveable(fullId);

        }

        /// <summary>
        /// Checks if the ISaveable is already added to save
        /// </summary>
        /// <param name="saveable">The ISaveable being checked.</param>
        /// <returns></returns>
        public bool SaveIncludes(ISaveable saveable)
        {
            if(saveable == null)
            {
                if(Application.isEditor)
                {
                   throw new Exception("The ISavebale you are checking in HasBeenAddedToSave is null.");
                }

                return false;
            }

            string fullId = initialCollection.ReturnFullSaveableId(saveable, "");
            if(initialCollection.ContainsSaveable(fullId))
            {
                ISaveableWrapper saveableWrapper = initialCollection.ReturnISaveable(fullId);
                if(saveable == saveableWrapper.Variable)
                    return true;
            }

            return false;
        }


   
        /// <summary>
        /// Call this function to start a game save.
        /// </summary>
        /// <param name="host">The Monobehaviour the save process runs on.</param>
        public void SaveGame(MonoBehaviour host)
        {
            saveEncoder = new SaveEncoder(deliminators, (ISaveableCollection)initialCollection.Clone());
            saveEncoder.SaverUpdateThreshold = SaveUpdateThreshold;

            ISerializerWriter sw = Encrypt ? encryptionWriter : writer;

            saveGameLooper = new SaveGameLooper(saveEncoder, sw, deliminators, SavePather);
            saveGameLooper.WhenSaveStarts += () =>  WhenSaveStarts?.Invoke();
            saveGameLooper.WhenSaveFinished += () => WhenSaveFinished?.Invoke();
            saveCoroutine = host.StartCoroutine(saveGameLooper.Run());
        }

        
        /// <summary>
        /// Call this function to start a game load.
        /// </summary>
        /// <param name="host">The Monohebaviour the load process runs on.</param>
        /// <returns></returns>
        public bool LoadGame(MonoBehaviour host)
        {
            LoadAttempted = true;
            DataLoaded = false;

            ISerializerWriter sw = Encrypt ? encryptionWriter : writer;


            if(SavePather.FilePathExists())
            {
                string data = sw.Deserialize();

                if(!string.IsNullOrWhiteSpace(data))
                {
                    saveDecoder = new SaveDecoder(deliminators, (ISaveableCollection)initialCollection.Clone());
                    saveDecoder.LoadUpdateThreshold = LoadUpdateThreshold;
                    saveDecoder.DecodeRawData(data);
                    loadGameLooper = new LoadGameLooper(saveDecoder);
                    loadGameLooper.WhenLoadStarts += () => WhenLoadStarts?.Invoke();
                    loadGameLooper.WhenLoadFinished += () => WhenLoadFinished?.Invoke();
                    loadCoroutine = host.StartCoroutine(loadGameLooper.Run());
                    DataLoaded = true;
                }
            }

            if(!DataLoaded)
                WhenLoadFinished?.Invoke();

            return DataLoaded;
        }

        /// <summary>
        /// Deletes the game data.
        /// </summary>
        public void DeleteGameData()
        {
            if(SavePather.FilePathExists())
                File.Delete(SavePather.FullSaveFilePath);

            if(SavePather.EncryptionKeyPathExists())
                File.Delete(SavePather.FullEncryptionKeyFilePath);
        }

        /// <summary>
        /// Encodes the games data. When the process is finished the data can be retrieved in EncodedData or, if encrypted, in EncryptedAndEncodedData.
        /// </summary>
        /// <param name="host">The Monobehaviour the encode process runs on.</param>
        /// <param name="encrypt">If true, data is encrypted before being encoded</param>
        public void EncodeGame(MonoBehaviour host)
        {
            saveEncoder = new SaveEncoder(deliminators, (ISaveableCollection)initialCollection.Clone());
            saveEncoder.SaverUpdateThreshold = SaveUpdateThreshold;

            IEncoder be = Encrypt ? (IEncoder)encryptedByteEncoder : byteEncoder;

            saveGameLooper = new SaveGameLooper(saveEncoder, be, deliminators, SavePather);
            saveGameLooper.WhenSaveStarts += () => WhenEncodingStarts?.Invoke();
            saveGameLooper.WhenSaveFinished += () => WhenEncodingFinished?.Invoke();
            saveCoroutine = host.StartCoroutine(saveGameLooper.Run());
        }

        /// <summary>
        /// Decodes game data and applies it to game state.
        /// </summary>
        /// <param name="host">The Monobehaviour the decode process runs on.</param>
        /// <param name="rawData">The data that is decoded</param>
        /// <param name="key">The decryption key. Pass null if decryption not necessary.</param>
        /// <param name="iv">The decryption iv. Pass null iv decryption not necessary.</param>
        public void DecodeGame(MonoBehaviour host, byte[] rawData, byte[] key, byte[] iv)
        {

            string data = "";

            if(Encrypt)
                data = encryptedByteEncoder.Decode(rawData, key, iv);
            else 
                data = byteEncoder.Decode(rawData);

            if(!string.IsNullOrWhiteSpace(data))
            {
                saveDecoder = new SaveDecoder(deliminators, (ISaveableCollection)initialCollection.Clone());
                saveDecoder.LoadUpdateThreshold = LoadUpdateThreshold;
                saveDecoder.DecodeRawData(data);
                loadGameLooper = new LoadGameLooper(saveDecoder);
                loadGameLooper.WhenLoadStarts += () => WhenDecodingStarts?.Invoke();
                loadGameLooper.WhenLoadFinished += () =>  WhenDecodingFinished?.Invoke();
                loadCoroutine = host.StartCoroutine(loadGameLooper.Run());
            }
          
        }

        /// <summary>
        /// Clears the data from RAM, but does not wipe data from drive.
        /// </summary>
        public void ClearSaveData()
        {
            initialCollection.ClearSaveables();
        }



        public void Dispose()
        {
            WhenSaveStarts = null;
            WhenSaveFinished = null;
            WhenLoadStarts = null;
            WhenLoadFinished = null;
            WhenEncodingStarts = null;
            WhenEncodingFinished = null;
            WhenDecodingStarts = null;
            WhenDecodingFinished = null;
            WhenLateIntializationTriggered = null;

            saveGameLooper.Dispose();
            loadGameLooper.Dispose();
        }
    
    }
}