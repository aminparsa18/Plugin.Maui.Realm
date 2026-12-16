```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   414.0 μs |  1.85 μs |  1.22 μs |   414.0 μs |  1.00 |  147.9492 |   2.4414 |   2.4414 |  72.66 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   519.2 μs |  5.14 μs |  3.40 μs |   518.7 μs |  1.25 |  142.5781 |   2.9297 |   2.9297 |  69.42 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   452.7 μs |  2.31 μs |  1.53 μs |   452.2 μs |  1.09 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,267.3 μs | 27.00 μs | 17.86 μs | 4,271.5 μs |  1.00 | 1390.6250 |  46.8750 |  46.8750 | 702.22 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,697.6 μs | 25.70 μs | 17.00 μs | 5,695.8 μs |  1.34 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,287.9 μs | 17.24 μs | 11.41 μs | 5,290.3 μs |  1.24 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
