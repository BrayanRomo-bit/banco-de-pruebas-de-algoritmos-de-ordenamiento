# Reporte de Practica 5.2: Banco de pruebas de algoritmos de ordenamiento

## 1. Objetivo

Implementar los algoritmos de ordenamiento clasicos y construir un banco de pruebas automatizado capaz de generar conjuntos de datos numericos bajo tres condiciones iniciales (aleatorio, previamente ordenado e inverso) para tamanos de 10,000, 50,000 y 100,000 registros, midiendo y comparando sus tiempos de ejecucion y tiempo de CPU.

## 2. Metodologia y entorno de ejecucion

- **Plataforma:** .NET 10 (`net10.0-windows`), compilado en modo `Release`.
- **Tamanos de prueba:** 10,000, 50,000 y 100,000 enteros de 32 bits.
- **Condiciones de entrada:**
  - **Aleatorio:** valores generados con semilla fija (`42`) para garantizar reproducibilidad entre algoritmos.
  - **Ordenado:** secuencia ascendente de `0` a `n - 1`.
  - **Inverso:** secuencia descendente de `n` a `1`.
- **Medicion de tiempo:** Se registro el tiempo transcurrido de alta resolucion mediante `System.Diagnostics.Stopwatch` (en milisegundos) y el tiempo de CPU del proceso mediante `Process.TotalProcessorTime` (resolucion del temporizador de sistema de 15.625 ms en Windows). Cada algoritmo recibio una copia independiente del arreglo base y se realizo un calentamiento previo (warmup) sobre 64 elementos para evitar sesgos de compilacion JIT.
- **Verificacion:** En las 72 ejecuciones totales (8 algoritmos x 3 tamanos x 3 condiciones), el arreglo resultante fue verificado en orden ascendente sin errores.

## 3. Algoritmos evaluados

| Algoritmo | Complejidad promedio | Mejor caso | Peor caso | Notas de implementacion |
| :--- | :--- | :--- | :--- | :--- |
| Burbuja | O(n^2) | O(n) | O(n^2) | Bandera de terminacion temprana cuando no hay intercambios |
| Seleccion | O(n^2) | O(n^2) | O(n^2) | Busqueda del minimo en cada pasada |
| Insercion | O(n^2) | O(n) | O(n^2) | Desplazamiento directo sin intercambios repetidos |
| Shell | O(n log^2 n) | O(n log n) | O(n log^2 n) | Secuencia de saltos de Knuth (`3h + 1`) |
| Mezcla (Merge) | O(n log n) | O(n log n) | O(n log n) | Arreglo auxiliar unico y corte temprano si ya esta ordenado |
| Rapido (Quick) | O(n log n) | O(n log n) | O(n^2) | Version iterativa con pivote mediana de tres y particion menor primero |
| Monticulos (Heap) | O(n log n) | O(n log n) | O(n log n) | Construccion de max-heap in-place |
| Radix | O(n * k) | O(n * k) | O(n * k) | Radix LSD base 256 (4 pasadas) con soporte para enteros con signo |

## 4. Tablas de rendimiento

### 4.1 Conjunto de 10,000 registros

| Algoritmo | Aleatorio (ms) | Aleatorio CPU (ms) | Ordenado (ms) | Ordenado CPU (ms) | Inverso (ms) | Inverso CPU (ms) |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| Burbuja | 83.266 | 62.500 | 0.025 | 0.000 | 91.401 | 78.125 |
| Seleccion | 33.279 | 46.875 | 38.271 | 31.250 | 32.806 | 31.250 |
| Insercion | 14.712 | 15.625 | 0.022 | 0.000 | 27.248 | 31.250 |
| Shell | 1.471 | 0.000 | 0.115 | 0.000 | 0.190 | 0.000 |
| Mezcla (Merge) | 2.781 | 0.000 | 0.307 | 0.000 | 2.676 | 15.625 |
| Rapido (Quick) | 2.506 | 0.000 | 3.205 | 0.000 | 1.717 | 15.625 |
| Monticulos (Heap) | 4.854 | 0.000 | 2.605 | 0.000 | 0.542 | 0.000 |
| Radix | 2.693 | 0.000 | 0.148 | 0.000 | 0.163 | 0.000 |

### 4.2 Conjunto de 50,000 registros

| Algoritmo | Aleatorio (ms) | Aleatorio CPU (ms) | Ordenado (ms) | Ordenado CPU (ms) | Inverso (ms) | Inverso CPU (ms) |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| Burbuja | 3569.301 | 3562.500 | 0.056 | 0.000 | 2245.472 | 2250.000 |
| Seleccion | 675.197 | 671.875 | 667.086 | 687.500 | 735.600 | 718.750 |
| Insercion | 325.108 | 328.125 | 0.058 | 0.000 | 657.368 | 656.250 |
| Shell | 4.651 | 0.000 | 0.396 | 0.000 | 0.660 | 0.000 |
| Mezcla (Merge) | 3.553 | 15.625 | 0.393 | 0.000 | 1.348 | 0.000 |
| Rapido (Quick) | 4.840 | 0.000 | 0.632 | 0.000 | 1.342 | 15.625 |
| Monticulos (Heap) | 3.963 | 0.000 | 2.503 | 0.000 | 2.855 | 0.000 |
| Radix | 0.693 | 0.000 | 0.769 | 0.000 | 0.877 | 0.000 |

