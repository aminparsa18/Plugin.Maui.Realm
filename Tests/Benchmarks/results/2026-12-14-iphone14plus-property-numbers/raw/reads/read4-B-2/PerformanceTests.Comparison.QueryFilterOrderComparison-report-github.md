```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   415.0 μs |  1.51 μs |  1.00 μs |   415.3 μs |  1.00 |  147.9492 |   2.4414 |   2.4414 |  72.55 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   503.6 μs |  5.93 μs |  3.92 μs |   503.7 μs |  1.21 |  143.5547 |   2.9297 |   2.9297 |  69.56 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   436.2 μs |  3.42 μs |  2.26 μs |   435.8 μs |  1.05 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,270.2 μs | 25.11 μs | 16.61 μs | 4,269.1 μs |  1.00 | 1390.6250 |  46.8750 |  46.8750 | 702.11 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,558.8 μs | 21.06 μs | 13.93 μs | 5,558.5 μs |  1.30 | 1195.3125 | 195.3125 | 195.3125 | 616.59 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,183.0 μs | 28.99 μs | 19.17 μs | 5,182.7 μs |  1.21 | 1187.5000 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
