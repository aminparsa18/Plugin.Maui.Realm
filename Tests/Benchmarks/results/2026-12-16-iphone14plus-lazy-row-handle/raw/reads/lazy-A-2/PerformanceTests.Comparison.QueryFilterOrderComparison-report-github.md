```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   394.8 μs |  2.22 μs |  1.47 μs |   395.0 μs |  1.00 |  148.9258 |   2.4414 |   2.4414 |  72.68 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   515.0 μs |  1.32 μs |  0.79 μs |   515.4 μs |  1.30 |  143.5547 |   2.9297 |   2.9297 |  69.57 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   442.8 μs |  4.94 μs |  3.27 μs |   442.7 μs |  1.12 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,053.9 μs | 21.83 μs | 14.44 μs | 4,051.9 μs |  1.00 | 1398.4375 |  46.8750 |  46.8750 | 702.23 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,632.0 μs | 26.54 μs | 15.80 μs | 5,634.4 μs |  1.39 | 1195.3125 | 195.3125 | 195.3125 | 616.59 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,245.5 μs | 22.72 μs | 13.52 μs | 5,241.4 μs |  1.29 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
