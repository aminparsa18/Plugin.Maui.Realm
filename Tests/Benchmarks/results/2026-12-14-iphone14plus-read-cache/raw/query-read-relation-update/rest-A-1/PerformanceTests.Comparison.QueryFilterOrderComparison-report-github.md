```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   363.7 μs |  10.15 μs |   6.71 μs |   364.1 μs |  1.00 |    0.02 |  149.4141 |   2.4414 |   2.4414 |  72.54 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   440.6 μs |  16.20 μs |  10.71 μs |   446.3 μs |  1.21 |    0.04 |  143.0664 |   2.9297 |   2.9297 |  69.41 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   379.8 μs |  13.94 μs |   9.22 μs |   384.1 μs |  1.04 |    0.03 |  118.6523 |   6.3477 |   6.3477 |  59.36 KB |        0.82 |
|                                                            |       |            |           |           |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,142.0 μs |  55.46 μs |  36.68 μs | 4,146.2 μs |  1.00 |    0.01 | 1398.4375 |  46.8750 |  46.8750 | 702.02 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,077.5 μs |  21.92 μs |  14.50 μs | 5,079.6 μs |  1.23 |    0.01 | 1195.3125 | 195.3125 | 195.3125 | 616.11 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 4,667.3 μs | 214.83 μs | 142.10 μs | 4,729.8 μs |  1.13 |    0.03 | 1195.3125 | 195.3125 | 195.3125 | 606.05 KB |        0.86 |
