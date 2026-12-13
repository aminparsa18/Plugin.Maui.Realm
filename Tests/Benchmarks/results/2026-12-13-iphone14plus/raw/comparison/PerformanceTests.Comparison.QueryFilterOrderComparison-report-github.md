```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   356.4 μs |  11.09 μs |   7.34 μs |   356.5 μs |  1.00 |    0.03 |  149.4141 |   2.4414 |   2.4414 |  72.52 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   441.2 μs |  15.59 μs |  10.31 μs |   446.0 μs |  1.24 |    0.04 |  142.0898 |   2.9297 |   2.9297 |  69.41 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   374.7 μs |  15.30 μs |  10.12 μs |   378.9 μs |  1.05 |    0.03 |  118.1641 |   6.8359 |   6.8359 |  59.36 KB |        0.82 |
|                                                            |       |            |           |           |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,041.4 μs |  67.80 μs |  44.84 μs | 4,033.1 μs |  1.00 |    0.01 | 1390.6250 |  54.6875 |  54.6875 | 701.97 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 4,946.9 μs | 225.08 μs | 148.88 μs | 5,025.9 μs |  1.22 |    0.04 | 1109.3750 | 218.7500 | 218.7500 | 616.01 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 4,539.1 μs | 160.96 μs | 106.47 μs | 4,503.7 μs |  1.12 |    0.03 | 1195.3125 | 195.3125 | 195.3125 | 605.85 KB |        0.86 |
