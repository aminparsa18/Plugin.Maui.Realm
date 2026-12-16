```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   378.0 μs |  3.45 μs |  2.28 μs |   377.9 μs |  1.00 |  147.9492 |   2.4414 |   2.4414 |  72.68 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   486.5 μs |  6.22 μs |  4.12 μs |   486.8 μs |  1.29 |  141.6016 |   2.9297 |   2.9297 |  69.42 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   426.6 μs |  4.01 μs |  2.65 μs |   425.2 μs |  1.13 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 3,849.2 μs | 29.31 μs | 19.39 μs | 3,845.5 μs |  1.00 | 1394.5313 |  42.9688 |  42.9688 | 702.18 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,383.7 μs | 60.92 μs | 40.29 μs | 5,399.1 μs |  1.40 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,123.6 μs | 34.32 μs | 20.43 μs | 5,127.1 μs |  1.33 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
