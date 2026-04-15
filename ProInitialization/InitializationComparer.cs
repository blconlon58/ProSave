using System.Collections.Generic;

namespace ProTools.Initialization
{
    public class InitializationComparer : IComparer<IInitializable>
    {
        public int Compare(IInitializable x, IInitializable y)
        {
            if(x == null && y == null)  return 0;

            if(y == null) return 1;

            if(x == null) return -1;
            
            if(x.InitializationWeight > y.InitializationWeight) return 1;

            if(x.InitializationWeight < y.InitializationWeight) return -1;

            return 0;
        }
    }

}