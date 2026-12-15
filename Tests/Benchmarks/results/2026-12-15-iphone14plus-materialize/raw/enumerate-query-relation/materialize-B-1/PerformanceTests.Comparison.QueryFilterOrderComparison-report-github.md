```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   414.9 μs |  2.90 μs |  1.92 μs |   414.6 μs |  1.00 |  147.9492 |   2.4414 |   2.4414 |  72.57 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   492.7 μs |  6.61 μs |  4.37 μs |   493.2 μs |  1.19 |  142.5781 |   2.9297 |   2.9297 |  69.42 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   434.5 μs |  2.72 μs |  1.80 μs |   434.5 μs |  1.05 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,276.7 μs | 24.22 μs | 16.02 μs | 4,273.4 μs |  1.00 | 1382.8125 |  46.8750 |  46.8750 | 702.12 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,479.8 μs | 91.46 μs | 60.49 μs | 5,509.2 μs |  1.28 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,140.5 μs | 25.74 μs | 17.03 μs | 5,140.8 μs |  1.20 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
