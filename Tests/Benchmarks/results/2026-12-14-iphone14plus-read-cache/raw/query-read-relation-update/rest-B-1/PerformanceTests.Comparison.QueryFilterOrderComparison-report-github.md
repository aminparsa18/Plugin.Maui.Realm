```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   339.5 μs |  10.86 μs |   7.18 μs |   340.2 μs |  1.00 |    0.03 |  149.4141 |   2.4414 |   2.4414 |  72.54 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   438.6 μs |  16.66 μs |  11.02 μs |   445.3 μs |  1.29 |    0.04 |  142.5781 |   2.9297 |   2.9297 |  69.41 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   378.6 μs |  15.54 μs |  10.28 μs |   384.4 μs |  1.12 |    0.04 |  118.6523 |   6.3477 |   6.3477 |  59.36 KB |        0.82 |
|                                                            |       |            |           |           |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 3,954.5 μs |  51.74 μs |  34.22 μs | 3,951.2 μs |  1.00 |    0.01 | 1398.4375 |  42.9688 |  42.9688 | 701.98 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 4,907.2 μs |  38.64 μs |  20.21 μs | 4,910.7 μs |  1.24 |    0.01 | 1109.3750 | 218.7500 | 218.7500 | 616.23 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 4,679.6 μs | 205.83 μs | 136.14 μs | 4,749.9 μs |  1.18 |    0.03 | 1195.3125 | 195.3125 | 195.3125 | 606.05 KB |        0.86 |
