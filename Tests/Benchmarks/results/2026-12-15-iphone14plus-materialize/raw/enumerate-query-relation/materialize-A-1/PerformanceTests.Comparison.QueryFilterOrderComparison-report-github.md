```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   406.8 μs |  3.04 μs |  2.01 μs |   406.7 μs |  1.00 |  147.9492 |   2.4414 |   2.4414 |  72.55 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   492.5 μs |  7.73 μs |  5.11 μs |   492.8 μs |  1.21 |  141.6016 |   2.9297 |   2.9297 |  69.42 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   427.9 μs |  3.48 μs |  2.30 μs |   427.8 μs |  1.05 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,153.2 μs | 20.49 μs | 13.55 μs | 4,154.0 μs |  1.00 | 1382.8125 |  46.8750 |  46.8750 | 702.11 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,383.5 μs | 65.88 μs | 43.58 μs | 5,386.3 μs |  1.30 | 1187.5000 | 203.1250 | 203.1250 |  616.5 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,105.9 μs | 45.92 μs | 30.38 μs | 5,096.8 μs |  1.23 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
