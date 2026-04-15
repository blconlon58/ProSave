using UnityEngine;
using ProTools.Initialization;
using ProTools.SaveCore;
using System.Reflection;
using UnityEngine.SceneManagement;
using System.Linq;

namespace ProTools.Saver
{
    
    /// <summary>
    /// A class that can be set as a singleton and is effective at saving and loading data. A good class to use for managing game data.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public abstract class ProSaveMonoBehaviour<T> : MonoBehaviour, IHostable, ILateInitializable, ISaveable
    { 
        /// <summary>
        /// The global instance for this singleton implementation
        /// </summary>
        /// <value></value>
        public static T Data {get; private set; }


        /// <summary>
        /// The specific instance of the object. When implimenting write MyInstance => this;
        /// </summary>
        /// <value></value>
        public abstract T MyInstance { get; }

        /// <summary>
        /// If true sets this as a singleton.
        /// </summary>
        public bool makeSingleton = true;

        /// <summary>
        /// Determines if and when this object will be destroyed after new scenes are loaded.
        /// </summary>
        public DestroyOnLoadOptions destroyOnLoad = DestroyOnLoadOptions.DO_NOT_DESTROY;

        /// <summary>
        /// The scenes which, when loaded, will cause this object to be destroyed. This is only relevant when DestoryOnLoadOptions is set to DestroyOnSpecificLoads.
        /// </summary>
        public string[] scenesToDestoryOn;



        /// <summary>
        /// Determines the conditions when a load should be attempted from the drive / server.
        /// </summary>
        public bool canHost = true;

        /// <summary>
        /// Determines the conditions when a load should be attempted from the drive / server.
        /// </summary>
        public bool CanHost { get => canHost; set => canHost = value; }
        

        /// <summary>
        /// Determines whether or not this class should be added to initialization.
        /// </summary>
        public bool includeInInitialization = true;
        
        /// <summary>
        /// Determines whether or not this class should be added to initialization.
        /// </summary>
        public bool IncludeInInitialization  { get => includeInInitialization; set => includeInInitialization = value; }
        

        /// <summary>
        /// Determines the order in which a particular object should be called during initialization. Lower numbers occur first.
        /// </summary>
        public int initializationWeight = -1;
        
        /// <summary>
        /// Determines the order in which a particular object should be called during initialization. Lower numbers occur first.
        /// </summary>
        public int InitializationWeight  { get => initializationWeight; set => initializationWeight = value; }
        

        /// <summary>
        /// Determines whether or not this class should be added to late initialization.
        /// </summary>
        public bool includeInLateInitialization = true;
        
        /// <summary>
        /// Determines whether or not this class should be added to late initialization.
        /// </summary>
        public bool IncludeInLateInitialization  { get => includeInLateInitialization; set => includeInLateInitialization = value; }


        /// <summary>
        /// Determines the order in which a particular object should be called during late initialization. 
        /// Lower numbers occur first. It is best practice to have LateInitialize weight set to a number greater than 0.
        public int lateInitializationWeight = 1;
        
        /// <summary>
        /// Determines the order in which a particular object should be called during late initialization. 
        /// Lower numbers occur first. It is best practice to have LateInitialize weight set to a number greater than 0.
        /// </summary>
        public int LateInitializationWeight  { get => lateInitializationWeight; set => lateInitializationWeight = value; }
        



        /// <summary>
        /// Determines the order in which a particular object is saved during saving. Lower numbers occur first.
        /// </summary>
        protected int saveGameWeight;

        /// <summary>
        /// Determines the order in which a particular object is saved during saving. Lower numbers occur first.
        /// </summary>
        /// <value></value>
        public int SaveGameWeight { get => saveGameWeight; set => saveGameWeight = value; }
        

        
        /// <summary>
        /// Determines the order in which a particular object is loaded during loading. Lower numbers occur first.
        /// </summary>
        protected int loadGameWeight;

        /// <summary>
        /// Determines the order in which a particular object is loaded during loading. Lower numbers occur first.
        /// </summary>
        public int LoadGameWeight { get => loadGameWeight; set => loadGameWeight = value; }



        /// <summary>
        /// Determines whether or not this class should call the CompleteScenePrep() function.
        /// </summary>
        public bool callCompleteScenePrep;

        /// <summary>
        /// Determines whether or not this class should call the CompleteScenePrep() function.
        /// </summary>
        public bool CallCompleteScenePrep { get => callCompleteScenePrep; set => callCompleteScenePrep = value; }

        

        /// <summary>
        /// Determines whether or not this class should be added to the save.
        /// </summary>
        public bool addToSave = true; 

        /// <summary>
        /// Determines whether or not this class should be added to the save.
        /// </summary>
        /// <value></value>
        public bool AddToSave { get => addToSave; set => addToSave = value; }

        private bool destroyOnSpawn;

        /// <summary>
        /// Sets this object as a singleton if makeSingleton == true.
        /// Sets this object to not be destoyed on load, or destorys it, depeneding on what destroyOnLoad is set to.
        /// Adds this to initialization if CallInitialize == true, to LateInitialize if CallLateInitialize == true, to Save and Load if 
        /// AddToSave == true, and to CompleteScenePrep if CallCompleteScenePrep == true.
        /// Also, declares Initialization if not already declared. 
        /// </summary>
        public virtual void Awake()
        {
            SetSingletonState();
            SetDestoyOnLoad();
            if(!destroyOnSpawn)
                DefaultAwake();
        }


        private void SetSingletonState()
        {
            if(makeSingleton)
            {
                if(Data == null)
                {
                    Data = MyInstance;
                }
                else 
                {
                    destroyOnSpawn = true;
                    Destroy(gameObject);
                }
            }
        }

        private void SetDestoyOnLoad()
        {
            if(destroyOnLoad == DestroyOnLoadOptions.DO_NOT_DESTROY)
                    DontDestroyOnLoad(gameObject);

             if(destroyOnLoad == DestroyOnLoadOptions.DESTROY_ON_SPECIFIC_LOADS)
                {
                     DontDestroyOnLoad(gameObject);
                     SceneManager.sceneLoaded += DestoryOnSpecificLoads;
                }

        }


        // Note the reason we copy code instead of inheriting is to get this to play nice with Unity Editor, so addToSave can be default true
        void DefaultAwake()
        {
            if(CanHost)
                if(ProSaver.CoroutineHost == null)
                    ProSaver.CoroutineHost = this;
            
            if(IncludeInInitialization)
            {

                ProSaver.DeclareInitialization();  

                if(ProSaver.InitializationPercentage < 1)
                {
                    ProSaver.AddToInitialization(this);
                }
                else 
                  Initialize();  
            }

            if(IncludeInLateInitialization)
            {
                if(ProSaver.LateInitializationPercentage < 1)
                    ProSaver.AddToLateInitialization(this);
                else 
                    LateInitialize();
            }

            if(CallCompleteScenePrep)
                ProSaver.AddToCompleteScenePrep(this, CompleteScenePrep);

            
            if(AddToSave)
                ProSaver.AddToSave(this);
        }

        private void DestoryOnSpecificLoads(Scene scene, LoadSceneMode loadSceneMode)
        {
            if (scenesToDestoryOn.Contains(scene.name))
            {
                Data = default;
                SceneManager.sceneLoaded -= DestoryOnSpecificLoads;
               
                destroyOnSpawn = true;
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// The function that is called during initialization. Use this to set up your games state before data is loaded from the drive or server.
        /// </summary>
        public virtual void Initialize()
        {
        }

        
        /// <summary>
        /// The function that is called during LateInitialize. Use this to set up your games state after data is loaded from the drive or server.
        /// </summary>
        public virtual void LateInitialize()
        {
        }


        /// <summary>
        /// This function is called when all scene initialization and LateInitializations are completed. 
        /// Note that all classes that implement this call it on the same frame, so be wary of throttling.
        /// </summary>
        public virtual void CompleteScenePrep()
        {

        }


        /// <summary>
        /// Removes this from initialization, LateInitialization and save, if still included.
        /// </summary>
        public virtual void OnDestroy()
        {
            CheckAndUnsub();
        }

        void CheckAndUnsub()
        {
            if(!destroyOnSpawn) // must be Data then
                Data = default;

            if(ProSaver.InitializationIncludes(this))
                ProSaver.RemoveFromInitialization(this);

            if(ProSaver.LateInitializationIncludes(this))
                ProSaver.RemoveFromLateInitialization(this);

            if(ProSaver.SaveIncludes(this))
                ProSaver.RemoveFromSave(this); 
        }


    }
}