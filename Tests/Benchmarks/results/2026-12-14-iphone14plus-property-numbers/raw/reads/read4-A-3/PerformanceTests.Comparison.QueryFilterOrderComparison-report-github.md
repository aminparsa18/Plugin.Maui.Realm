```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   441.8 μs |  3.24 μs |  2.14 μs |   441.2 μs |  1.00 |  147.9492 |   2.4414 |   2.4414 |  72.71 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   495.3 μs |  6.33 μs |  4.19 μs |   497.0 μs |  1.12 |  142.5781 |   2.9297 |   2.9297 |  69.42 KB |        0.95 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   438.5 μs |  2.67 μs |  1.77 μs |   438.0 μs |  0.99 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,624.9 μs | 25.30 μs | 16.73 μs | 4,625.2 μs |  1.00 | 1390.6250 |  46.8750 |  46.8750 | 702.26 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,580.8 μs | 23.57 μs | 14.03 μs | 5,583.3 μs |  1.21 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,220.7 μs | 18.19 μs | 10.82 μs | 5,217.2 μs |  1.13 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
