```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   377.9 μs |  3.75 μs |  2.48 μs |   377.2 μs |  1.00 |    0.01 |  148.4375 |   2.4414 |   2.4414 |  72.66 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   474.9 μs | 19.07 μs | 12.61 μs |   466.1 μs |  1.26 |    0.03 |  143.0664 |   2.9297 |   2.9297 |  69.41 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   418.3 μs |  3.95 μs |  2.35 μs |   419.3 μs |  1.11 |    0.01 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 3,916.5 μs | 88.39 μs | 58.47 μs | 3,924.1 μs |  1.00 |    0.02 | 1402.3438 |  42.9688 |  42.9688 | 702.16 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,022.0 μs | 35.01 μs | 23.16 μs | 5,026.4 μs |  1.28 |    0.02 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 4,839.3 μs | 66.63 μs | 44.07 μs | 4,833.9 μs |  1.24 |    0.02 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
