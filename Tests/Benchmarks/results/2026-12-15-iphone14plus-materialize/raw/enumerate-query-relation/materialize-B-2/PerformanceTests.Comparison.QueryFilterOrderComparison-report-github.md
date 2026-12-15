```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   416.3 μs |  1.97 μs |  1.17 μs |   416.4 μs |  1.00 |  147.9492 |   2.4414 |   2.4414 |  72.57 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   501.4 μs |  1.42 μs |  0.84 μs |   501.0 μs |  1.20 |  142.5781 |   2.9297 |   2.9297 |  69.42 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   440.6 μs |  3.95 μs |  2.61 μs |   440.9 μs |  1.06 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,377.7 μs | 18.43 μs | 12.19 μs | 4,379.9 μs |  1.00 | 1390.6250 |  46.8750 |  46.8750 | 702.12 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,585.1 μs | 17.40 μs | 11.51 μs | 5,582.6 μs |  1.28 | 1179.6875 | 203.1250 | 203.1250 |  616.5 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,219.2 μs | 28.34 μs | 18.75 μs | 5,225.7 μs |  1.19 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
