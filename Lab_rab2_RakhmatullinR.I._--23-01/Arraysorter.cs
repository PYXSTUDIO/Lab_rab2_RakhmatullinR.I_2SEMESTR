using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Lab_rab2_RakhmatullinR.I.___23_01
{
    public class SortResult
    {
        public int[] SortedArray           { get; set; }
        public long   Comparisons          { get; set; }
        public double ElapsedMilliseconds  { get; set; }
    }

    public class ArraySorter
    {
        private long _totalComparisons = 0;
        private readonly object _locker = new object();

        // События для Thread
        public delegate void SortCompletedHandler(int[] sortedArray, long comparisons, double elapsedMs);
        public event SortCompletedHandler BubbleSortCompleted;
        public event SortCompletedHandler QuickSortCompleted;
        public event SortCompletedHandler InsertionSortCompleted;
        public event SortCompletedHandler HeapSortCompleted;

        public long TotalComparisons { get { return _totalComparisons; } }

        public void ResetTotalComparisons()
        {
            lock (_locker) { _totalComparisons = 0; }
        }

        public int[] GenerateRandomArray(int size)
        {
            var rand  = new Random();
            var array = new int[size];
            for (int i = 0; i < size; i++)
                array[i] = rand.Next(1000);
            return array;
        }

        private int[] CopyArray(int[] src)
        {
            var copy = new int[src.Length];
            Array.Copy(src, copy, src.Length);
            return copy;
        }


        public void BubbleSort(int[] original)
        {
            var arr = CopyArray(original);
            long cmp = 0;
            var sw = Stopwatch.StartNew();

            for (int i = 0; i < arr.Length - 1; i++)
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    cmp++;
                    if (arr[j] > arr[j + 1])
                    { int t = arr[j]; arr[j] = arr[j + 1]; arr[j + 1] = t; }
                }

            sw.Stop();
            lock (_locker) { _totalComparisons += cmp; }
            if (BubbleSortCompleted != null) BubbleSortCompleted(arr, cmp, sw.Elapsed.TotalMilliseconds);
        }

        public void QuickSort(int[] original)
        {
            var arr = CopyArray(original);
            long cmp = 0;
            var sw = Stopwatch.StartNew();
            QuickSortRec(arr, 0, arr.Length - 1, ref cmp);
            sw.Stop();
            lock (_locker) { _totalComparisons += cmp; }
            if (QuickSortCompleted != null) QuickSortCompleted(arr, cmp, sw.Elapsed.TotalMilliseconds);
        }

        private void QuickSortRec(int[] arr, int lo, int hi, ref long cmp)
        {
            if (lo < hi)
            {
                int p = Partition(arr, lo, hi, ref cmp);
                QuickSortRec(arr, lo, p - 1, ref cmp);
                QuickSortRec(arr, p + 1, hi, ref cmp);
            }
        }

        private int Partition(int[] arr, int lo, int hi, ref long cmp)
        {
            int pivot = arr[hi], i = lo - 1;
            for (int j = lo; j < hi; j++)
            {
                cmp++;
                if (arr[j] < pivot) { i++; int t = arr[i]; arr[i] = arr[j]; arr[j] = t; }
            }
            int tmp = arr[i + 1]; arr[i + 1] = arr[hi]; arr[hi] = tmp;
            return i + 1;
        }

        public void InsertionSort(int[] original)
        {
            var arr = CopyArray(original);
            long cmp = 0;
            var sw = Stopwatch.StartNew();

            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i], j = i - 1;
                while (j >= 0 && arr[j] > key)
                { cmp++; arr[j + 1] = arr[j]; j--; }
                cmp++;
                arr[j + 1] = key;
            }

            sw.Stop();
            lock (_locker) { _totalComparisons += cmp; }
            if (InsertionSortCompleted != null) InsertionSortCompleted(arr, cmp, sw.Elapsed.TotalMilliseconds);
        }

        public void HeapSort(int[] original)
        {
            var arr = CopyArray(original);
            long cmp = 0;
            var sw = Stopwatch.StartNew();

            int n = arr.Length;
            for (int i = n / 2 - 1; i >= 0; i--) Heapify(arr, n, i, ref cmp);
            for (int i = n - 1; i > 0; i--)
            { int t = arr[0]; arr[0] = arr[i]; arr[i] = t; Heapify(arr, i, 0, ref cmp); }

            sw.Stop();
            lock (_locker) { _totalComparisons += cmp; }
            if (HeapSortCompleted != null) HeapSortCompleted(arr, cmp, sw.Elapsed.TotalMilliseconds);
        }

        private void Heapify(int[] arr, int n, int i, ref long cmp)
        {
            int largest = i, l = 2 * i + 1, r = 2 * i + 2;
            if (l < n) { cmp++; if (arr[l] > arr[largest]) largest = l; }
            if (r < n) { cmp++; if (arr[r] > arr[largest]) largest = r; }
            if (largest != i)
            { int t = arr[i]; arr[i] = arr[largest]; arr[largest] = t; Heapify(arr, n, largest, ref cmp); }
        }



        public Task<SortResult> BubbleSortAsync(int[] original, CancellationToken ct = default(CancellationToken))
        {
            return Task.Run(new Func<SortResult>(() =>
            {
                var arr = CopyArray(original);
                long cmp = 0;
                var sw = Stopwatch.StartNew();
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    ct.ThrowIfCancellationRequested();
                    for (int j = 0; j < arr.Length - 1 - i; j++)
                    {
                        cmp++;
                        if (arr[j] > arr[j + 1])
                        { int t = arr[j]; arr[j] = arr[j + 1]; arr[j + 1] = t; }
                    }
                }
                sw.Stop();
                lock (_locker) { _totalComparisons += cmp; }
                return new SortResult { SortedArray = arr, Comparisons = cmp, ElapsedMilliseconds = sw.Elapsed.TotalMilliseconds };
            }), ct);
        }

        public Task<SortResult> QuickSortAsync(int[] original, CancellationToken ct = default(CancellationToken))
        {
            return Task.Run(new Func<SortResult>(() =>
            {
                var arr = CopyArray(original);
                long cmp = 0;
                var sw = Stopwatch.StartNew();
                QuickSortRec(arr, 0, arr.Length - 1, ref cmp);
                sw.Stop();
                lock (_locker) { _totalComparisons += cmp; }
                return new SortResult { SortedArray = arr, Comparisons = cmp, ElapsedMilliseconds = sw.Elapsed.TotalMilliseconds };
            }), ct);
        }

        public Task<SortResult> InsertionSortAsync(int[] original, CancellationToken ct = default(CancellationToken))
        {
            return Task.Run(new Func<SortResult>(() =>
            {
                var arr = CopyArray(original);
                long cmp = 0;
                var sw = Stopwatch.StartNew();
                for (int i = 1; i < arr.Length; i++)
                {
                    ct.ThrowIfCancellationRequested();
                    int key = arr[i], j = i - 1;
                    while (j >= 0 && arr[j] > key)
                    { cmp++; arr[j + 1] = arr[j]; j--; }
                    cmp++;
                    arr[j + 1] = key;
                }
                sw.Stop();
                lock (_locker) { _totalComparisons += cmp; }
                return new SortResult { SortedArray = arr, Comparisons = cmp, ElapsedMilliseconds = sw.Elapsed.TotalMilliseconds };
            }), ct);
        }

        public Task<SortResult> HeapSortAsync(int[] original, CancellationToken ct = default(CancellationToken))
        {
            return Task.Run(new Func<SortResult>(() =>
            {
                var arr = CopyArray(original);
                long cmp = 0;
                var sw = Stopwatch.StartNew();
                int n = arr.Length;
                for (int i = n / 2 - 1; i >= 0; i--) Heapify(arr, n, i, ref cmp);
                for (int i = n - 1; i > 0; i--)
                {
                    ct.ThrowIfCancellationRequested();
                    int t = arr[0]; arr[0] = arr[i]; arr[i] = t;
                    Heapify(arr, i, 0, ref cmp);
                }
                sw.Stop();
                lock (_locker) { _totalComparisons += cmp; }
                return new SortResult { SortedArray = arr, Comparisons = cmp, ElapsedMilliseconds = sw.Elapsed.TotalMilliseconds };
            }), ct);
        }
    }
}
