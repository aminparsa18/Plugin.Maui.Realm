```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.473 μs | 0.0658 μs | 0.0435 μs |  2.488 μs |  1.00 |    0.02 |  1.0034 | 0.0171 | 0.0171 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 32.299 μs | 1.4102 μs | 0.9328 μs | 31.743 μs | 13.07 |    0.42 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  5.794 μs | 0.2415 μs | 0.1597 μs |  5.793 μs |  2.34 |    0.07 |  2.0313 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.673 μs | 0.0219 μs | 0.0130 μs |  2.669 μs |  1.00 |    0.01 |  0.9961 | 0.0146 | 0.0146 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 34.397 μs | 1.6529 μs | 1.0933 μs | 35.133 μs | 12.87 |    0.39 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  6.121 μs | 0.2657 μs | 0.1757 μs |  6.002 μs |  2.29 |    0.06 |  2.0410 |      - |      - |     998 B |        2.05 |
