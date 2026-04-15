using System;
using System.Collections;
using System.Text;
using ProTools.Animloopers;
using UnityEngine;

namespace ProTools.SaveCore
{
   
    public class SaveGameLooper : IAnimlooper
    {
        public event Action WhenSaveStarts;
        public event Action WhenSaveFinished;
        public event Action<AnimlooperState> AnimlooperStateChanged;


        public AnimlooperState CurrentState => looper != null ? looper.CurrentState : default;
        Animlooper looper;
        private StringBuilder prefixBuilder = new StringBuilder();
        private StringBuilder dataBuilder = new StringBuilder();
        ISerializerWriter writer;
        IEncoder byteEncoder;
        ISaveDeliminator deliminator;
        ISavePather savePather;
        SaveEncoder encoder;
        string[] saveIds;

        public SaveGameLooper(SaveEncoder encoder, ISerializerWriter serializerHelper, ISaveDeliminator deliminator, ISavePather savePather)
        {
            this.encoder = encoder;      
            this.writer = serializerHelper;
            this.deliminator = deliminator;
            this.savePather = savePather;
            looper = new Animlooper(() => encoder.SaveableCount > 0, null);
            looper.AfterYield += CompileSomeSaves;
            looper.WhenFinished += SaveEncodedData;

            looper.InBeginning += () => WhenSaveStarts?.Invoke();
            looper.AnimlooperStateChanged += (AnimlooperState) => AnimlooperStateChanged?.Invoke(AnimlooperState);
            looper.WhenFinished += () => WhenSaveFinished?.Invoke();
            
        }

        public SaveGameLooper(SaveEncoder encoder, IEncoder byteEncoder, ISaveDeliminator deliminator, ISavePather savePather)
        {
            this.encoder = encoder;      
            this.byteEncoder = byteEncoder;
            this.deliminator = deliminator;
            this.savePather = savePather;
            looper = new Animlooper(() => encoder.SaveableCount > 0, null);
            looper.AfterYield += CompileSomeSaves;
            looper.WhenFinished += SaveEncodedData;


            looper.InBeginning += () => WhenSaveStarts?.Invoke();
            looper.AnimlooperStateChanged += (AnimlooperState) => AnimlooperStateChanged?.Invoke(AnimlooperState);
            looper.WhenFinished += () => WhenSaveFinished?.Invoke();
        }

        public SaveGameLooper(SaveEncoder encoder, ISerializerWriter serializerHelper, IByteEncoder byteEncoder, ISaveDeliminator deliminator, ISavePather savePather)
        {
            this.encoder = encoder;      
            this.writer = serializerHelper;
            this.byteEncoder = byteEncoder;
            this.deliminator = deliminator;
            this.savePather = savePather;
            looper = new Animlooper(() => encoder.SaveableCount > 0, null);
            looper.AfterYield += CompileSomeSaves;
            looper.WhenFinished += SaveEncodedData;

            
            looper.InBeginning += () => WhenSaveStarts?.Invoke();
            looper.AnimlooperStateChanged += (AnimlooperState) => AnimlooperStateChanged?.Invoke(AnimlooperState);
            looper.WhenFinished += () => WhenSaveFinished?.Invoke();
        }

        private void CompileSomeSaves()
        {
           SaveableSaveOrderComparer saveOrderComp = new SaveableSaveOrderComparer();
           saveIds = encoder.ReturnSortedList(saveOrderComp); 

            int threshold = encoder.SaverUpdateThreshold < saveIds.Length ? encoder.SaverUpdateThreshold : saveIds.Length;
            

           if(saveIds.Length > 0)
                while(threshold > 0)
                {
                    encoder.EncodeSaveable(saveIds[0], prefixBuilder, dataBuilder);
                    encoder.RemoveSaveable(saveIds[0]);         

                    saveIds = encoder.ReturnSortedList(saveOrderComp);

                    threshold --;

                    threshold = threshold < saveIds.Length ? threshold : saveIds.Length;
                }
        }

        public void Pause() => looper?.Pause();

        public void Resume() => looper?.Resume();

        public IEnumerator Run() => looper?.Run();

        private void SaveEncodedData()
        {
            prefixBuilder.Append(deliminator.PrefixHasher);
            prefixBuilder.Append(dataBuilder.ToString());

            string data = prefixBuilder.ToString();

            if(writer != null)
                writer.Serialize(data);

            if(byteEncoder != null)
                byteEncoder.Encode(data);
        }

        public void Dispose()
        {
            WhenSaveStarts = null;
            WhenSaveFinished = null;
            AnimlooperStateChanged = null;
            looper.Dispose();
        }
    }
}