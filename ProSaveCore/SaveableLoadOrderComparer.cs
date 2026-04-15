using System.Collections.Generic;
using UnityEngine;

namespace ProTools.SaveCore
{
    public class SaveableLoadOrderComparer : IComparer<ISaveableWrapper>
    {
        public int Compare(ISaveableWrapper x, ISaveableWrapper y)
        {
            if(x == null && y == null)  return 0;

            if(y == null) return 1;

            if(x == null) return -1;

            if(x.LoadGameWeight > y.LoadGameWeight) return 1;

            if(x.LoadGameWeight < y.LoadGameWeight) return -1;

            return 0;
        }
    }
}