```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   409.9 μs |  2.83 μs |  1.69 μs |   409.6 μs |  1.00 |  147.9492 |   2.4414 |   2.4414 |  72.71 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   493.2 μs |  7.97 μs |  5.27 μs |   493.0 μs |  1.20 |  141.6016 |   2.9297 |   2.9297 |  69.42 KB |        0.95 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   439.4 μs |  1.86 μs |  1.23 μs |   439.4 μs |  1.07 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,347.4 μs | 24.18 μs | 15.99 μs | 4,345.6 μs |  1.00 | 1390.6250 |  46.8750 |  46.8750 | 702.26 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,562.3 μs | 22.16 μs | 13.19 μs | 5,564.0 μs |  1.28 | 1101.5625 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,151.9 μs | 22.61 μs | 14.95 μs | 5,148.8 μs |  1.19 | 1187.5000 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
