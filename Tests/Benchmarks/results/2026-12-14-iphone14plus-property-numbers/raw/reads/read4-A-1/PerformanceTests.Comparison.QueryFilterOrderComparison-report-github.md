```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   421.9 μs |  1.69 μs |  1.12 μs |   422.1 μs |  1.00 |  147.9492 |   2.4414 |   2.4414 |   72.7 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   485.5 μs |  8.42 μs |  5.57 μs |   486.4 μs |  1.15 |  142.5781 |   2.9297 |   2.9297 |  69.41 KB |        0.95 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   426.9 μs |  5.86 μs |  3.06 μs |   427.7 μs |  1.01 |  118.1641 |   6.8359 |   6.8359 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,452.2 μs | 34.43 μs | 22.77 μs | 4,450.6 μs |  1.00 | 1398.4375 |  46.8750 |  46.8750 | 702.26 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,327.3 μs | 70.10 μs | 46.36 μs | 5,320.0 μs |  1.20 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,015.3 μs | 14.12 μs |  8.40 μs | 5,014.2 μs |  1.13 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
