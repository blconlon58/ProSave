using UnityEngine;
using System;
using ProTools.Initialization;
using ProTools.SaveCore;
using System.Reflection;
using System.Collections.Generic;

namespace ProTools.Saver
{
    /// <summary>
    /// A static proxy for the Saver, Initializer and LateInitializer classes. Using this class is the easiest way to, manage scene initialization and to 
    /// save and load your game.
    /// </summary>
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public static class ProSaver
    {
        private static MonoBehaviour coroutineHost;

        /// <summary>
        /// This is the MonoBehaviour that all ProSaver coroutines run on. Coroutines are used in initialization, late initialization, saving and loading.
        /// </summary>
        /// <value></value>
        public static MonoBehaviour CoroutineHost 
        { 
            get
            {
                if(MonoBehaviourIsNull(coroutineHost, null))
                {
                    coroutineHost =  ReturnViableHost();
                }
                 
                return coroutineHost;
            }
            set 
            {
                coroutineHost = value; 
            } 
        }

        # region Save And Load
        /// <summary>
        /// Called when the game starts saving.
        /// </summary>
        public static event Action WhenSaveStarts
        { add => Saver.WhenSaveStarts += value; remove => Saver.WhenSaveStarts -= value; }

        
        /// <summary>
        /// Called when the game has completed a save.
        /// </summary>
        public static event Action WhenSaveFinished
        { add => Saver.WhenSaveFinished += value; remove => Saver.WhenSaveFinished -= value; }

        
        /// <summary>
        /// Called when the game starts loading.
        /// </summary>
        public static event Action WhenLoadStarts
        { add => Saver.WhenLoadStarts += value; remove => Saver.WhenLoadStarts -= value; }

        
        /// <summary>
        /// Called when the game has finished loading.
        /// </summary>
        public static event Action WhenLoadFinished
        { add => Saver.WhenLoadFinished += value; remove => Saver.WhenLoadFinished -= value; }    



        /// <summary>
        /// Called when the game starts encoding.
        /// </summary>
        public static event Action WhenEncodingStarts
        { add => Saver.WhenEncodingStarts += value; remove => Saver.WhenEncodingStarts -= value; }    

        /// <summary>
        /// Called when the game has completed encoding. 
        /// </summary>
        public static event Action WhenEncodingFinished
        { add => Saver.WhenEncodingFinished += value; remove => Saver.WhenEncodingFinished -= value; }    


        /// <summary>
        /// Called when the game starts decoding. 
        /// </summary>
        public static event Action WhenDecodingStarts
        { add => Saver.WhenDecodingStarts += value; remove => Saver.WhenDecodingStarts -= value; }    

        /// <summary>
        /// Called when the game has finsihed decoding. 
        /// </summary>
        public static event Action WhenDecodingFinished
        { add => Saver.WhenDecodingFinished += value; remove => Saver.WhenDecodingFinished -= value; }    





        /// <summary>
        /// The class that manages saving and loading your game. 
        /// </summary>
        /// <returns></returns>
        static public Saver Saver { get; set; } = new Saver();
        
        /// <summary>
        /// Changing this changes the save files format.
        /// </summary>
        /// <value></value>
        static public SerializerType SerializerType { get => Saver.SerializerType; set => Saver.SerializerType = value; }
        

        /// <summary>
        /// The type of encoding used when encoding
        /// </summary>
        /// <value></value>
        static public EncoderType EncoderType {get => Saver.EncoderType; set =>  Saver.EncoderType = value; }



        /// <summary>
        /// Contains the paths to where the game and encryption keys are saved. Additionally, you can change the save file number, to 
        /// add or alter game save slots.
        /// </summary>
        static public ISavePather SaverPather => Saver.SavePather;
        
        /// <summary>
        /// The number of things that are saved within 1 update loop. 
        /// The greater the number the faster the save but the greater the tendency for the game to freeze during saving.  
        /// </summary>
        /// <value></value>
        static public int SaveUpdateThreshold { get => Saver.SaveUpdateThreshold; set => Saver.SaveUpdateThreshold = value;}
        
        /// <summary>
        /// The number of things that are loaded within 1 update loop.
        /// The greater the number the faster the load but the greater the tendency for the game to freeze during loading.  
        /// </summary>
        /// <value></value>
        static public int LoadUpdateThreshold { get => Saver.LoadUpdateThreshold; set => Saver.LoadUpdateThreshold = value;}

        /// <summary>
        /// Set true if you wish to encrypt data when saving or encoding, or if you need to decrypt data when loading.
        /// </summary>
        /// <value></value>
        static public bool Encrypt {get => Saver.Encrypt; set => Saver.Encrypt = value; }

        /// <summary>
        /// True if a load has been attempted since the game booted.
        /// </summary>
        static public bool LoadAttempted => Saver.LoadAttempted;

        /// <summary>
        /// True if data has been loaded since the game started.
        /// </summary>
        static public bool LoadSuccessful => Saver.DataLoaded;

        /// <summary>
        /// When data is encoded it can be found here.
        /// </summary>
        static public byte[] EncodedData =>  Saver.EcondedData;

        /// <summary>
        /// Return encoded and encrypted data.
        /// </summary>
        static public byte[][] EncryptedAndEncodedData => Saver.EncryptedAndEncodedData;


        /// <summary>
        /// Pass an ISaveable through this class to add it to the list of things to be saved. 
        /// </summary>
        /// <param name="saveable"></param>
        static public void AddToSave(ISaveable saveable) => Saver.AddToSave(saveable);

        /// <summary>
        /// Remove an ISaveable from the list of things to be saved.
        /// </summary>
        /// <param name="saveable">The ISaveable being removed</param>
        static public void RemoveFromSave(ISaveable saveable) => Saver.RemoveFromSave(saveable);

        /// <summary>
        /// Checks if the ISaveable is already added to save.
        /// </summary>
        /// <param name="saveable">The ISaveable being checked.</param>
        /// <returns></returns>
        static public bool SaveIncludes(ISaveable saveable) => Saver.SaveIncludes(saveable);

        /// <summary>
        /// Call this function to start a game save.
        /// </summary>
        static public void SaveGame() 
        {
            if(CoroutineHost == null)
                CoroutineHost = ReturnViableHost();

            Saver.SaveGame(CoroutineHost);
        } 

        /// <summary>
        /// Call this function to start a game save.
        /// </summary>
        /// <param name="host">Sets ProSavers CoroutineHost, which hosts Initialization, Save, Load and LateInitialization Coroutines.</param>
        static public void SaveGame(MonoBehaviour host)
        {
            string errorMessage = "The MonoBehaviour you passed into SaveGame(mono) is null! Because of this Saver.SaveGame(mono) was not called, and the game lickely did not save!";
            if(MonoBehaviourIsNull(host, errorMessage))
                return;
           
            CoroutineHost = host;
            Saver.SaveGame(host);
        }


        /// <summary>
        /// Call this function to start a game load.
        /// </summary>
        static public void LoadGame() 
        {
          if(CoroutineHost == null)
                CoroutineHost = ReturnViableHost();

          Saver.LoadGame(CoroutineHost);
        } 
        
        /// <summary>
        /// Call this function to start a game load.
        /// </summary>
        /// <param name="host">Sets ProSavers CoroutineHost, which hosts Initialization, Save, Load and LateInitialization Coroutines.</param>
        static public void LoadGame(MonoBehaviour host) 
        {
            string errorMessage = "The MonoBehaviour you passed into LoadGame(mono) is null! Because of this Saver.LoadGame(mono) was not called, and the game lickely did not load properly";
            if(MonoBehaviourIsNull(host, errorMessage))
                return;


            CoroutineHost = host;
            Saver.LoadGame(host); 
        } 

        /// <summary>
        /// Encodes the games data. When the process is finished the data can be retrieved in EncodedData or, if encrypted, in EncryptedAndEncodedData.
        /// </summary>
        static public void EncodeGame()
        {
            if(CoroutineHost == null)
                CoroutineHost = ReturnViableHost();
            
            Saver.EncodeGame(CoroutineHost);
        }

        /// <summary>
        /// Encodes the games data. When the process is finished the data can be retrieved in EncodedData or, if encrypted, in EncryptedAndEncodedData.
        /// </summary>
        /// <param name="host">Sets ProSavers CoroutineHost, which hosts Initialization, Save, Load and LateInitialization Coroutines.</param>
        static public void EncodeGame(MonoBehaviour host)
        {
            string errorMessage = "The MonoBehaviour you passed into EncodeGame(host, encypt) is null! Because of this Saver.EncodeGame(mono, encypt) was not called, and your game data was likley not encoded!";
            if(MonoBehaviourIsNull(host, errorMessage))
                return;
           
            CoroutineHost = host;
            Saver.EncodeGame(host);
        }


        /// <summary>
        /// Decodes game data and applies it to game state.
        /// </summary>
        /// <param name="rawData">The data that is decoded</param>
        /// <param name="key">The decryption key. Pass null if decryption not necessary.</param>
        /// <param name="iv">The decryption iv. Pass null iv decryption not necessary.</param>
        static public void DecodeData(byte[] rawData, byte[] key, byte[] iv)
        {
            if(CoroutineHost == null)
                CoroutineHost = ReturnViableHost();
            
            Saver.DecodeGame(CoroutineHost, rawData, key, iv);
        }

        /// <summary>
        /// Decodes game data and applies it to game state
        /// </summary>
        /// <param name="host">Sets ProSavers CoroutineHost, which hosts Initialization, Save, Load and LateInitialization Coroutines.</param>
        /// <param name="rawData">The data that is decoded</param>
        /// <param name="key">The decryption key. Pass null if decryption not necessary.</param>
        /// <param name="iv">The decryption iv. Pass null iv decryption not necessary.</param>
        static public void DecodeData(MonoBehaviour host, byte[] rawData,  byte[] key, byte[] iv)
        {
            string errorMessage = "The MonoBehaviour you passed into DecodeData(host, rawData) is null! Because of this Saver.DecodeData(mono, rawData) was not called, and your game data was likley not decoded!";
            if(MonoBehaviourIsNull(host, errorMessage))
                return;
           
            CoroutineHost = host;
            Saver.DecodeGame(host, rawData, key, iv);
        }


        /// <summary>
        /// Clears the data from RAM, but does not wipe data from drive.
        /// </summary>
        static public void ClearSaveData() => Saver.ClearSaveData();


        /// <summary>
        /// Deletes the game data.
        /// </summary>
        static public void DeleteGameData() => Saver.DeleteGameData();

        # endregion Save And Load

        # region Initializer
        /// <summary>
        /// Called when initialization finishes.
        /// </summary>
        public static event Action WhenInitializationFinished 
        {
          add => initializer.WhenFinished += value; remove => initializer.WhenFinished -= value;
        }
        private static Initializer initializer = new Initializer();
        /// <summary>
        /// Is true if scene initialization has been declared at any point since the scene has loaded.
        /// </summary>
        public static bool InitializationDeclared => initializer.InitializationDeclared;

        /// <summary>
        /// The number of IInitializables that have Initialize() called in one Update loop of the initialization process. 
        /// </summary>
        /// <value></value>
        public static int InitializationThreshold {get => initializer.InitializationUpdateThreshold; set => initializer.InitializationUpdateThreshold = value;}
         
        /// <summary>
        /// The amount of the initialization that has been completed. Is 0 if inititlization is not occurring.
        /// </summary>
        public static double InitializationPercentage => initializer.InitializationPercentage;
        
        /// <summary>
        /// Add an IInitializable to initialization.
        /// </summary>
        /// <param name="sceneLoadable"></param>
        public static void AddToInitialization(IInitializable initializable) 
          => initializer.AddToInitialization(initializable); 

        
        /// <summary>
        /// Remove an IInitializable from initialization.
        /// </summary>
        /// <param name="sceneLoadable"></param>
        public static void RemoveFromInitialization(IInitializable initializable)
          => initializer.RemoveFromInitialization(initializable);


        /// <summary>
        /// Checks if an IInitializable has been added to initialization. 
        /// </summary>
        /// <param name="initializable"></param>
        /// <returns></returns>
        public static bool InitializationIncludes(IInitializable initializable)
          => initializer.HasBeenAddedToInitialization(initializable);


        /// <summary>
        /// Starts the initialization process.
        /// </summary>
        /// <param name="mono">The MonoBehaviour needed to start the process.</param>
        public static void DeclareInitialization() 
        {
            if(InitializationDeclared)
                return;

            if(CoroutineHost == null)
                CoroutineHost = ReturnViableHost();

            initializer.DeclareInitialization(CoroutineHost);

            ScenePrepFinished = false;
        }
        
        /// <summary>
        /// Starts the initialization process.
        /// </summary>
        /// <param name="host">Sets ProSavers CoroutineHost, which hosts Initialization, Save, Load and LateInitialization Coroutines.</param>
        public static void DeclareInitialization(MonoBehaviour host)
        {
            if(InitializationDeclared)
                return;

            string errorMessage = "The MonoBehaviour you passed into DeclareInitialization(host) is null! Because of this initializer.DeclareInitialization(mono) was not called, and the game lickely did not start initialization.";
            if(MonoBehaviourIsNull(host, errorMessage))
                return;


          CoroutineHost = host;
          initializer.DeclareInitialization(CoroutineHost);
          WhenLateInitializationFinished += initializer.ClearInitialization;
          ScenePrepFinished = false;
        } 

        # endregion Initializer

        # region LateInitializer

        
        private static LateInitializer lateInitialization = new LateInitializer();

        /// <summary>
        /// Called when late initialization finishes.
        /// </summary>
        public static event Action WhenLateInitializationFinished { add => lateInitialization.WhenFinished += value; remove => lateInitialization.WhenFinished -= value; }

        /// <summary>
        /// Ensures that LateInitialization will be called as soon as loading data is finished
        /// </summary>
        public static void StartLateInitializationAfterLoad()
        {
            if(LateInitializationDeclared)
                return;

            WhenLateInitializationFinished += FinishScenePrep;


            if(CoroutineHost == null)
                CoroutineHost = ReturnViableHost();
            
            lateInitialization.StartLateInitializationAfterLoad(Saver, CoroutineHost);
        }

        /// <summary>
        /// Ensures that LateInitialization will be called as soon as loading data is finished
        /// </summary>
        /// <param name="host">Sets ProSavers CoroutineHost, which hosts Initialization, Save, Load and LateInitialization Coroutines.</param>
        public static void StartLateInitializationAfterLoad(MonoBehaviour host)
        {
            if(LateInitializationDeclared)
                return;


            string errorMessage = "The MonoBehaviour you passed into StartLateInitializationAfterLoad(host) is null! Because of this LateInitialization was not started.";
            if(MonoBehaviourIsNull(host, errorMessage))
                return;

            WhenLateInitializationFinished += FinishScenePrep;

            CoroutineHost = host;           
           
            lateInitialization.StartLateInitializationAfterLoad(Saver, CoroutineHost);
        }


        /// <summary>
        /// Ensures that LateInitialization will be called as soon as loading data is finished
        /// </summary>
        /// <param name="saver">The saver whose load finishing will start late initialization</param>
        public static void StartLateInitializationAfterLoad(Saver saver)
        {
            if(LateInitializationDeclared)
                return;

            if(Saver == null)
            {
                string error2Message = "The Saver you passed into StartLateInitializationAfterLoad(saver) is null! Because of this LateInitialization was not started.";

                if(Application.isEditor)
                    if(error2Message != null)
                        Debug.LogWarning(error2Message);
                return;

            }

            WhenLateInitializationFinished += FinishScenePrep;


            if(CoroutineHost == null)
                CoroutineHost = ReturnViableHost();
            
            lateInitialization.StartLateInitializationAfterLoad(saver, CoroutineHost);
        }



        /// <summary>
        /// Ensures that LateInitialization will be called as soon as loading data is finished
        /// </summary>
        /// <param name="saver">The saver whose load finishing will start late initialization</param>
        /// <param name="host">Sets ProSavers CoroutineHost, which hosts Initialization, Save, Load and LateInitialization Coroutines.</param>
        public static void StartLateInitializationAfterLoad(Saver saver, MonoBehaviour host)
        {
            if(LateInitializationDeclared)
                return;

            if(Saver == null)
            {
                string error2Message = "The Saver you passed into StartLateInitializationAfterLoad(saver, host) is null! Because of this LateInitialization was not started.";

                if(Application.isEditor)
                        Debug.LogWarning(error2Message);

                return;
            }


            string errorMessage = "The MonoBehaviour you passed into StartLateInitializationAfterLoad(saver, host) is null! Because of this LateInitialization was not started.";
            if(MonoBehaviourIsNull(host, errorMessage))
                return;



            WhenLateInitializationFinished += FinishScenePrep;

            CoroutineHost = host;           
            lateInitialization.StartLateInitializationAfterLoad(saver, CoroutineHost);
        }

        /// <summary>
        /// Starts late initialization instantly.
        /// </summary>
        public static void StartLateInitializationNow()
        {
             WhenLateInitializationFinished += FinishScenePrep;

            if(CoroutineHost == null)
                CoroutineHost = ReturnViableHost();

            lateInitialization.StartLateInitializationNow(CoroutineHost);
        }

        /// <summary>
        /// Starts late initialization instantly
        /// </summary>
        /// <param name="host">Sets ProSavers CoroutineHost, which hosts Initialization, Save, Load and LateInitialization Coroutines.</param>
        public static void StartLateInitializationNow(MonoBehaviour host)
        {
            WhenLateInitializationFinished += FinishScenePrep;

            string errorMessage = "The MonoBehaviour you passed into StartLateInitialization(host) is null! Because of this StartLateInitialization was not started.";
            if(MonoBehaviourIsNull(host, errorMessage))
                return;


            CoroutineHost = host;
            lateInitialization.StartLateInitializationNow(CoroutineHost);
        }

        /// <summary>
        /// Instantly ends scene preparation, skipping late initialization. 
        /// </summary>
        public static void FinishScenePrepNow()
        {
            WhenLateInitializationFinished += FinishScenePrep;
            lateInitialization.SkipLateInitialization();
        }

        /// <summary>
        /// Ensures that late initialization will not be called after data is loaded, but instead scene prep will just end.
        /// </summary>
        public static void SkipLateInitializationAfterLoad()
        {
            WhenLateInitializationFinished += FinishScenePrep;

            if(CoroutineHost == null)
                CoroutineHost = ReturnViableHost();

            lateInitialization.SkipLateInitiAfterLoadAttempt(Saver, CoroutineHost);
        }

        /// <summary>
        /// Ensures that Late Initialization will not be called after data is loaded, but instead scene prep will end
        /// </summary>
        /// <param name="host">Sets ProSavers CoroutineHost, which hosts Initialization, Save, Load and LateInitialization Coroutines.</param>
        public static void SkipLateInitializationAfterLoad(MonoBehaviour host)
        {

            string errorMessage = "The MonoBehaviour you passed into SkipLateInitializationAfterLoad(host) is null! Because of this CompleteScenePrep may have not been called.";
            if(MonoBehaviourIsNull(host, errorMessage))
                return;

            WhenLateInitializationFinished += FinishScenePrep;

            CoroutineHost = host;
            lateInitialization.SkipLateInitiAfterLoadAttempt(Saver, CoroutineHost);

        }


        /// <summary>
        /// Ensures that Late Initialization will not be called after data is loaded, but instead scene prep will end
        /// </summary>
        /// <param name="saver">The saver whose load finishing will finish sceneprep</param>
        public static void SkipLateInitializationAfterLoad(Saver saver)
        {

             if(Saver == null)
            {
                string error2Message = "The Saver you passed into SkipLateInitializationAfterLoad(saver) is null! Because of this CompleteScenePrep may have not been called.";

                if(Application.isEditor)
                    if(error2Message != null)
                        Debug.LogWarning(error2Message);
                return;

            }

            WhenLateInitializationFinished += FinishScenePrep;

            if(CoroutineHost == null)
                CoroutineHost = ReturnViableHost();

            lateInitialization.SkipLateInitiAfterLoadAttempt(saver, CoroutineHost);
            
        }


        /// <summary>
        /// Ensures that Late Initialization will not be called after data is loaded, but instead scene prep will end
        /// </summary>
        /// <param name="saver">The saver whose load finishing will finish sceneprep</param>
        /// <param name="host">Sets ProSavers CoroutineHost, which hosts Initialization, Save, Load and LateInitialization Coroutines.</param>
        public static void SkipLateInitializationAfterLoad(Saver saver, MonoBehaviour host)
        {

            if(Saver == null)
            {
                string error2Message = "The Saver you passed into SkipLateInitializationAfterLoad(saver) is null! Because of this CompleteScenePrep may have not been called.";

                if(Application.isEditor)
                    if(error2Message != null)
                        Debug.LogWarning(error2Message);
                return;

            }

            string errorMessage = "The MonoBehaviour you passed into SkipLateInitializationAfterLoad(host) is null! Because of this CompleteScenePrep may have not been called.";
            if(MonoBehaviourIsNull(host, errorMessage))
                return;




            WhenLateInitializationFinished += FinishScenePrep;
            CoroutineHost = host;
            lateInitialization.SkipLateInitiAfterLoadAttempt(saver, CoroutineHost);
        }

        /// <summary>  
        /// Returns true if late initialization is declared. Note, that being "declared" is not the same as running.
        /// LateInitialization starts on the frame in which loading data from drive or server is completed, not at the moment it is declared.
        /// </summary>  
        public static bool LateInitializationDeclared => lateInitialization.LateInitializationDeclared;
        
        /// <summary>  
        /// This returns the amount of ILateInitializables that have their function LateInitialization() called in a single Update loop durring late initalization. 
        /// The greater the number the faster the late initialization but the greater the tendency for the game to freeze during late initialization.
        /// </summary>  
        public static int LateInitializationThreshold { get => lateInitialization.LateInitializerUpdateThreshold; set => lateInitialization.LateInitializerUpdateThreshold = value; }
        
        /// <summary>  
        /// Returns the percentage of the late initialization that has been completed and returns 0 when late initialization is not occurring.
        /// </summary>  
        public static double LateInitializationPercentage => lateInitialization.LateInitializerPercentage;

        /// <summary>  
        /// Used to add an ILateInitializableable to the LateInitalization.
        /// <param name="lateInitializable">The object added to the load.</param>
        /// </summary>  
        public static void AddToLateInitialization(ILateInitializable lateInitializable) 
        => lateInitialization.AddToLateInitialization(lateInitializable); 

        /// <summary>  
        /// Used to remove an ILateInitializable from the late initialization. 
        /// <param name="lateInitializable">The object removed from the load.</param>
        /// </summary>  
        public static void RemoveFromLateInitialization(ILateInitializable lateInitializable)
        => lateInitialization.RemoveFromLateInitialization(lateInitializable);

        /// <summary>
        /// Checks if an ILateInitializable has been added to late initialization.
        /// </summary>
        /// <param name="lateInitializable"></param>
        /// <returns></returns>
        public static bool LateInitializationIncludes(ILateInitializable lateInitializable)
        => lateInitialization.HasBeenAddedToLateInitialization(lateInitializable);

        # endregion LateInitializer
    
        # region SceneReady

        /// <summary>
        /// Returns true if initialization, late initialization and complete scene prep have finished, false otherwise
        /// </summary>
        /// <value></value>
        public static bool ScenePrepFinished {get; private set; } = false;

        /// <summary>
        /// The percentage of the scenes preparation that is completed.
        /// </summary>
        /// <returns></returns>
        public static double SceneReadyPercentage 
        {
          get 
            {
                if(LoadAttempted)
                    if(!LoadSuccessful)
                        return InitializationPercentage;
                  
                return (InitializationPercentage * .5) + (LateInitializationPercentage * .5);
            }
        } 

        private static Dictionary<UnityEngine.Object, Action> ObjectsSubToOnCompleteScenePrep = new Dictionary<UnityEngine.Object, Action>();
        
        /// <summary>
        /// Add an action to the collection of actions invoked on CompleteScenePrep().
        /// </summary>
        /// <param name="obj">The unity object whose method is being added</param>
        /// <param name="WhenScenePrepComplete">The method the object would have called</param>
        public static void AddToCompleteScenePrep(UnityEngine.Object obj, Action WhenScenePrepComplete)
        {
            if(!SubscribedToCompleteScenePrep(obj))
                ObjectsSubToOnCompleteScenePrep.Add(obj, WhenScenePrepComplete);
        }

        /// <summary>
        /// Checks if an object has been added to CompleteSecenPrep.
        /// </summary>
        /// <param name="obj">The object being checked</param>
        /// <returns></returns>
        public static bool SubscribedToCompleteScenePrep(UnityEngine.Object obj) => 
            ObjectsSubToOnCompleteScenePrep.ContainsKey(obj) ? true : false;

        /// <summary>
        /// Removes an object and any action it is supposed to invoke on CompleteScenePrep from having that object's action invoked on CompleteScenePrep.
        /// </summary>
        /// <param name="obj">The object being removed</param>
        public static void RemoveFromCompleteScenePrep(UnityEngine.Object obj) 
        {
            if(SubscribedToCompleteScenePrep(obj))
                ObjectsSubToOnCompleteScenePrep.Remove(obj);        
        }
        private static void FinishScenePrep()
        {
            foreach(Action act in ObjectsSubToOnCompleteScenePrep.Values)
            {
                if(act != null)
                    act.Invoke();
            }
            WhenLateInitializationFinished -= FinishScenePrep;
            ObjectsSubToOnCompleteScenePrep.Clear();
            ScenePrepFinished = true;
        }

        # endregion SceneReady
        private static bool MonoBehaviourIsNull(MonoBehaviour mono, string errorMessage)
        {
            bool monoIsNull;
            try
            {
                monoIsNull = mono == null ? true : false;
            }
            catch
            {
                monoIsNull = true;
            }

            if(monoIsNull)
                if(Application.isEditor)
                    if(errorMessage != null)
                        Debug.LogWarning(errorMessage);

            return monoIsNull;
        }
        private static MonoBehaviour ReturnViableHost()
        {
            MonoBehaviour[] monos = UnityEngine.Object.FindObjectsOfType<MonoBehaviour>();

            foreach(MonoBehaviour m in monos)
            {
                if(m is IHostable)
                {
                    IHostable ini = (IHostable)m;

                    if(ini.CanHost)
                    {
                     return m;
                    }
                }
            }

           if(monos.Length > 0)
            return monos[0];
          else 
            return null;
        }
    }
}