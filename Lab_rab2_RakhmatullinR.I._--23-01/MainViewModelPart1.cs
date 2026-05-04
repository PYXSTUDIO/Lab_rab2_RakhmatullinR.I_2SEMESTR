using System;
using System.Threading;

namespace Lab_rab2_RakhmatullinR.I.___23_01
{
    public class MainViewModelPart1 : ViewModelBase
    {
        private readonly ArraySorter _sorter;
        private readonly SynchronizationContext _ui;
        private int[] _array;

        // ── Свойства 

        private int _arraySize = 5000;
        public int ArraySize
        {
            get { return _arraySize; }
            set { Set(ref _arraySize, value); }
        }

        private string _originalArrayString;
        public string OriginalArrayString
        {
            get { return _originalArrayString; }
            set { Set(ref _originalArrayString, value); }
        }

        private string _bubbleSortResult;
        public string BubbleSortResult
        {
            get { return _bubbleSortResult; }
            set { Set(ref _bubbleSortResult, value); Refresh(); }
        }

        private string _quickSortResult;
        public string QuickSortResult
        {
            get { return _quickSortResult; }
            set { Set(ref _quickSortResult, value); Refresh(); }
        }

        private string _insertionSortResult;
        public string InsertionSortResult
        {
            get { return _insertionSortResult; }
            set { Set(ref _insertionSortResult, value); Refresh(); }
        }

        private string _heapSortResult;
        public string HeapSortResult
        {
            get { return _heapSortResult; }
            set { Set(ref _heapSortResult, value); Refresh(); }
        }

        private string _totalComparisons = "Общее число сравнений: 0";
        public string TotalComparisons
        {
            get { return _totalComparisons; }
            set { Set(ref _totalComparisons, value); }
        }

        // ── Команды

        public RelayCommand GenerateArrayCommand { get; private set; }
        public RelayCommand BubbleSortCommand { get; private set; }
        public RelayCommand QuickSortCommand { get; private set; }
        public RelayCommand InsertionSortCommand { get; private set; }
        public RelayCommand HeapSortCommand { get; private set; }

        // ── Конструктор

        public MainViewModelPart1()
        {
            _sorter = new ArraySorter();
            _ui = SynchronizationContext.Current ?? new SynchronizationContext();

            GenerateArrayCommand = new RelayCommand(GenerateArray);
            BubbleSortCommand = new RelayCommand(StartBubble, CanBubble);
            QuickSortCommand = new RelayCommand(StartQuick, CanQuick);
            InsertionSortCommand = new RelayCommand(StartInsertion, CanInsertion);
            HeapSortCommand = new RelayCommand(StartHeap, CanHeap);

            _sorter.BubbleSortCompleted += (a, c, ms) => _ui.Post(_ => { BubbleSortResult = Fmt("Пузырьковая", a, c, ms); UpdateTotal(); }, null);
            _sorter.QuickSortCompleted += (a, c, ms) => _ui.Post(_ => { QuickSortResult = Fmt("Быстрая", a, c, ms); UpdateTotal(); }, null);
            _sorter.InsertionSortCompleted += (a, c, ms) => _ui.Post(_ => { InsertionSortResult = Fmt("Вставками", a, c, ms); UpdateTotal(); }, null);
            _sorter.HeapSortCompleted += (a, c, ms) => _ui.Post(_ => { HeapSortResult = Fmt("Пирамидальная", a, c, ms); UpdateTotal(); }, null);
        }

        // ── Логика

        private void GenerateArray()
        {
            _sorter.ResetTotalComparisons();
            _array = _sorter.GenerateRandomArray(ArraySize);
            int show = Math.Min(20, _array.Length);
            var parts = new string[show];
            for (int i = 0; i < show; i++) parts[i] = _array[i].ToString();
            OriginalArrayString = "Исходный массив: " + string.Join(", ", parts) + (ArraySize > 20 ? "..." : "");
            _bubbleSortResult = null; OnPropertyChanged("BubbleSortResult");
            _quickSortResult = null; OnPropertyChanged("QuickSortResult");
            _insertionSortResult = null; OnPropertyChanged("InsertionSortResult");
            _heapSortResult = null; OnPropertyChanged("HeapSortResult");
            TotalComparisons = "Общее число сравнений: 0";
            Refresh();
        }

        private bool CanBubble() { return _array != null && _bubbleSortResult != "Сортируется..."; }
        private bool CanQuick() { return _array != null && _quickSortResult != "Сортируется..."; }
        private bool CanInsertion() { return _array != null && _insertionSortResult != "Сортируется..."; }
        private bool CanHeap() { return _array != null && _heapSortResult != "Сортируется..."; }

        private void StartBubble() { _bubbleSortResult = "Сортируется..."; OnPropertyChanged("BubbleSortResult"); Refresh(); new Thread(() => _sorter.BubbleSort(_array)) { IsBackground = true }.Start(); }
        private void StartQuick() { _quickSortResult = "Сортируется..."; OnPropertyChanged("QuickSortResult"); Refresh(); new Thread(() => _sorter.QuickSort(_array)) { IsBackground = true }.Start(); }
        private void StartInsertion() { _insertionSortResult = "Сортируется..."; OnPropertyChanged("InsertionSortResult"); Refresh(); new Thread(() => _sorter.InsertionSort(_array)) { IsBackground = true }.Start(); }
        private void StartHeap() { _heapSortResult = "Сортируется..."; OnPropertyChanged("HeapSortResult"); Refresh(); new Thread(() => _sorter.HeapSort(_array)) { IsBackground = true }.Start(); }

        private void UpdateTotal() { TotalComparisons = string.Format("Общее число сравнений: {0}", _sorter.TotalComparisons); }

        private void Refresh()
        {
            BubbleSortCommand.RaiseCanExecuteChanged();
            QuickSortCommand.RaiseCanExecuteChanged();
            InsertionSortCommand.RaiseCanExecuteChanged();
            HeapSortCommand.RaiseCanExecuteChanged();
        }

        private string Fmt(string name, int[] arr, long cmp, double ms)
        {
            return string.Format("{0}: {1},  время: {2:F2} мс,  сравнений: {3}", name, ShortArr(arr), ms, cmp);
        }

        private string ShortArr(int[] arr)
        {
            int count = arr.Length <= 10 ? arr.Length : 5;
            var parts = new string[count];
            for (int i = 0; i < count; i++) parts[i] = arr[i].ToString();
            return string.Join(", ", parts) + (arr.Length > 10 ? "..." : "");
        }
    }
}