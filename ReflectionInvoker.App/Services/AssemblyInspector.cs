using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ReflectionInvoker.App.Services
{
    /// <summary>
    /// Инспектор сборки: загружает библиотеку по пути и находит в ней
    /// классы, реализующие интерфейс с заданным именем (через рефлексию).
    /// </summary>
    public static class AssemblyInspector
    {
        public static Assembly Load(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Путь к библиотеке не задан.", nameof(path));

            return Assembly.LoadFrom(path);
        }

        /// <summary>
        /// Безопасно получить типы сборки (с учётом возможной
        /// <see cref="ReflectionTypeLoadException"/>).
        /// </summary>
        public static IEnumerable<Type> GetTypesSafe(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                return ex.Types.Where(t => t != null);
            }
        }

        /// <summary>
        /// Найти конкретные классы, реализующие интерфейс с указанным именем.
        /// </summary>
        public static IReadOnlyList<Type> FindImplementations(Assembly assembly, string interfaceName)
        {
            if (string.IsNullOrWhiteSpace(interfaceName))
                throw new ArgumentException("Имя интерфейса не задано.", nameof(interfaceName));

            return GetTypesSafe(assembly)
                .Where(t => t.IsClass
                            && !t.IsAbstract
                            && ImplementsInterface(t, interfaceName))
                .OrderBy(t => t.Name)
                .ToList();
        }

        private static bool ImplementsInterface(Type type, string interfaceName)
        {
            return type.GetInterfaces()
                .Any(i => string.Equals(i.Name, interfaceName, StringComparison.OrdinalIgnoreCase)
                          || string.Equals(i.FullName, interfaceName, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Сформировать подробное описание типа.</summary>
        public static string DescribeType(Type type)
        {
            string interfaces = string.Join(", ",
                type.GetInterfaces().Select(i => i.Name));

            string constructors = string.Join(Environment.NewLine,
                type.GetConstructors().Select(c => "    " + FormatConstructor(c)));

            string methods = string.Join(Environment.NewLine,
                GetInvokableMethods(type).Select(m => "    " + FormatMethod(m)));

            return string.Format(
                "Класс: {0}{6}Полное имя: {1}{6}Базовый класс: {2}{6}Интерфейсы: {3}{6}{6}Конструкторы:{6}{4}{6}{6}Методы:{6}{5}",
                type.Name,
                type.FullName,
                type.BaseType != null ? type.BaseType.Name : "—",
                string.IsNullOrEmpty(interfaces) ? "—" : interfaces,
                string.IsNullOrEmpty(constructors) ? "    —" : constructors,
                string.IsNullOrEmpty(methods) ? "    —" : methods,
                Environment.NewLine);
        }

        /// <summary>
        /// Публичные методы экземпляра, пригодные для вызова
        /// (без свойств-аксессоров и методов класса Object).
        /// </summary>
        public static IReadOnlyList<MethodInfo> GetInvokableMethods(Type type)
        {
            return type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => !m.IsSpecialName
                            && m.DeclaringType != typeof(object))
                .OrderBy(m => m.Name)
                .ToList();
        }

        public static string FormatConstructor(ConstructorInfo ctor)
        {
            return string.Format("({0})", FormatParameters(ctor.GetParameters()));
        }

        public static string FormatMethod(MethodInfo method)
        {
            return string.Format("{0} {1}({2})",
                FriendlyTypeName(method.ReturnType),
                method.Name,
                FormatParameters(method.GetParameters()));
        }

        private static string FormatParameters(ParameterInfo[] parameters)
        {
            return string.Join(", ",
                parameters.Select(p => string.Format("{0} {1}",
                    FriendlyTypeName(p.ParameterType), p.Name)));
        }

        public static string FriendlyTypeName(Type type)
        {
            if (type == typeof(void)) return "void";
            if (type == typeof(int)) return "int";
            if (type == typeof(double)) return "double";
            if (type == typeof(bool)) return "bool";
            if (type == typeof(string)) return "string";
            return type.Name;
        }
    }
}
