```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   361.0 μs |  11.93 μs |   7.89 μs |   362.1 μs |  1.00 |    0.03 |  148.9258 |   2.4414 |   2.4414 |  72.54 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   435.8 μs |  18.68 μs |  12.36 μs |   427.5 μs |  1.21 |    0.04 |  142.5781 |   2.9297 |   2.9297 |  69.41 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   376.2 μs |  15.51 μs |  10.26 μs |   379.6 μs |  1.04 |    0.03 |  118.1641 |   6.8359 |   6.8359 |  59.37 KB |        0.82 |
|                                                            |       |            |           |           |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,105.9 μs |  35.32 μs |  23.37 μs | 4,110.4 μs |  1.00 |    0.01 | 1382.8125 |  46.8750 |  46.8750 | 702.02 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 4,887.9 μs | 217.79 μs | 144.05 μs | 4,802.5 μs |  1.19 |    0.03 | 1195.3125 | 195.3125 | 195.3125 | 616.11 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 4,571.1 μs | 192.19 μs | 127.12 μs | 4,503.7 μs |  1.11 |    0.03 | 1195.3125 | 195.3125 | 195.3125 | 606.05 KB |        0.86 |
