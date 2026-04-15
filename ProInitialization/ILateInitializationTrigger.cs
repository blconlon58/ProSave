using System;

namespace ProTools.Initialization
{
    
    public interface ILateInitializationTrigger  
    {
        event Action WhenLateIntializationTriggered;
    }
}