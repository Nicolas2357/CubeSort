# CubeSort en C# (.NET 10)

Proyecto final de **Estructura de Datos** · Ingeniería en Informática · TecNM Campus Monclova.

Implementación propia del algoritmo de ordenamiento **Cubesort** en C# (.NET 10), con una
app de consola para el benchmark y una app de Windows Forms para probarlo de forma visual:
ordenar, ver una animación paso a paso y graficar los resultados.

## Contenido

- [Estructura de la solución](#estructura-de-la-solución)
- [Cómo funciona Cubesort](#cómo-funciona-cubesort)
- [Requisitos cumplidos](#requisitos-cumplidos)
- [Cómo ejecutar](#cómo-ejecutar)
- [Capturas de pantalla](#capturas-de-pantalla)
- [Resultados del benchmark](#resultados-del-benchmark)
- [Teoría contra práctica](#teoría-contra-práctica)
- [Referencias](#referencias)

## Estructura de la solución

```
CubeSort.slnx
src/
  CubeSort.Core/        Biblioteca: algoritmo, métricas, generación, validación y benchmark
  CubeSort.Benchmark/   Consola: ejecuta el benchmark y exporta CSV
  CubeSort.WinForms/    Interfaz gráfica: Ordenar, Paso a paso y Gráficas
```

## Cómo funciona Cubesort

Los elementos se insertan uno por uno en un "cubo" de tres ejes:

- **Eje Z:** lista de planos.
- **Eje Y:** cada plano es una lista de bloques.
- **Eje X:** cada bloque es un arreglo ordenado de claves.

El tamaño máximo de cada eje es la raíz cúbica de n (mínimo 8); con 100,000 datos cada eje
admite hasta 47 elementos. Para insertar se hace una búsqueda binaria en Z, luego en Y y luego
en X. Cuando un bloque o un plano se llena se divide en dos (como en un árbol B). Al terminar,
el cubo se recorre en orden y se obtiene el arreglo ordenado.

Antes de la búsqueda se revisan dos casos rápidos: si el elemento va después del último o antes
del primero se coloca directamente. Por eso los datos ya ordenados o invertidos cuestan O(n)
comparaciones.

| Propiedad | Cubesort |
|---|---|
| In-place | No: usa O(n) de memoria auxiliar (el cubo) |
| Estable | Sí: las búsquedas usan cota superior, los iguales conservan su orden |
| Recursivo / iterativo | Iterativo |
| Mejor caso Ω | n (datos ya en el orden pedido) |
| Caso promedio Θ | n log n |
| Peor caso O | n log n comparaciones |
| Espacio | O(n) |

## Requisitos cumplidos

- Implementación propia, genérica, sin `Array.Sort`, `List<T>.Sort`, LINQ `OrderBy` ni librerías
  de ordenamiento. `Array.Sort` aparece solo en `SortValidator`, para validar resultados.
- Soporta `IComparable<T>` y `Comparison<T>`: `int`, `double`, `decimal`, `char` y `string`.
- Orden ascendente y descendente en la consola y en Windows Forms.
- Contadores exactos:
  - **Comparaciones:** cada llamada al comparador.
  - **Movimientos:** cada escritura de un elemento (colocarlo en el cubo, recorrerlo dentro de
    un bloque, copiarlo al dividir un bloque y escribirlo en la salida).
- Tiempo medido con `System.Diagnostics.Stopwatch`, en milisegundos y en ticks.

## Cómo ejecutar

Requisitos: SDK de .NET 10 y Windows 10 (versión 2004) o posterior para la app de escritorio.
Desde Visual Studio, abre `CubeSort.slnx` y elige el proyecto de inicio. Desde la terminal:

```
# Benchmark (usar Release para medir tiempos)
dotnet run -c Release --project src/CubeSort.Benchmark -- --reps 3 --out resultados_cubesort.csv

# App de Windows Forms
dotnet run --project src/CubeSort.WinForms
```

Opciones del benchmark: `--reps N` (repeticiones por caso, se promedia el tiempo),
`--out archivo.csv` y `--solo-asc` (omite el orden descendente).

La app de Windows Forms tiene tres pestañas:

1. **Ordenar:** generar datos (tipo, tamaño y escenario) o cargar un .txt/.csv, elegir la
   dirección y ordenar. Muestra la lista original y la ordenada, el tiempo, las comparaciones,
   los movimientos y el lado del cubo.
2. **Paso a paso:** animación con hasta 60 datos que muestra la entrada, el cubo y la salida,
   y resalta cada comparación, inserción, división y copia.
3. **Gráficas:** ejecuta el benchmark o carga el CSV de la consola y grafica tiempo,
   comparaciones o movimientos contra n, con curvas de referencia n y n·log2(n).
   Las gráficas se dibujan con [ScottPlot](https://scottplot.net); esta biblioteca solo grafica
   y no interviene en el ordenamiento.

## Capturas de pantalla

**Pestaña Ordenar**

<img width="1915" height="1007" alt="image" src="https://github.com/user-attachments/assets/b86c8e70-86d9-45a6-afe8-2129efb0213f" />


**Pestaña Paso a paso**

<img width="1917" height="1007" alt="image" src="https://github.com/user-attachments/assets/ab9ccc14-4cf7-47a9-b9a7-2cdb88dead9a" />


**Pestaña Gráficas**

<img width="1917" height="1010" alt="image" src="https://github.com/user-attachments/assets/09298abd-4240-498f-8cad-dd7aed9b300a" />


**Benchmark en consola**

<img width="1467" height="735" alt="image" src="https://github.com/user-attachments/assets/c1277c81-658e-40a6-989b-84e71955c19c" />


## Resultados del benchmark

150 casos (5 tipos × 3 escenarios × 5 tamaños × 2 direcciones), 3 repeticiones por caso,
compilado en Release. Los 150 casos coinciden con `Array.Sort`. Los tiempos dependen del equipo.

### `int`, orden ascendente

| n | Escenario | Tiempo (ms) | Comparaciones | Movimientos |
|---:|---|---:|---:|---:|
| 100 | Aleatorio | 0.039 | 706 | 487 |
| 1,000 | Aleatorio | 0.609 | 10,753 | 5,978 |
| 10,000 | Aleatorio | 7.144 | 140,789 | 103,656 |
| 50,000 | Aleatorio | 35.464 | 819,530 | 786,832 |
| 100,000 | Aleatorio | 72.775 | 1,739,130 | 1,933,221 |
| 100 | Ordenado | 0.022 | 99 | 212 |
| 1,000 | Ordenado | 0.169 | 999 | 2,099 |
| 10,000 | Ordenado | 0.827 | 9,999 | 20,454 |
| 50,000 | Ordenado | 3.893 | 49,999 | 101,351 |
| 100,000 | Ordenado | 8.011 | 99,999 | 202,127 |
| 100 | Invertido | 0.036 | 198 | 734 |
| 1,000 | Invertido | 0.351 | 1,998 | 8,480 |
| 10,000 | Invertido | 2.255 | 19,998 | 144,916 |
| 50,000 | Invertido | 14.404 | 99,998 | 1,099,818 |
| 100,000 | Invertido | 33.433 | 199,998 | 2,699,690 |

### `string`, orden ascendente

| n | Escenario | Tiempo (ms) | Comparaciones | Movimientos |
|---:|---|---:|---:|---:|
| 1,000 | Aleatorio | 0.919 | 10,780 | 6,086 |
| 10,000 | Aleatorio | 6.928 | 141,236 | 103,390 |
| 100,000 | Aleatorio | 138.367 | 1,737,788 | 1,929,435 |
| 100,000 | Ordenado | 12.809 | 99,999 | 202,127 |
| 100,000 | Invertido | 40.746 | 199,998 | 2,699,690 |

### Todos los tipos, n = 100,000, aleatorio, ascendente

| Tipo | Tiempo (ms) | Comparaciones | Movimientos |
|---|---:|---:|---:|
| int | 72.775 | 1,739,130 | 1,933,221 |
| double | 80.242 | 1,739,209 | 1,934,138 |
| decimal | 93.779 | 1,739,208 | 1,934,133 |
| char | 81.838 | 1,748,623 | 912,185 |
| string | 138.367 | 1,737,788 | 1,929,435 |

El orden descendente da los mismos números con los escenarios intercambiados: ordenar
descendente datos ya ordenados equivale a ordenar ascendente datos invertidos.
El CSV completo se genera con la app de consola.

## Teoría contra práctica

- **Caso promedio (aleatorio) ≈ n log n.** Con n = 100,000, n·log2(n) ≈ 1,660,964 y se
  midieron 1,739,130 comparaciones (5% más). De 50,000 a 100,000 el tiempo pasa de 35.5 a
  72.8 ms (×2.05); n log n predice ×2.13.
- **Mejor caso (ordenado) = n − 1 comparaciones.** Cada elemento solo se compara con el último:
  99,999 comparaciones con 100,000 datos, y el tiempo crece de forma lineal (×2.06 de 50k a 100k).
- **Datos invertidos: comparaciones lineales, movimientos no.** Se hacen 2(n − 1) comparaciones
  (cada elemento se compara con el último y con el primero), pero hay 2.7 millones de movimientos
  contra 202 mil del caso ordenado. Cada elemento nuevo entra al inicio del primer bloque y hay que
  recorrer las claves que ya están ahí, hasta el tamaño del bloque (∛n ≈ 47). Eso da unas
  27 escrituras por elemento, es decir O(n·∛n) movimientos, aunque las comparaciones sigan siendo
  O(n). Por eso tarda unas 4 veces más que el caso ordenado y aun así menos de la mitad que el
  aleatorio.
- **Movimientos en el caso aleatorio.** También dependen del tamaño de bloque (unos 19 por
  elemento con n = 100,000). Los bloques pequeños mantienen bajo ese costo comparado con insertar
  en un solo arreglo grande, que haría O(n²) movimientos.
- **Tipo de dato.** Las comparaciones casi no cambian entre tipos; el tiempo sí, porque comparar
  `string` y `decimal` cuesta más que comparar `int`. Con `char` hay muchos valores repetidos
  (solo 52 letras distintas) y se registran cerca de la mitad de movimientos que con los demás tipos.

**Cuándo conviene:** datos casi ordenados o que llegan poco a poco (se puede insertar en línea),
cuando se necesita estabilidad y cuando la memoria extra O(n) no es problema.
**Cuándo evitarlo:** memoria muy limitada (no es in-place) o arreglos pequeños, donde un
algoritmo simple como inserción tiene menos sobrecosto.

## Referencias

- Cypher, R. y Sanz, J. L. C. (1992). *Cubesort: A parallel algorithm for sorting N data items
  with S-sorters*. Journal of Algorithms, 13(2), 211-234. (Origen del nombre.)
- Van den Hoven, I. (2014). Implementación de Cubesort en C basada en un *binary cube*.
  https://github.com/scandum/binary_cube
- Wikipedia: Cubesort. https://en.wikipedia.org/wiki/Cubesort
