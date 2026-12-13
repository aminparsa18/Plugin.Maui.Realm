```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                            | Rows  | Mean     | Error    | StdDev   | Median   | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|------------------------------------------------------------------ |------ |---------:|---------:|---------:|---------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + Take + ToList&#39;    | 1000  | 120.1 μs |  3.54 μs |  2.34 μs | 120.4 μs |  1.00 |    0.03 | 36.0107 | 0.9766 | 0.9766 |  17.79 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + Take + ToList&#39; | 1000  | 162.6 μs |  5.81 μs |  3.84 μs | 164.8 μs |  1.35 |    0.04 | 41.5039 |      - |      - |  20.02 KB |        1.13 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY ... LIMIT&#39;            | 1000  | 118.1 μs |  3.95 μs |  2.61 μs | 116.7 μs |  0.98 |    0.03 | 19.7754 | 0.1221 | 0.1221 |   9.52 KB |        0.54 |
|                                                                   |       |          |          |          |          |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + Take + ToList&#39;    | 10000 | 331.9 μs | 15.14 μs | 10.01 μs | 330.3 μs |  1.00 |    0.04 | 35.6445 | 0.9766 | 0.9766 |  17.79 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + Take + ToList&#39; | 10000 | 869.9 μs | 35.58 μs | 23.54 μs | 881.9 μs |  2.62 |    0.10 | 41.0156 |      - |      - |  20.03 KB |        1.13 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY ... LIMIT&#39;            | 10000 | 818.9 μs | 37.14 μs | 24.57 μs | 833.9 μs |  2.47 |    0.10 | 19.5313 |      - |      - |   9.53 KB |        0.54 |
