```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.324 μs | 0.0888 μs | 0.0588 μs |  2.317 μs |  1.00 |    0.03 |  1.0059 | 0.0122 | 0.0122 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 32.963 μs | 1.3141 μs | 0.8692 μs | 33.347 μs | 14.19 |    0.50 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  5.856 μs | 0.2527 μs | 0.1672 μs |  5.946 μs |  2.52 |    0.09 |  2.0410 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.483 μs | 0.0327 μs | 0.0217 μs |  2.480 μs |  1.00 |    0.01 |  1.0010 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 33.162 μs | 0.1613 μs | 0.0844 μs | 33.146 μs | 13.35 |    0.12 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  6.072 μs | 0.2673 μs | 0.1768 μs |  5.978 μs |  2.45 |    0.07 |  2.0410 |      - |      - |     998 B |        2.05 |
