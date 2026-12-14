```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   430.2 μs |  3.38 μs |  2.24 μs |   430.2 μs |  1.00 |  147.9492 |   2.4414 |   2.4414 |  72.71 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   488.9 μs |  3.75 μs |  2.48 μs |   489.1 μs |  1.14 |  140.6250 |   2.9297 |   2.9297 |  69.42 KB |        0.95 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   435.9 μs |  1.43 μs |  0.85 μs |   435.9 μs |  1.01 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,476.5 μs | 19.52 μs | 12.91 μs | 4,474.9 μs |  1.00 | 1382.8125 |  46.8750 |  46.8750 | 702.26 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,516.7 μs | 24.07 μs | 14.33 μs | 5,514.0 μs |  1.23 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,179.5 μs | 18.53 μs | 12.25 μs | 5,182.4 μs |  1.16 | 1187.5000 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
