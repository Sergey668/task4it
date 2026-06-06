using System.Reflection;
using ReflectionInvoker.App.Services;

namespace ReflectionInvoker.App.ViewModels
{
    /// <summary>Обёртка конструктора для отображения в списке.</summary>
    public sealed class ConstructorDescriptor
    {
        public ConstructorDescriptor(ConstructorInfo constructor)
        {
            Constructor = constructor;
            Signature = AssemblyInspector.FormatConstructor(constructor);
        }

        public ConstructorInfo Constructor { get; }

        public string Signature { get; }
    }

    /// <summary>Обёртка метода для отображения в списке.</summary>
    public sealed class MethodDescriptor
    {
        public MethodDescriptor(MethodInfo method)
        {
            Method = method;
            Signature = AssemblyInspector.FormatMethod(method);
        }

        public MethodInfo Method { get; }

        public string Signature { get; }
    }
}
