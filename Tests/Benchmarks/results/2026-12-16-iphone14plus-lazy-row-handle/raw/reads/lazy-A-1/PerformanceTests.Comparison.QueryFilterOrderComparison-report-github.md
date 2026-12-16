```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   388.1 μs |  2.46 μs |  1.63 μs |   387.9 μs |  1.00 |  148.9258 |   2.4414 |   2.4414 |  72.68 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   503.2 μs |  0.93 μs |  0.55 μs |   503.3 μs |  1.30 |  142.5781 |   2.9297 |   2.9297 |  69.42 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   439.2 μs |  2.32 μs |  1.54 μs |   439.3 μs |  1.13 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,007.8 μs | 28.84 μs | 19.07 μs | 4,010.4 μs |  1.00 | 1398.4375 |  46.8750 |  46.8750 | 702.23 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,577.7 μs | 27.25 μs | 18.03 μs | 5,572.8 μs |  1.39 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,193.7 μs | 21.19 μs | 14.02 μs | 5,188.5 μs |  1.30 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
