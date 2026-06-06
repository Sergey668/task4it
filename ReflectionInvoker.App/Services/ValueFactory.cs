using System;
using System.Globalization;

namespace ReflectionInvoker.App.Services
{
    /// <summary>
    /// Помощник для работы с типами параметров: определяет «простые» типы
    /// (которые вводит пользователь) и строит значения из текста.
    /// Сложные ссылочные типы с конструктором без параметров создаются
    /// автоматически (например, <see cref="System.Random"/>).
    /// </summary>
    public static class ValueFactory
    {
        /// <summary>Тип, значение которого пользователь вводит текстом.</summary>
        public static bool IsSimpleType(Type type)
        {
            Type underlying = Nullable.GetUnderlyingType(type) ?? type;

            return underlying.IsPrimitive
                   || underlying.IsEnum
                   || underlying == typeof(string)
                   || underlying == typeof(decimal)
                   || underlying == typeof(DateTime)
                   || underlying == typeof(Guid);
        }

        /// <summary>Можно ли создать значение типа автоматически (без ввода).</summary>
        public static bool CanAutoCreate(Type type)
        {
            if (type.IsValueType)
                return true;

            return type.GetConstructor(Type.EmptyTypes) != null;
        }

        /// <summary>Построить значение простого типа из введённого текста.</summary>
        public static object CreateFromText(Type type, string text)
        {
            Type underlying = Nullable.GetUnderlyingType(type) ?? type;

            if (underlying == typeof(string))
                return text;

            if (string.IsNullOrWhiteSpace(text))
                throw new FormatException("Значение не задано.");

            if (underlying.IsEnum)
                return Enum.Parse(underlying, text, true);

            if (underlying == typeof(bool))
                return bool.Parse(text);

            if (underlying == typeof(Guid))
                return Guid.Parse(text);

            if (underlying == typeof(DateTime))
                return DateTime.Parse(text, CultureInfo.InvariantCulture);

            // Числовые типы — разбираем с инвариантной культурой (точка-разделитель).
            return Convert.ChangeType(text, underlying, CultureInfo.InvariantCulture);
        }

        /// <summary>Создать значение типа автоматически.</summary>
        public static object CreateAuto(Type type)
        {
            return Activator.CreateInstance(type);
        }
    }
}
