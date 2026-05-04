using System;
using System.Threading;
using System.Threading.Tasks;

namespace Lab_rab2_RakhmatullinR.I.___23_01
{
    public class MainViewModelPart2 : ViewModelBase
    {
        private readonly ArraySorter _sorter;
        private int[] _array;
        private CancellationTokenSource _cts;

        private bool _bRun, _qRun, _iRun, _hRun, _genRun;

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
            set { Set(ref _bubbleSortResult, value); }
        }

        private string _quickSortResult;
        public string QuickSortResult
        {
            get { return _quickSortResult; }
            set { Set(ref _quickSortResult, value); }
        }

        private string _insertionSortResult;
        public string InsertionSortResult
        {
            get { return _insertionSortResult; }
            set { Set(ref _insertionSortResult, value); }
        }

        private string _heapSortResult;
        public string HeapSortResult
        {
            get { return _heapSortResult; }
            set { Set(ref _heapSortResult, value); }
        }

        private string _totalComparisons = "Общее число сравнений: 0";
        public string TotalComparisons
        {
            get { return _totalComparisons; }
            set { Set(ref _totalComparisons, value); }
        }

        private bool _cancelEnabled = false;
        public bool CancelEnabled
        {
            get { return _cancelEnabled; }
            set { Set(ref _cancelEnabled, value); CancelAllCommand.RaiseCanExecuteChanged(); }
        }

        // ── Команды 

        public RelayCommand GenerateArrayCommand { get; private set; }
        public RelayCommand BubbleSortCommand { get; private set; }
        public RelayCommand QuickSortCommand { get; private set; }
        public RelayCommand InsertionSortCommand { get; private set; }
        public RelayCommand HeapSortCommand { get; private set; }
        public RelayCommand CancelAllCommand { get; private set; }

        // ── Конструктор 

        public MainViewModelPart2()
        {
            _sorter = new ArraySorter();

            GenerateArrayCommand = new RelayCommand(async () => await GenAsync(), () => !_genRun);
            BubbleSortCommand = new RelayCommand(async () => await BubbleAsync(), () => _array != null && !_bRun);
            QuickSortCommand = new RelayCommand(async () => await QuickAsync(), () => _array != null && !_qRun);
            InsertionSortCommand = new RelayCommand(async () => await InsAsync(), () => _array != null && !_iRun);
            HeapSortCommand = new RelayCommand(async () => await HeapAsync(), () => _array != null && !_hRun);
            CancelAllCommand = new RelayCommand(DoCancel, () => CancelEnabled);
        }

        // ── Методы 

        private async Task GenAsync()
        {
            _genRun = true; RefreshAll();
            try
            {
                _sorter.ResetTotalComparisons();
                await Task.Delay(50);
                _array = _sorter.GenerateRandomArray(ArraySize);
                int show = Math.Min(20, _array.Length);
                var parts = new string[show];
                for (int i = 0; i < show; i++) parts[i] = _array[i].ToString();
                OriginalArrayString = "Исходный массив: " + string.Join(", ", parts) + (ArraySize > 20 ? "..." : "");
                BubbleSortResult = QuickSortResult = InsertionSortResult = HeapSortResult = null;
                TotalComparisons = "Общее число сравнений: 0";
            }
            finally { _genRun = false; RefreshAll(); }
        }

        private CancellationToken Token()
        {
            if (_cts == null || _cts.IsCancellationRequested) _cts = new CancellationTokenSource();
            CancelEnabled = true;
            return _cts.Token;
        }

        private async Task BubbleAsync()
        {
            BubbleSortResult = "Сортируется..."; _bRun = true; RefreshAll();
            try
            {
                var r = await _sorter.BubbleSortAsync(_array, Token());
                BubbleSortResult = Fmt("Пузырьковая", r);
                UpdateTotal();
            }
            catch (OperationCanceledException) { BubbleSortResult = "Пузырьковая: отменена"; }
            finally { _bRun = false; RefreshCancel(); RefreshAll(); }
        }

        private async Task QuickAsync()
        {
            QuickSortResult = "Сортируется..."; _qRun = true; RefreshAll();
            try
            {
                var r = await _sorter.QuickSortAsync(_array, Token());
                QuickSortResult = Fmt("Быстрая", r);
                UpdateTotal();
            }
            catch (OperationCanceledException) { QuickSortResult = "Быстрая: отменена"; }
            finally { _qRun = false; RefreshCancel(); RefreshAll(); }
        }

        private async Task InsAsync()
        {
            InsertionSortResult = "Сортируется..."; _iRun = true; RefreshAll();
            try
            {
                var r = await _sorter.InsertionSortAsync(_array, Token());
                InsertionSortResult = Fmt("Вставками", r);
                UpdateTotal();
            }
            catch (OperationCanceledException) { InsertionSortResult = "Вставками: отменена"; }
            finally { _iRun = false; RefreshCancel(); RefreshAll(); }
        }

        private async Task HeapAsync()
        {
            HeapSortResult = "Сортируется..."; _hRun = true; RefreshAll();
            try
            {
                var r = await _sorter.HeapSortAsync(_array, Token());
                HeapSortResult = Fmt("Пирамидальная", r);
                UpdateTotal();
            }
            catch (OperationCanceledException) { HeapSortResult = "Пирамидальная: отменена"; }
            finally { _hRun = false; RefreshCancel(); RefreshAll(); }
        }

        private void DoCancel()
        {
            if (_cts != null) _cts.Cancel();
            CancelEnabled = false;
        }

        private void UpdateTotal() { TotalComparisons = string.Format("Общее число сравнений: {0}", _sorter.TotalComparisons); }

        private void RefreshCancel() { CancelEnabled = _bRun || _qRun || _iRun || _hRun; }

        private void RefreshAll()
        {
            GenerateArrayCommand.RaiseCanExecuteChanged();
            BubbleSortCommand.RaiseCanExecuteChanged();
            QuickSortCommand.RaiseCanExecuteChanged();
            InsertionSortCommand.RaiseCanExecuteChanged();
            HeapSortCommand.RaiseCanExecuteChanged();
        }

        private string Fmt(string name, SortResult r)
        {
            return string.Format("{0}: {1},  время: {2:F2} мс,  сравнений: {3}", name, ShortArr(r.SortedArray), r.ElapsedMilliseconds, r.Comparisons);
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