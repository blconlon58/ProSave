using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using System;

namespace ProTools.Initialization
{   

     public class LateInitializer : IDisposable
     {
        private ILateInitializationTrigger trigger;
        private MonoBehaviour host; 

        public bool LateInitializationDeclared {get; private set; }
        public int LateInitializerUpdateThreshold = 10;
        public double LateInitializerPercentage => lateInitializerLooper != null ? lateInitializerLooper.LoadPercentage : 0;


        public event Action WhenFinished;
        private List<ILateInitializable> lateInitiablizableList = new List<ILateInitializable>();
        private LateInitializerLooper lateInitializerLooper;
        private Coroutine lateInitializerCoroutine;


        public void AddToLateInitialization(ILateInitializable lateInitializable) 
        {
           if(lateInitializable == null)
            {
                if(Application.isEditor)
                {
                   throw new Exception("The ILateInitializable you are trying to add is null.");
                }

                return;
            }

            if(!HasBeenAddedToLateInitialization(lateInitializable))
              lateInitiablizableList.Add(lateInitializable);
        }
           

        public void RemoveFromLateInitialization(ILateInitializable lateInitializable)
        {
            if(lateInitializable == null)
            {
                if(Application.isEditor)
                {
                   throw new Exception("The ILateInitializable you are trying to remove is null.");
                }

                return;
            }

            if(HasBeenAddedToLateInitialization(lateInitializable))
                lateInitiablizableList.Remove(lateInitializable);
        }

        public bool HasBeenAddedToLateInitialization(ILateInitializable lateInitializable)
        {
            if(lateInitializable == null)
            {
                if(Application.isEditor)
                {
                   throw new Exception("The lateInitializable you are checking in HasBeenAddedToLateInitialization is null.");
                }
                return false;
            }

            if(lateInitiablizableList.Contains(lateInitializable))
              return true;
            else
              return false;
        }

         public void StartLateInitializationNow(MonoBehaviour host)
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

            if(!hostFound)
            {
               if(Application.isEditor)
               {
                  Debug.LogWarning("The MonoBehaviour that is supposed to host the LateInitialize is null. Did you delete it inbetween declaring lateInitialize and lateInitialize starting? Because of this lateInitialize did not run.");
               }
               return;
            }

            this.host = host;
            LateInitializationDeclared = true;
            lateInitializerLooper = new LateInitializerLooper(LateInitializerUpdateThreshold, lateInitiablizableList);
            lateInitializerLooper.WhenFinished += CallWhenFinishedAndUnSub;
            lateInitializerLooper.WhenFinished += ClearLateInitializationAndUnSub;
            lateInitializerCoroutine = host.StartCoroutine(lateInitializerLooper.Run());
            SceneManager.sceneUnloaded += ClearLateInitializationAndUnSub;
         }

         public void StartLateInitializationAfterLoad(ILateInitializationTrigger trigger, MonoBehaviour host)
         {
            if(LateInitializationDeclared)
               return;

            this.host = host;
            this.trigger = trigger;
            LateInitializationDeclared = true;
            trigger.WhenLateIntializationTriggered += StartLateInitiAfterLoadAttempt;
         }

         private void StartLateInitiAfterLoadAttempt()
         {
            StartLateInitializationNow(host); 
            trigger.WhenLateIntializationTriggered  -= StartLateInitiAfterLoadAttempt;
         }


         public void SkipLateInitiAfterLoadAttempt(ILateInitializationTrigger trigger, MonoBehaviour host)
         {
            this.host = host;
            this.trigger = trigger;
            LateInitializationDeclared = true;
            trigger.WhenLateIntializationTriggered  += StartSkipOfLateInitiAfterLoadAttempt;
         }

         private void StartSkipOfLateInitiAfterLoadAttempt()
         {
            SkipLateInitialization();
            trigger.WhenLateIntializationTriggered  -= StartSkipOfLateInitiAfterLoadAttempt;
         }


         public void SkipLateInitialization()
         {
            WhenFinished?.Invoke();
         }


         private void CallWhenFinishedAndUnSub()
         {
            WhenFinished?.Invoke();
            if(lateInitializerLooper != null)
               lateInitializerLooper.WhenFinished -= CallWhenFinishedAndUnSub;
         }
         private void ClearLateInitializationAndUnSub()
         {
            ClearLateInitialization();
            if(lateInitializerLooper != null)
               lateInitializerLooper.WhenFinished -= ClearLateInitializationAndUnSub;
         }

         private void ClearLateInitializationAndUnSub(Scene scene)
         {
           ClearLateInitializationAndUnSub();
         }

         public void ClearLateInitialization()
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
                   if(lateInitializerCoroutine != null)
                     host.StopCoroutine(lateInitializerCoroutine);
               }
   

            LateInitializationDeclared = false;
            lateInitializerLooper = null;
            lateInitiablizableList =  ReturnCurrentLateInitializableList();
            host = null;
         }


         private List<ILateInitializable> ReturnCurrentLateInitializableList()
         {
            List<ILateInitializable> freshList = new List<ILateInitializable>();
            int length = lateInitiablizableList.Count;

            for(int i = 0; i < length; i ++)
            {
               bool isNull;
               try
               {
                  isNull = lateInitiablizableList[i] == null ? true : false;
               }
               catch
               {
                  isNull = true;
               }

               if(!isNull)
               {
                  freshList.Add(lateInitiablizableList[i]);
               }
            }

            return freshList;
         }

     
         public void Dispose()
         {
            WhenFinished = null;
            lateInitializerLooper?.Dispose();
         }
     }

}