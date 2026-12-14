```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   333.8 μs |   9.90 μs |   6.55 μs |   334.1 μs |  1.00 |    0.03 |  148.9258 |   2.4414 |   2.4414 |  72.54 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   435.6 μs |  18.58 μs |  12.29 μs |   435.6 μs |  1.31 |    0.04 |  142.0898 |   2.9297 |   2.9297 |  69.41 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   370.9 μs |  17.31 μs |  11.45 μs |   363.6 μs |  1.11 |    0.04 |  118.6523 |   6.3477 |   6.3477 |  59.36 KB |        0.82 |
|                                                            |       |            |           |           |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 3,820.8 μs |  46.23 μs |  30.58 μs | 3,817.0 μs |  1.00 |    0.01 | 1394.5313 |  42.9688 |  42.9688 | 701.98 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 4,850.5 μs |  22.50 μs |  13.39 μs | 4,856.5 μs |  1.27 |    0.01 | 1195.3125 | 195.3125 | 195.3125 | 616.11 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 4,595.8 μs | 198.57 μs | 131.34 μs | 4,599.2 μs |  1.20 |    0.03 | 1195.3125 | 195.3125 | 195.3125 | 606.05 KB |        0.86 |
