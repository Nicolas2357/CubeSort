namespace CubeSort.Core;

internal sealed class Cube<T>
{
    private enum InsertKind { General, Append, Prepend }

    private sealed class Block(int capacity)
    {
        public readonly T[] Keys = new T[capacity + 1];
        public int Count;
    }

    private sealed class Plane(int capacity)
    {
        public readonly Block[] Blocks = new Block[capacity + 1];
        public int Count;
    }

    private readonly CountingComparer<T> _comparer;
    private readonly int _blockCapacity;
    private readonly int _planeCapacity;
    private Plane[] _planes = new Plane[4];
    private int _planeCount;

    public Cube(CountingComparer<T> comparer, int blockCapacity, int planeCapacity)
    {
        _comparer = comparer;
        _blockCapacity = blockCapacity;
        _planeCapacity = planeCapacity;
    }

    public int Count { get; private set; }

    public long Movements { get; private set; }

    public void Insert(T item)
    {
        if (Count == 0)
        {
            var plane = new Plane(_planeCapacity);
            plane.Blocks[0] = new Block(_blockCapacity);
            plane.Count = 1;
            _planes[0] = plane;
            _planeCount = 1;
            InsertAt(0, 0, 0, item, InsertKind.General);
            return;
        }

        Plane lastPlane = _planes[_planeCount - 1];
        Block lastBlock = lastPlane.Blocks[lastPlane.Count - 1];

        if (_comparer.Compare(item, lastBlock.Keys[lastBlock.Count - 1]) >= 0)
        {
            InsertAt(_planeCount - 1, lastPlane.Count - 1, lastBlock.Count, item, InsertKind.Append);
            return;
        }

        if (Count > 1 && _comparer.Compare(item, _planes[0].Blocks[0].Keys[0]) < 0)
        {
            InsertAt(0, 0, 0, item, InsertKind.Prepend);
            return;
        }

        int z = SearchPlanes(item);
        Plane target = _planes[z];
        int y = SearchBlocks(target, item);
        int x = SearchKeys(target.Blocks[y], item);
        InsertAt(z, y, x, item, InsertKind.General);
    }

    public void CopyTo(T[] destination)
    {
        int k = 0;
        for (int z = 0; z < _planeCount; z++)
        {
            Plane plane = _planes[z];
            for (int y = 0; y < plane.Count; y++)
            {
                Block block = plane.Blocks[y];
                for (int x = 0; x < block.Count; x++)
                {
                    destination[k++] = block.Keys[x];
                    Movements++;
                }
            }
        }
    }

    private int SearchPlanes(T item)
    {
        int lo = 1, hi = _planeCount;
        while (lo < hi)
        {
            int mid = (lo + hi) >>> 1;
            if (_comparer.Compare(item, _planes[mid].Blocks[0].Keys[0]) < 0) hi = mid;
            else lo = mid + 1;
        }
        return lo - 1;
    }

    private int SearchBlocks(Plane plane, T item)
    {
        int lo = 1, hi = plane.Count;
        while (lo < hi)
        {
            int mid = (lo + hi) >>> 1;
            if (_comparer.Compare(item, plane.Blocks[mid].Keys[0]) < 0) hi = mid;
            else lo = mid + 1;
        }
        return lo - 1;
    }

    private int SearchKeys(Block block, T item)
    {
        int lo = 0, hi = block.Count;
        while (lo < hi)
        {
            int mid = (lo + hi) >>> 1;
            if (_comparer.Compare(item, block.Keys[mid]) < 0) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }

    private void InsertAt(int z, int y, int x, T item, InsertKind kind)
    {
        Plane plane = _planes[z];
        Block block = plane.Blocks[y];

        for (int i = block.Count; i > x; i--)
        {
            block.Keys[i] = block.Keys[i - 1];
            Movements++;
        }
        block.Keys[x] = item;
        Movements++;
        block.Count++;
        Count++;

        if (block.Count > _blockCapacity)
        {
            SplitBlock(z, y, kind);
        }
    }

    private static int SplitPoint(int count, InsertKind kind) => kind switch
    {
        InsertKind.Append => count - 1,
        InsertKind.Prepend => 1,
        _ => count / 2
    };

    private void SplitBlock(int z, int y, InsertKind kind)
    {
        Plane plane = _planes[z];
        Block block = plane.Blocks[y];
        int split = SplitPoint(block.Count, kind);

        var right = new Block(_blockCapacity);
        for (int i = split; i < block.Count; i++)
        {
            right.Keys[right.Count++] = block.Keys[i];
            block.Keys[i] = default!;
            Movements++;
        }
        block.Count = split;

        for (int i = plane.Count; i > y + 1; i--)
        {
            plane.Blocks[i] = plane.Blocks[i - 1];
        }
        plane.Blocks[y + 1] = right;
        plane.Count++;

        if (plane.Count > _planeCapacity)
        {
            SplitPlane(z, kind);
        }
    }

    private void SplitPlane(int z, InsertKind kind)
    {
        Plane plane = _planes[z];
        int split = SplitPoint(plane.Count, kind);

        var right = new Plane(_planeCapacity);
        for (int i = split; i < plane.Count; i++)
        {
            right.Blocks[right.Count++] = plane.Blocks[i];
            plane.Blocks[i] = null!;
        }
        plane.Count = split;

        if (_planeCount == _planes.Length)
        {
            var bigger = new Plane[_planes.Length * 2];
            for (int i = 0; i < _planeCount; i++) bigger[i] = _planes[i];
            _planes = bigger;
        }

        for (int i = _planeCount; i > z + 1; i--)
        {
            _planes[i] = _planes[i - 1];
        }
        _planes[z + 1] = right;
        _planeCount++;
    }
}
