```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   409.4 μs |  3.74 μs |  2.48 μs |   408.8 μs |  1.00 |    0.01 |  147.9492 |   2.4414 |   2.4414 |  72.55 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   492.4 μs | 10.35 μs |  6.85 μs |   492.5 μs |  1.20 |    0.02 |  141.6016 |   2.9297 |   2.9297 |  69.42 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   430.1 μs |  1.64 μs |  0.98 μs |   430.1 μs |  1.05 |    0.01 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,195.1 μs | 13.92 μs |  9.21 μs | 4,197.2 μs |  1.00 |    0.00 | 1382.8125 |  46.8750 |  46.8750 | 702.11 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,435.7 μs |  6.49 μs |  3.39 μs | 5,434.2 μs |  1.30 |    0.00 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,160.5 μs | 19.71 μs | 13.04 μs | 5,161.1 μs |  1.23 |    0.00 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
