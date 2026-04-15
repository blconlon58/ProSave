using System;
using System.Collections;
using System.Collections.Generic;
using ProTools.Animloopers;
using UnityEngine;

namespace ProTools.Initialization 
{

    public class LateInitializerLooper : IAnimlooper, IAnimloopbookender
    {

        public event Action WhenFinished;
        public event Action InBeginning;
        public event Action<AnimlooperState> AnimlooperStateChanged;


        public AnimlooperState CurrentState => looper != null ? looper.CurrentState : default;
        Animlooper looper;
        


        List<ILateInitializable> loaded;
        int updateThreshold;
        int initialLoadSize;


        public double LoadPercentage => (double)(initialLoadSize - loaded.Count) / (double)initialLoadSize;
        public LateInitializerLooper(int updateThreshold, List<ILateInitializable> loaded)
        {
            initialLoadSize = loaded.Count;
            this.updateThreshold = updateThreshold;
            this.loaded = loaded;
            looper = new Animlooper(() => loaded.Count > 0, null);

            looper.InBeginning += () => InBeginning?.Invoke();
            looper.WhenFinished += () => WhenFinished?.Invoke();
            looper.AnimlooperStateChanged += (AnimlooperState) => AnimlooperStateChanged?.Invoke(AnimlooperState);
            looper.AfterYield += LateInitializeSome;
        }

        private void LateInitializeSome()
        {
            LateInitializationComparer comparer = new LateInitializationComparer();
            loaded.Sort(comparer); // we sort each load incase of late here joiners

            List<ILateInitializable> remove = new List<ILateInitializable>();

            int threshold = updateThreshold < loaded.Count ? updateThreshold  : loaded.Count;
            for(int i = 0; i < threshold; i ++)
            {
                ILateInitializable lateInitializable = loaded[i];

                lateInitializable.LateInitialize();

                if(loaded.Count == 0) // can happen in LateInitialize() clears looper
                    return;

                if(loaded.Contains(lateInitializable)) // we check in case .Initialize() removed initializable from list
                    remove.Add(lateInitializable);

                threshold = updateThreshold < loaded.Count ? updateThreshold  : loaded.Count; // we need to reset threshold incase num changed durring loop

            }
            foreach(ILateInitializable s in remove)
            {
                if(loaded.Contains(s)) // we check again in case some other func removed before this
                    loaded.Remove(s);
            }
        }

        public void Pause() => looper?.Pause();

        public void Resume() => looper?.Resume();
        
        public IEnumerator Run() => looper?.Run();

        public void CallInBeginning() => looper?.CallInBeginning();
        public void CallWhenFinished() => looper?.CallWhenFinished();

        public void Dispose()
        {
            WhenFinished = null;
            InBeginning = null;
            AnimlooperStateChanged = null;
            looper?.Dispose();
        }
    }
}