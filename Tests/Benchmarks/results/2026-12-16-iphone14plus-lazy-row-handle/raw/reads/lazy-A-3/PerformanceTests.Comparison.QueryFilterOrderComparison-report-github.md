```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   396.6 μs |  2.22 μs |  1.47 μs |   396.7 μs |  1.00 |  148.9258 |   2.4414 |   2.4414 |  72.83 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   515.1 μs |  3.49 μs |  2.31 μs |   515.7 μs |  1.30 |  141.6016 |   2.9297 |   2.9297 |  69.42 KB |        0.95 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   442.0 μs |  2.24 μs |  1.48 μs |   442.1 μs |  1.11 |  118.1641 |   6.8359 |   6.8359 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,026.1 μs | 25.04 μs | 14.90 μs | 4,026.5 μs |  1.00 | 1390.6250 |  46.8750 |  46.8750 | 702.38 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,674.1 μs | 10.32 μs |  5.40 μs | 5,675.2 μs |  1.41 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,304.9 μs | 17.60 μs | 11.64 μs | 5,303.9 μs |  1.32 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
