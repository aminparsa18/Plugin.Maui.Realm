```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.477 μs | 0.0701 μs | 0.0464 μs |  2.478 μs |  1.00 |    0.03 |  1.0034 | 0.0171 | 0.0171 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 32.239 μs | 1.1884 μs | 0.7860 μs | 31.867 μs | 13.02 |    0.38 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  5.862 μs | 0.2364 μs | 0.1564 μs |  5.956 μs |  2.37 |    0.07 |  2.0313 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.664 μs | 0.0122 μs | 0.0072 μs |  2.665 μs |  1.00 |    0.00 |  0.9961 | 0.0146 | 0.0146 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 34.628 μs | 0.9377 μs | 0.6202 μs | 34.899 μs | 13.00 |    0.22 | 14.8828 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  6.327 μs | 0.2121 μs | 0.1262 μs |  6.361 μs |  2.38 |    0.05 |  2.0313 |      - |      - |     998 B |        2.05 |
