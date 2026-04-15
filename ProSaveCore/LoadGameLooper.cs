using System;
using System.Collections;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using ProTools.Animloopers;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace ProTools.SaveCore
{
    public class LoadGameLooper : IAnimlooper
    {       
        public event Action WhenLoadStarts;
        public event Action WhenLoadFinished;
        public event Action<AnimlooperState> AnimlooperStateChanged;
        
        public AnimlooperState CurrentState => looper != null ? looper.CurrentState : default;
        Animlooper looper;
        ISaveDecoder decoder;
        string[] saveIds;
        public LoadGameLooper(ISaveDecoder decoder)
        {
            this.decoder = decoder;           
            looper = new Animlooper(() => decoder.SaveableCount > 0, null);

            looper.AfterYield += LoadSomeData;

            looper.InBeginning += () => WhenLoadStarts?.Invoke();
            looper.AnimlooperStateChanged += (AnimlooperState) => AnimlooperStateChanged?.Invoke(AnimlooperState);
            looper.WhenFinished += () => WhenLoadFinished?.Invoke();
        }
        private void LoadSomeData()
        {
           SaveableLoadOrderComparer loadOrderComp = new SaveableLoadOrderComparer();
           saveIds = decoder.ReturnSortedList(loadOrderComp); 
           
           int threshold = decoder.LoadUpdateThreshold < saveIds.Length ? decoder.LoadUpdateThreshold : saveIds.Length;
           
           int i = 0;

           if(saveIds.Length > 0)
                while(threshold > 0)
                {     
                    AddMissingSaveables(saveIds[i], loadOrderComp);
                    bool finishedDecoding = decoder.DecodeSaveable(saveIds[i]);

                    if(finishedDecoding)
                    {
                        decoder.RemoveSaveable(saveIds[i]);
                        i = 0;
                    }
                    else 
                    {
                        i ++;
                    }

                    saveIds = decoder.ReturnSortedList(loadOrderComp);

                    threshold --;

                    threshold = threshold < saveIds.Length ? threshold : saveIds.Length;
                }
        }

        
        private void AddMissingSaveables(string saveableId, SaveableLoadOrderComparer loadOrderComp)
        {
            string cfd = decoder.Deliminator.CollectionFractionDeliminator;

            if(saveableId.Contains(cfd))
            {
                string[] split = saveableId.Split(new string[] {cfd}, StringSplitOptions.RemoveEmptyEntries);
                string basicId = split[0];

                int frac = Convert.ToInt32(split[1]);

                if(frac == 0)
                {
                    string[] loadedVarIDs = decoder.ReturnLoadedVardIds();

                    ISaveableWrapper saveableWrapper = decoder.ReturnISaveable(saveableId);

                    foreach(string lv in loadedVarIDs)
                    {
                        if(lv.Contains(cfd))
                        {
                            if(!saveIds.Contains(lv))
                            {

                                string[] lvSplit = lv.Split(new string[] {cfd}, StringSplitOptions.RemoveEmptyEntries);
                                string lvBasicId = lvSplit[0];
                                int lvFrac = Convert.ToInt32(lvSplit[1]);
                                int index = decoder.ReturnLoadedIndex(lv);

                                if(lvBasicId == basicId)
                                {
                                    ISaveableWrapper dupplicant = saveableWrapper.CreateDuplicant(index, lv, lvFrac);
                                    decoder.AddSaveable(dupplicant);
                                    saveIds = decoder.ReturnSortedList(loadOrderComp);
                                }
                            }

                        }
                      
                    }
                }
                
            }
        }

        public void Pause() => looper?.Pause();
        public void Resume() => looper?.Resume();
        public IEnumerator Run() => looper?.Run();

        public void Dispose()
        {
            WhenLoadStarts = null;
            WhenLoadFinished = null;
            AnimlooperStateChanged = null;
        }
    }
}