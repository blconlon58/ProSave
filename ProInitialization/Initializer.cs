using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using System;

namespace ProTools.Initialization
{
      
     public class Initializer: IDisposable
     {

        public bool InitializationDeclared {get; private set; }
        public int InitializationUpdateThreshold = 10;
        public double InitializationPercentage => intitializationLooper != null ? intitializationLooper.LoadPercentage : 0;
        public event Action WhenStarted;
        public event Action WhenFinished;
        private List<IInitializable> initializedList = new List<IInitializable>();
        private InitializationLooper intitializationLooper;
        private Coroutine initializationCoroutine;


        public void AddToInitialization(IInitializable initializeable)
        {
            if(initializeable == null)
            {
                if(Application.isEditor)
                {
                   throw new Exception("The IInitializable you are trying to add is null.");
                }

                return;
            }

            if(!HasBeenAddedToInitialization(initializeable))
              initializedList.Add(initializeable);
        }
          

        public void RemoveFromInitialization(IInitializable initializeable)
        {
            if(initializeable == null)
            {
                if(Application.isEditor)
                {
                   throw new Exception("The IInitializable you are trying to remove is null.");
                }

                return;
            }

            if(HasBeenAddedToInitialization(initializeable))
              initializedList.Remove(initializeable);
        }
                 


        public bool HasBeenAddedToInitialization(IInitializable initializeable)
        {
            if(initializeable == null)
            {
                if(Application.isEditor)
                {
                   throw new Exception("The initializeable you are checking in HasBeenAddedToInitialization is null.");
                }
                return false;
            }

            if(initializedList.Contains(initializeable))
              return true;
            else
              return false;
        }
         
         private MonoBehaviour host;


         public void DeclareInitialization(MonoBehaviour host)
         {
            if(InitializationDeclared)
               return;
            
            InitializationDeclared = true;
            this.host = host;

            // this needs to be offically called on sceneloaded so that the entire initalized list can be compiled
            SceneManager.sceneLoaded += StartInitialization;
            SceneManager.sceneUnloaded += ClearInitialization;

         }

         private void StartInitialization(Scene scene, LoadSceneMode loadSceneMode)
         {
            intitializationLooper = new InitializationLooper(InitializationUpdateThreshold, initializedList);
            intitializationLooper.InBeginning += () => WhenStarted?.Invoke();
            intitializationLooper.WhenFinished += () => WhenFinished?.Invoke();
            initializationCoroutine = host.StartCoroutine(intitializationLooper.Run());
            SceneManager.sceneLoaded -= StartInitialization;
         }

         private void ClearInitialization(Scene scene)
         {
            ClearInitialization();
            SceneManager.sceneUnloaded -= ClearInitialization;
         }

         public void ClearInitialization()
         {
               bool hostFound;
               try
               {
                  hostFound = host != null ? true : false;
               }
               catch
               {
                  hostFound = false;
               }

               if(hostFound)
               {
                   if(initializationCoroutine != null)
                   {
                     host.StopCoroutine(initializationCoroutine);
                   }
               }
                  
               InitializationDeclared = false;
               intitializationLooper = null;
               initializedList = ReturnCurrentInitailizationList();
               host = null;
         }

         private List<IInitializable> ReturnCurrentInitailizationList()
         {
            List<IInitializable> freshList = new List<IInitializable>();
            int length = initializedList.Count;

            for(int i = 0; i < length; i ++)
            {
               bool isNull;
               try
               {
                  isNull = initializedList[i] == null ? true : false;
               }
               catch
               {
                  isNull = true;
               }

               if(!isNull)
               {
                  freshList.Add(initializedList[i]);
               }
            }

            return freshList;
         }

        public void Dispose()
        {
            WhenStarted = null;
            WhenFinished = null;
            intitializationLooper?.Dispose();
        }
    }

}