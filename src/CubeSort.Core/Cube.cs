namespace CubeSort.Core;

/// <summary>
/// Estructura en cubo de CubeSort: el eje Z es una lista de planos, cada plano (eje Y)
/// es una lista de bloques y cada bloque (eje X) es un arreglo ordenado de claves.
/// Cada elemento se inserta buscando de forma binaria en Z, luego en Y y luego en X.
/// Cuando un bloque o un plano se llena se divide en dos, como en un árbol B.
/// Al final se recorre el cubo en orden para obtener la salida.
///
/// Estable: las búsquedas son de "cota superior" (un elemento igual se inserta después
/// de los iguales que ya están). Adaptativo: si el elemento va al final o al inicio
/// se coloca con una sola comparación extra, así los datos ordenados o invertidos
/// cuestan O(n) comparaciones.
///
/// Movimientos = cada escritura de un elemento T: colocarlo en el cubo, desplazarlo
/// dentro de un bloque, copiarlo al dividir un bloque y escribirlo en la salida.
/// </summary>
internal sealed class Cube<T>
{
    private enum InsertKind { General, Append, Prepend }

    private sealed class Block(int capacity)
    {
        public readonly T[] Keys = new T[capacity + 1]; // +1: desborde temporal antes de dividir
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

    /// <summary>Elementos ya copiados a la salida.</summary>
    public int OutputCount { get; private set; }

    /// <summary>
    /// Solo para la animación: recibe (tipo, descripción, plano, bloque, clave).
    /// Es null en el benchmark, así que no afecta tiempos ni contadores.
    /// </summary>
    public Action<CubeStepKind, string, int, int, int>? Trace { get; set; }

    /// <summary>Copia del cubo como texto (para la animación).</summary>
    public string[][][] Snapshot()
    {
        var planes = new string[_planeCount][][];
        for (int z = 0; z < _planeCount; z++)
        {
            Plane plane = _planes[z];
            planes[z] = new string[plane.Count][];
            for (int y = 0; y < plane.Count; y++)
            {
                Block block = plane.Blocks[y];
                planes[z][y] = new string[block.Count];
                for (int x = 0; x < block.Count; x++) planes[z][y][x] = F(block.Keys[x]);
            }
        }
        return planes;
    }

    private static string F(T value) => DataParser.Format(value);

    private static string Order(int c) => c < 0 ? "va antes" : "va después o es igual";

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

        // Caso rápido: va al final (>= último, conserva estabilidad).
        T last = lastBlock.Keys[lastBlock.Count - 1];
        int cLast = _comparer.Compare(item, last);
        Trace?.Invoke(CubeStepKind.CompararFinal,
            $"¿{F(item)} va al final? Se compara con el último ({F(last)}): {(cLast >= 0 ? "sí, se agrega al final" : "no")}",
            _planeCount - 1, lastPlane.Count - 1, lastBlock.Count - 1);
        if (cLast >= 0)
        {
            InsertAt(_planeCount - 1, lastPlane.Count - 1, lastBlock.Count, item, InsertKind.Append);
            return;
        }

        // Caso rápido: va al inicio (estrictamente menor que el primero).
        if (Count > 1)
        {
            T first = _planes[0].Blocks[0].Keys[0];
            int cFirst = _comparer.Compare(item, first);
            Trace?.Invoke(CubeStepKind.CompararInicio,
                $"¿{F(item)} va al inicio? Se compara con el primero ({F(first)}): {(cFirst < 0 ? "sí, se coloca al inicio" : "no, hay que buscar su lugar")}",
                0, 0, 0);
            if (cFirst < 0)
            {
                InsertAt(0, 0, 0, item, InsertKind.Prepend);
                return;
            }
        }

        // Caso general: búsqueda binaria en los tres ejes.
        int z = SearchPlanes(item);
        Plane target = _planes[z];
        int y = SearchBlocks(target, item, z);
        int x = SearchKeys(target.Blocks[y], item, z, y);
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
                    OutputCount = k;
                    Trace?.Invoke(CubeStepKind.Copiar,
                        $"Recorrido en orden: {F(block.Keys[x])} (plano {z}, bloque {y}, posición {x}) pasa a la salida en la posición {k - 1}",
                        z, y, x);
                }
            }
        }
    }

    // Último plano cuya primera clave es <= item (cota superior - 1).
    private int SearchPlanes(T item)
    {
        int lo = 1, hi = _planeCount;
        while (lo < hi)
        {
            int mid = (lo + hi) >>> 1;
            T key = _planes[mid].Blocks[0].Keys[0];
            int c = _comparer.Compare(item, key);
            Trace?.Invoke(CubeStepKind.BuscarPlano,
                $"Eje Z (planos): {F(item)} contra {F(key)}, primera clave del plano {mid}: {Order(c)}", mid, 0, 0);
            if (c < 0) hi = mid;
            else lo = mid + 1;
        }
        return lo - 1;
    }

    // Último bloque del plano cuya primera clave es <= item.
    private int SearchBlocks(Plane plane, T item, int z)
    {
        int lo = 1, hi = plane.Count;
        while (lo < hi)
        {
            int mid = (lo + hi) >>> 1;
            T key = plane.Blocks[mid].Keys[0];
            int c = _comparer.Compare(item, key);
            Trace?.Invoke(CubeStepKind.BuscarBloque,
                $"Eje Y (bloques): {F(item)} contra {F(key)}, primera clave del bloque {mid}: {Order(c)}",
                z, mid, 0);
            if (c < 0) hi = mid;
            else lo = mid + 1;
        }
        return lo - 1;
    }

    // Primera posición del bloque con clave > item (cota superior).
    private int SearchKeys(Block block, T item, int z, int y)
    {
        int lo = 0, hi = block.Count;
        while (lo < hi)
        {
            int mid = (lo + hi) >>> 1;
            int c = _comparer.Compare(item, block.Keys[mid]);
            Trace?.Invoke(CubeStepKind.BuscarPosicion,
                $"Eje X (claves): {F(item)} contra {F(block.Keys[mid])}, posición {mid}: {Order(c)}", z, y, mid);
            if (c < 0) hi = mid;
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
        int shifted = block.Count - x;
        block.Keys[x] = item;
        Movements++;
        block.Count++;
        Count++;

        if (Trace is not null)
        {
            string extra = block.Count > _blockCapacity ? $"; el bloque queda con {block.Count} claves y su máximo es {_blockCapacity}" : "";
            Trace(CubeStepKind.Insertar,
                $"Se inserta {F(item)} en plano {z}, bloque {y}, posición {x} (se recorren {shifted} claves){extra}", z, y, x);
        }

        if (block.Count > _blockCapacity)
        {
            SplitBlock(z, y, kind);
        }
    }

    private static int SplitPoint(int count, InsertKind kind) => kind switch
    {
        InsertKind.Append => count - 1,  // la parte izquierda queda llena
        InsertKind.Prepend => 1,         // la parte derecha queda llena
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

        Trace?.Invoke(CubeStepKind.DividirBloque,
            $"El bloque {y} del plano {z} se divide en dos: {block.Count} y {right.Count} claves (se copian {right.Count})",
            z, y, -1);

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

        Trace?.Invoke(CubeStepKind.DividirPlano,
            $"El plano {z} superó {_planeCapacity} bloques y se divide en dos: {plane.Count} y {right.Count} bloques",
            z, -1, -1);
    }
}