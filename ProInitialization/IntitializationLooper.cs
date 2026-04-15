using System;
using System.Collections;
using System.Collections.Generic;
using ProTools.Animloopers;
using UnityEngine;

namespace ProTools.Initialization 
{

    public class InitializationLooper : IAnimlooper, IAnimloopbookender
    {
        public event Action InBeginning;
        public event Action WhenFinished;
        public event Action<AnimlooperState> AnimlooperStateChanged;
        public AnimlooperState CurrentState => looper != null ? looper.CurrentState : default;
        Animlooper looper;
        
        List<IInitializable> loaded;
        int updateThreshold;
        int initialLoadSize;

        public double LoadPercentage => (double)(initialLoadSize - loaded.Count) / (double)initialLoadSize;


        public InitializationLooper(int updateThreshold, List<IInitializable> loaded)
        {
            initialLoadSize = loaded.Count;
            this.updateThreshold = updateThreshold;

            this.loaded = loaded;
            looper = new Animlooper(() => loaded.Count > 0, null);
            
            
            looper.InBeginning += () => InBeginning?.Invoke();
            looper.WhenFinished += () => WhenFinished?.Invoke();
            looper.AnimlooperStateChanged += (AnimlooperState) => AnimlooperStateChanged?.Invoke(AnimlooperState);
            looper.AfterYield += InitializeSome;
        }

        private void InitializeSome()
        {
            InitializationComparer comparer = new InitializationComparer();
            loaded.Sort(comparer); // we sort each loader incase of late joiners

            List<IInitializable> remove = new List<IInitializable>();

            int threshold = updateThreshold < loaded.Count ? updateThreshold : loaded.Count;

            for(int i = 0; i < threshold; i ++)
            {             
                IInitializable initializable = loaded[i];
                initializable.Initialize();

                if(loaded.Count == 0) // can happen in Initialize() clears looper, like WhenSecenReady is called
                    return;
                
                if(loaded.Contains(initializable)) // we check in case .Initialize() removed initializable from list
                    remove.Add(initializable);

                threshold = updateThreshold < loaded.Count ? updateThreshold  : loaded.Count; // we need to reset threshold incase num changed durring loop

            }


            foreach(IInitializable s in remove)
            {
                if(loaded.Contains(s)) // we check again in case some other func removed before this
                    loaded.Remove(s);
            }
                    
        }


        public void Pause() => looper?.Pause();
        public void Resume() => looper?.Resume();
        public IEnumerator Run() => looper?.Run();
        public void CallInBeginning() => InBeginning?.Invoke();
        public void CallWhenFinished() => WhenFinished?.Invoke();

        public void Dispose()
        {
            InBeginning = null;
            WhenFinished = null;
            AnimlooperStateChanged = null;
            looper?.Dispose();
        }
    }
}