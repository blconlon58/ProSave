using System.Collections.Generic;

namespace ProTools.SaveCore
{
    public class SaveableSaveOrderComparer : IComparer<ISaveableWrapper>
    {
        public int Compare(ISaveableWrapper x, ISaveableWrapper y)
        {
            if(x == null && y == null)  return 0;

            if(y == null) return 1;

            if(x == null) return -1;

            if(x.SaveGameWeight > y.SaveGameWeight) return 1;

            if(x.SaveGameWeight < y.SaveGameWeight) return -1;

            return 0;
        }
    }
}