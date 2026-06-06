using System;
using System.Collections.ObjectModel;
using System.Reflection;
using ReflectionInvoker.App.Services;

namespace ReflectionInvoker.App.ViewModels
{
    /// <summary>
    /// ViewModel одного параметра (конструктора или метода).
    /// Сама определяет способ ввода и умеет строить итоговое значение.
    /// </summary>
    public sealed class ParameterViewModel : ViewModelBase
    {
        private readonly Type _type;
        private string _value;

        public ParameterViewModel(ParameterInfo parameter)
        {
            if (parameter == null)
                throw new ArgumentNullException(nameof(parameter));

            Name = parameter.Name;
            _type = parameter.ParameterType;
            TypeName = AssemblyInspector.FriendlyTypeName(_type);
            Options = new ObservableCollection<string>();

            ConfigureInput();
        }

        public string Name { get; }

        public string TypeName { get; }

        public ObservableCollection<string> Options { get; }

        public string Note { get; private set; }

        public bool UseComboBox => Options.Count > 0;

        public bool UseTextBox { get; private set; }

        public bool UseNote { get; private set; }

        public string Value
        {
            get => _value;
            set => SetField(ref _value, value);
        }

        private void ConfigureInput()
        {
            Type underlying = Nullable.GetUnderlyingType(_type) ?? _type;

            if (underlying == typeof(bool))
            {
                Options.Add(bool.FalseString);
                Options.Add(bool.TrueString);
                _value = bool.FalseString;
            }
            else if (underlying.IsEnum)
            {
                foreach (string name in Enum.GetNames(underlying))
                    Options.Add(name);
                if (Options.Count > 0)
                    _value = Options[0];
            }
            else if (ValueFactory.IsSimpleType(_type))
            {
                UseTextBox = true;
                _value = string.Empty;
            }
            else if (ValueFactory.CanAutoCreate(_type))
            {
                UseNote = true;
                Note = string.Format("{0} — создаётся автоматически", TypeName);
            }
            else
            {
                UseNote = true;
                Note = string.Format("{0} — тип не поддерживается (будет null)", TypeName);
            }
        }

        /// <summary>Построить итоговое значение параметра для вызова.</summary>
        public object BuildValue()
        {
            if (UseNote)
            {
                Type underlying = Nullable.GetUnderlyingType(_type) ?? _type;
                return ValueFactory.CanAutoCreate(underlying)
                    ? ValueFactory.CreateAuto(underlying)
                    : null;
            }

            return ValueFactory.CreateFromText(_type, _value);
        }
    }
}
