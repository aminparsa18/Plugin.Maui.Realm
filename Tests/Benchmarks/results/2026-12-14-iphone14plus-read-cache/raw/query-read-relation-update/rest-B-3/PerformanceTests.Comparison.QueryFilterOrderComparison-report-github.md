```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   333.3 μs |  10.23 μs |   6.77 μs |   333.9 μs |  1.00 |    0.03 |  149.4141 |   2.4414 |   2.4414 |  72.54 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   439.0 μs |  18.04 μs |  11.94 μs |   446.3 μs |  1.32 |    0.04 |  142.0898 |   3.4180 |   3.4180 |  69.41 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   371.8 μs |  15.53 μs |  10.27 μs |   365.8 μs |  1.12 |    0.04 |  118.6523 |   6.3477 |   6.3477 |  59.36 KB |        0.82 |
|                                                            |       |            |           |           |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 3,827.9 μs |  37.71 μs |  22.44 μs | 3,832.7 μs |  1.00 |    0.01 | 1398.4375 |  42.9688 |  42.9688 | 701.98 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 4,938.1 μs | 228.24 μs | 150.97 μs | 4,849.3 μs |  1.29 |    0.04 | 1195.3125 | 195.3125 | 195.3125 | 616.11 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 4,643.3 μs | 195.95 μs | 129.61 μs | 4,724.5 μs |  1.21 |    0.03 | 1195.3125 | 195.3125 | 195.3125 | 606.05 KB |        0.86 |