### 4.3 Conjunto de 100,000 registros

| Algoritmo | Aleatorio (ms) | Aleatorio CPU (ms) | Ordenado (ms) | Ordenado CPU (ms) | Inverso (ms) | Inverso CPU (ms) |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| Burbuja | 14537.323 | 14500.000 | 0.093 | 0.000 | 8919.183 | 8843.750 |
| Seleccion | 2655.323 | 2656.250 | 2647.111 | 2625.000 | 2937.274 | 2921.875 |
| Insercion | 1326.169 | 1343.750 | 0.110 | 0.000 | 2660.425 | 2609.375 |
| Shell | 8.480 | 15.625 | 1.151 | 0.000 | 1.721 | 0.000 |
| Mezcla (Merge) | 7.823 | 0.000 | 0.614 | 0.000 | 2.660 | 0.000 |
| Rapido (Quick) | 6.048 | 15.625 | 1.354 | 0.000 | 2.764 | 0.000 |
| Monticulos (Heap) | 9.070 | 15.625 | 5.308 | 15.625 | 5.631 | 31.250 |
| Radix | 1.451 | 0.000 | 1.467 | 0.000 | 1.597 | 0.000 |

## 5. Graficas de tiempo de CPU y ejecucion

### 5.1 Comparativa general en 100,000 registros (Orden Aleatorio)

```mermaid
xychart-beta
    title "Tiempo de ejecucion (ms) - 100,000 registros (Aleatorio)"
    x-axis ["Burbuja", "Seleccion", "Insercion", "Heap", "Shell", "Merge", "Quick", "Radix"]
    y-axis "Tiempo (ms)" 0 --> 15000
    bar [14537.323, 2655.323, 1326.169, 9.070, 8.480, 7.823, 6.048, 1.451]
```

### 5.2 Comparativa de algoritmos eficientes en 100,000 registros (Aleatorio vs Inverso)

```mermaid
xychart-beta
    title "Algoritmos O(n log n) y O(n * k) - 100,000 registros (ms)"
    x-axis ["Shell", "Merge", "Quick", "Heap", "Radix"]
    y-axis "Tiempo (ms)" 0 --> 10
    bar [8.480, 7.823, 6.048, 9.070, 1.451]
    line [1.721, 2.660, 2.764, 5.631, 1.597]
```

### 5.3 Escalabilidad en orden inverso (10,000 vs 50,000 vs 100,000 registros)

```mermaid
xychart-beta
    title "Crecimiento de tiempo O(n^2) en orden inverso (ms)"
    x-axis ["10,000", "50,000", "100,000"]
    y-axis "Tiempo (ms)" 0 --> 9500
    line [91.401, 2245.472, 8919.183]
    line [32.806, 735.600, 2937.274]
    line [27.248, 657.368, 2660.425]
```

## 6. Analisis de resultados y conclusiones

1. **Impacto de la complejidad cuadratica:** Al pasar de 10,000 a 100,000 registros (un factor de 10x en el tamano de entrada), los algoritmos $O(n^2)$ incrementaron su tiempo aproximadamente en un factor de 100x. Por ejemplo, en orden aleatorio, Burbuja paso de 83.266 ms a 14,537.323 ms, Seleccion de 33.279 ms a 2,655.323 ms e Insercion de 14.712 ms a 1,326.169 ms.
2. **Sensibilidad al estado inicial de los datos:**
   - **Ordenado:** Burbuja (0.093 ms en 100k) e Insercion (0.110 ms en 100k) aprovecharon su mejor caso $O(n)$ gracias a la deteccion de ausencia de intercambios y desplazamientos, superando incluso a algoritmos $O(n \log n)$. Seleccion, en cambio, mantuvo su comportamiento $O(n^2)$ (2,647.111 ms) porque siempre recorre todo el subarreglo restante.
   - **Inverso:** Insercion duplico su tiempo respecto al caso aleatorio (2,660.425 ms vs 1,326.169 ms en 100k) al ejecutar el maximo numero de desplazamientos posibles.
3. **Estabilidad de los metodos eficientes:** Shell, Merge, Quick y Heap se mantuvieron por debajo de los 10 ms incluso con 100,000 registros. El uso de pivote mediana de tres y pila iterativa en QuickSort evito la degradacion a $O(n^2)$ y posibles desbordamientos de pila en entradas ordenadas o inversas.
4. **Rendimiento de RadixSort:** RadixSort obtuvo los tiempos mas bajos y estables en 100,000 registros (1.451 ms aleatorio, 1.467 ms ordenado, 1.597 ms inverso), demostrando su comportamiento lineal $O(n \cdot k)$ independiente de la distribucion inicial de los datos.
