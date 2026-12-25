using System;

namespace UNet.Core.Abstractions
{
    public class NoComponentInActorException : Exception
    {
        public IActor Actor { get; private set; }
        public Type Component { get; private set; }
        public string ComponentKey { get; private set; }

        public NoComponentInActorException(IActor actor, Type component, string key = null)
        {
            Actor = actor;
            Component = component;
            ComponentKey = key;
        }

        public override string Message => ComponentKey != null
            ? $"{Actor} must contain component of type \"{Component.Name}\" with key \"{ComponentKey}\"."
            : $"{Actor} must contain component of type \"{Component.Name}\".";
    }
}
