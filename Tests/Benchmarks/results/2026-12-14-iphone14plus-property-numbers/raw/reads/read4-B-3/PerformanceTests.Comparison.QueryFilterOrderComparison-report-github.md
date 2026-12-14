```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   414.9 μs |  2.20 μs |  1.46 μs |   414.8 μs |  1.00 |  147.9492 |   2.4414 |   2.4414 |  72.55 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   501.0 μs |  1.13 μs |  0.59 μs |   501.1 μs |  1.21 |  141.6016 |   2.9297 |   2.9297 |  69.42 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   439.2 μs |  1.92 μs |  1.27 μs |   439.2 μs |  1.06 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,280.5 μs | 23.85 μs | 15.77 μs | 4,286.0 μs |  1.00 | 1398.4375 |  46.8750 |  46.8750 | 702.11 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,586.1 μs | 19.92 μs | 13.17 μs | 5,583.9 μs |  1.31 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,219.9 μs | 24.23 μs | 14.42 μs | 5,222.7 μs |  1.22 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
