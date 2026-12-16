```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   403.2 μs |  3.31 μs |  2.19 μs |   402.6 μs |  1.00 |  147.9492 |   2.4414 |   2.4414 |  72.66 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   494.2 μs |  4.60 μs |  3.05 μs |   494.0 μs |  1.23 |  143.5547 |   2.9297 |   2.9297 |  69.42 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   435.7 μs |  3.17 μs |  2.09 μs |   435.3 μs |  1.08 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,201.2 μs | 20.87 μs | 13.81 μs | 4,196.5 μs |  1.00 | 1398.4375 |  46.8750 |  46.8750 | 702.22 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,502.4 μs | 18.57 μs | 12.28 μs | 5,504.2 μs |  1.31 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,182.5 μs | 14.86 μs |  9.83 μs | 5,179.3 μs |  1.23 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
