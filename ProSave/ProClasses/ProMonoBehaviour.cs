using UnityEngine;
using ProTools.Initialization;
using ProTools.SaveCore;
using System.Reflection;

namespace ProTools.Saver
{
    
    /// <summary>
    /// A class that inherits from MonoBehaviour and implements the IHostable, ILateIntialized and ISaveable interfaces.
    /// This class also subscribes to initialization and late initialization by default, but has to be added to save.
    /// </summary>
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class ProMonoBehaviour : MonoBehaviour, IHostable, ILateInitializable, ISaveable
    { 
        /// <summary>
        /// Determines whether or not this class can host initialization, late initialization, save/load and other ProSaver operations. True by default.
        /// </summary>
        public bool canHost = true;

        /// <summary>
        /// Determines whether or not this class can host initialization, late initialization, save/load and other ProSaver operations. True by default.
        /// </summary>
        public bool CanHost { get => canHost; set => canHost = value; }

        /// <summary>
        /// Determines whether or not this class should be added to initialization. True by default.
        /// </summary>
        public bool includeInInitialization = true;
        
        /// <summary>
        /// Determines whether or not this class should be added to initialization. True by default.
        /// </summary>
        public bool IncludeInInitialization  { get => includeInInitialization; set => includeInInitialization = value; }
        
        /// <summary>
        /// Determine the order in which a particular object should be called during initialization. Lower numbers occur first.
        /// It is best practice to have intialiation weight set with negative numbers, but to call game load on initalization weight of 0.
        /// Is -1 by default.
        /// </summary>
        public int initializationWeight = -1;
        
        /// <summary>
        /// Determine the order in which a particular object should be called during initialization. Lower numbers occur first.
        /// It is best practice to have intialiation weight set with negative numbers, but to call game load on initalization weight of 0.
        /// Is -1 by default.   
        /// </summary>
        public int InitializationWeight  { get => initializationWeight; set => initializationWeight = value; }

        
        /// <summary>
        /// Determines whether or not this class should be added to late initialization. True by default.
        /// </summary>
        public bool includeInLateInitialization = true;
        
        /// <summary>
        /// Determines whether or not this class should be added to late initialization. True by default.
        /// </summary>
        public bool IncludeInLateInitialization { get => includeInLateInitialization; set => includeInInitialization = value; }

        
        /// <summary>
        /// Determines the order in which a particular object should be called during late initialization. Lower numbers occur first
        /// It is best practice to have LateInitialize weight set to a number greater than 0.
        /// Is 1 by default
        /// </summary>
        public int lateInitializationWeight = 1;
        
        /// <summary>
        /// Determines the order in which a particular object should be called during late initialization. Lower numbers occur first
        /// It is best practice to have LateInitialize weight set to a number greater than 0.
        /// </summary>
        public int LateInitializationWeight { get => lateInitializationWeight; set => lateInitializationWeight = value; }
        
        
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
        public bool addToSave = false;

        /// <summary>
        /// Determines whether or not this class should be added to the save.
        /// </summary>
        /// <value></value>
        public bool AddToSave { get => addToSave; set => addToSave = value; }

        /// <summary>
        /// Adds this to initialization if CallInitialize == true, to LateInitialize is CallLateInitialize == true, to Save and Load if 
        /// AddToSave == true, and to CompleteScenePrep if CallCompleteScenePrep == true.
        /// Also, declares Initialization if not already declared. 
        /// </summary>
        public virtual void Awake()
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


        /// <summary>
        /// The function that is called during initialization. Use this to set up your games state before data is loaded from the drive or server.
        /// </summary>
        public virtual void Initialize()
        {
        }

        
        /// <summary>
        /// The function that is called during late initialization. Use this to set up your games state after data is loaded from the drive or server.
        /// </summary>
        public virtual void LateInitialize()
        {
        }


        /// <summary>
        /// This function is called when all scene initialization and late initializations are completed. 
        /// Note that all classes that implement this call it on the same frame, so be wary of throttling.
        /// </summary>
        public virtual void CompleteScenePrep()
        {

        }


        /// <summary>
        /// Removes this from initialization, late initialization and save, if still included
        /// </summary>
        public virtual void OnDestroy()
        {
            CheckAndUnsub();
        }

        void CheckAndUnsub()
        {
            if(ProSaver.InitializationIncludes(this))
                ProSaver.RemoveFromInitialization(this);

            if(ProSaver.LateInitializationIncludes(this))
                ProSaver.RemoveFromLateInitialization(this);

            if(ProSaver.SaveIncludes(this))
                ProSaver.RemoveFromSave(this);
        }
    }
}