using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Reflection;
using System.Windows.Input;
using Microsoft.Win32;
using ReflectionInvoker.App.Services;

namespace ReflectionInvoker.App.ViewModels
{
    /// <summary>
    /// Главная ViewModel: загрузка библиотеки по пути, поиск классов
    /// по интерфейсу, динамическое построение параметров и вызов метода.
    /// </summary>
    public sealed class InvokerViewModel : ViewModelBase
    {
        private string _assemblyPath;
        private string _interfaceName;
        private Type _selectedClass;
        private ConstructorDescriptor _selectedConstructor;
        private MethodDescriptor _selectedMethod;
        private string _classInfo;
        private string _result;

        public InvokerViewModel()
        {
            // Путь по умолчанию — рядом лежащая библиотека из задачи 2.
            _assemblyPath = Path.Combine(AppContext.BaseDirectory, "Lighting.Models.dll");
            _interfaceName = "ILightingDevice";

            BrowseCommand = new RelayCommand(_ => Browse());
            LoadCommand = new RelayCommand(_ => Load());
            ExecuteCommand = new RelayCommand(_ => Execute(), _ => CanExecute());
        }

        public ObservableCollection<Type> Classes { get; } = new ObservableCollection<Type>();
        public ObservableCollection<ConstructorDescriptor> Constructors { get; } =
            new ObservableCollection<ConstructorDescriptor>();
        public ObservableCollection<MethodDescriptor> Methods { get; } =
            new ObservableCollection<MethodDescriptor>();
        public ObservableCollection<ParameterViewModel> ConstructorParameters { get; } =
            new ObservableCollection<ParameterViewModel>();
        public ObservableCollection<ParameterViewModel> MethodParameters { get; } =
            new ObservableCollection<ParameterViewModel>();
        public ObservableCollection<string> Log { get; } = new ObservableCollection<string>();

        public ICommand BrowseCommand { get; }
        public ICommand LoadCommand { get; }
        public ICommand ExecuteCommand { get; }

        public string AssemblyPath
        {
            get => _assemblyPath;
            set => SetField(ref _assemblyPath, value);
        }

        public string InterfaceName
        {
            get => _interfaceName;
            set => SetField(ref _interfaceName, value);
        }

        public Type SelectedClass
        {
            get => _selectedClass;
            set
            {
                if (SetField(ref _selectedClass, value))
                    OnClassSelected();
            }
        }

        public ConstructorDescriptor SelectedConstructor
        {
            get => _selectedConstructor;
            set
            {
                if (SetField(ref _selectedConstructor, value))
                    BuildConstructorParameters();
            }
        }

        public MethodDescriptor SelectedMethod
        {
            get => _selectedMethod;
            set
            {
                if (SetField(ref _selectedMethod, value))
                    BuildMethodParameters();
            }
        }

        public string ClassInfo
        {
            get => _classInfo;
            private set => SetField(ref _classInfo, value);
        }

        public string Result
        {
            get => _result;
            private set => SetField(ref _result, value);
        }

        private void Browse()
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Выберите библиотеку классов",
                Filter = "Сборки (*.dll)|*.dll|Все файлы (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
                AssemblyPath = dialog.FileName;
        }

        private void Load()
        {
            ClearAll();

            try
            {
                Assembly assembly = AssemblyInspector.Load(AssemblyPath);
                var types = AssemblyInspector.FindImplementations(assembly, InterfaceName);

                foreach (Type type in types)
                    Classes.Add(type);

                AddLog(string.Format("Загружено: {0}. Найдено классов по интерфейсу «{1}»: {2}.",
                    Path.GetFileName(AssemblyPath), InterfaceName, Classes.Count));

                if (Classes.Count == 0)
                    AddLog("Подходящих классов не найдено. Проверьте имя интерфейса.");
            }
            catch (Exception ex)
            {
                AddLog("Ошибка загрузки: " + ex.Message);
            }
        }

        private void OnClassSelected()
        {
            Constructors.Clear();
            Methods.Clear();
            ConstructorParameters.Clear();
            MethodParameters.Clear();
            ClassInfo = string.Empty;
            Result = string.Empty;

            if (SelectedClass == null)
                return;

            ClassInfo = AssemblyInspector.DescribeType(SelectedClass);

            foreach (ConstructorInfo ctor in SelectedClass.GetConstructors())
                Constructors.Add(new ConstructorDescriptor(ctor));

            foreach (MethodInfo method in AssemblyInspector.GetInvokableMethods(SelectedClass))
                Methods.Add(new MethodDescriptor(method));

            SelectedConstructor = Constructors.Count > 0 ? Constructors[0] : null;
            SelectedMethod = Methods.Count > 0 ? Methods[0] : null;
        }

        private void BuildConstructorParameters()
        {
            ConstructorParameters.Clear();
            if (SelectedConstructor == null)
                return;

            foreach (ParameterInfo parameter in SelectedConstructor.Constructor.GetParameters())
                ConstructorParameters.Add(new ParameterViewModel(parameter));
        }

        private void BuildMethodParameters()
        {
            MethodParameters.Clear();
            if (SelectedMethod == null)
                return;

            foreach (ParameterInfo parameter in SelectedMethod.Method.GetParameters())
                MethodParameters.Add(new ParameterViewModel(parameter));
        }

        private bool CanExecute()
        {
            return SelectedClass != null
                   && SelectedConstructor != null
                   && SelectedMethod != null;
        }

        private void Execute()
        {
            try
            {
                object[] ctorArgs = BuildArguments(ConstructorParameters);
                object instance = SelectedConstructor.Constructor.Invoke(ctorArgs);

                object[] methodArgs = BuildArguments(MethodParameters);
                object methodResult = SelectedMethod.Method.Invoke(instance, methodArgs);

                string returned = SelectedMethod.Method.ReturnType == typeof(void)
                    ? "(void)"
                    : FormatResult(methodResult);

                Result = string.Format(
                    "Создан объект: {0}{2}Вызван метод: {1}{2}Результат: {3}{2}Состояние объекта: {4}",
                    SelectedClass.Name,
                    SelectedMethod.Signature,
                    Environment.NewLine,
                    returned,
                    instance);

                AddLog(string.Format("{0}.{1} → {2}",
                    SelectedClass.Name, SelectedMethod.Method.Name, returned));
            }
            catch (TargetInvocationException ex)
            {
                string message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                Result = "Исключение при вызове метода: " + message;
                AddLog("Ошибка вызова: " + message);
            }
            catch (Exception ex)
            {
                Result = "Ошибка: " + ex.Message;
                AddLog("Ошибка: " + ex.Message);
            }
        }

        private static object[] BuildArguments(ObservableCollection<ParameterViewModel> parameters)
        {
            object[] values = new object[parameters.Count];
            for (int i = 0; i < parameters.Count; i++)
                values[i] = parameters[i].BuildValue();

            return values;
        }

        private static string FormatResult(object value)
        {
            return value == null ? "null" : value.ToString();
        }

        private void ClearAll()
        {
            Classes.Clear();
            Constructors.Clear();
            Methods.Clear();
            ConstructorParameters.Clear();
            MethodParameters.Clear();
            SelectedClass = null;
            ClassInfo = string.Empty;
            Result = string.Empty;
        }

        private void AddLog(string message)
        {
            Log.Insert(0, string.Format("{0:HH:mm:ss}  {1}", DateTime.Now, message));
            if (Log.Count > 200)
                Log.RemoveAt(Log.Count - 1);
        }
    }
}
