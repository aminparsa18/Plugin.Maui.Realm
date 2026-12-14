```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   363.0 μs |  11.27 μs |   7.45 μs |   364.2 μs |  1.00 |    0.03 |  149.4141 |   2.4414 |   2.4414 |  72.54 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   443.4 μs |  10.45 μs |   6.22 μs |   445.0 μs |  1.22 |    0.03 |  142.5781 |   2.9297 |   2.9297 |  69.41 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   377.4 μs |  12.96 μs |   8.58 μs |   381.3 μs |  1.04 |    0.03 |  118.1641 |   6.8359 |   6.8359 |  59.36 KB |        0.82 |
|                                                            |       |            |           |           |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,084.4 μs |  54.28 μs |  35.90 μs | 4,075.3 μs |  1.00 |    0.01 | 1390.6250 |  46.8750 |  46.8750 | 702.02 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 4,969.5 μs | 204.19 μs | 135.06 μs | 5,032.8 μs |  1.22 |    0.03 | 1195.3125 | 195.3125 | 195.3125 | 616.11 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 4,557.5 μs | 212.79 μs | 140.75 μs | 4,558.9 μs |  1.12 |    0.03 | 1195.3125 | 195.3125 | 195.3125 | 606.05 KB |        0.86 |
