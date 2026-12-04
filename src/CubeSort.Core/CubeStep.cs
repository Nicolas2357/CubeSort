namespace CubeSort.Core;

/// <summary>Tipo de paso registrado durante la animación.</summary>
public enum CubeStepKind
{
    Tomar,          // se toma el siguiente elemento de la entrada
    CompararFinal,  // caso rápido: ¿va después del último?
    CompararInicio, // caso rápido: ¿va antes del primero?
    BuscarPlano,    // búsqueda binaria en el eje Z
    BuscarBloque,   // búsqueda binaria en el eje Y
    BuscarPosicion, // búsqueda binaria en el eje X
    Insertar,
    DividirBloque,
    DividirPlano,
    Copiar,         // recorrido final hacia la salida
    Terminado
}

/// <summary>
/// Foto de un paso del algoritmo. Cube[z][y][x] es el texto de cada clave.
/// Plane/Block/Key indican la celda resaltada (-1 = no aplica).
/// </summary>
public sealed record CubeStep(
    CubeStepKind Kind,
    string Description,
    string[][][] Cube,
    int InputIndex,
    int Plane,
    int Block,
    int Key,
    int OutputCount,
    long Comparisons,
    long Movements);

/// <summary>Registro completo de una ejecución para la animación paso a paso.</summary>
public sealed record SortTrace(
    string[] Input,
    string[] Output,
    int CubeSide,
    IReadOnlyList<CubeStep> Steps,
    SortStatistics Statistics);