using System.Collections.Generic;

namespace ProTools.Initialization
{
    public class LateInitializationComparer : IComparer<ILateInitializable>
    {
        public int Compare(ILateInitializable x, ILateInitializable y)
        {
            if(x == null && y == null)  return 0;

            if(y == null) return 1;

            if(x == null) return -1;
            
            if(x.LateInitializationWeight > y.LateInitializationWeight) return 1;

            if(x.LateInitializationWeight < y.LateInitializationWeight) return -1;

            return 0;
        }
    }

}