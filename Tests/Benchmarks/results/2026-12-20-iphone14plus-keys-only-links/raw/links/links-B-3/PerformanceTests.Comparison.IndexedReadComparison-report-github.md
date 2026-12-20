```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error       | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|------------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  1,522.1 μs |    73.10 μs |  48.35 μs |  1,520.0 μs |  1.00 |    0.04 |  1027.3438 |         - |         - |   492.2 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,879.0 μs |    93.31 μs |  61.72 μs |  2,885.1 μs |  1.89 |    0.07 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.86 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 16,451.6 μs |   194.68 μs | 128.77 μs | 16,450.4 μs |  1.00 |    0.01 | 10171.8750 |         - |         - | 4921.96 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 33,309.4 μs | 1,043.41 μs | 690.15 μs | 33,465.1 μs |  2.02 |    0.04 |  7266.6667 | 1066.6667 | 1066.6667 | 4254.89 KB |        0.86 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    367.2 μs |    14.96 μs |   9.90 μs |    372.2 μs |  1.00 |    0.04 |   337.4023 |         - |         - |  164.07 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,060.8 μs |   136.85 μs |  90.52 μs |  3,111.3 μs |  8.34 |    0.32 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.58 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  3,778.6 μs |    83.63 μs |  55.32 μs |  3,797.7 μs |  1.00 |    0.02 |  3371.0938 |         - |         - | 1640.65 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 36,321.2 μs |   206.59 μs | 108.05 μs | 36,340.5 μs |  9.61 |    0.14 |  7266.6667 | 1066.6667 | 1066.6667 | 4254.89 KB |        2.59 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |    835.0 μs |    14.69 μs |   9.71 μs |    838.7 μs |  1.00 |    0.02 |   476.5625 |         - |         - |  234.38 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,476.9 μs |    11.07 μs |   7.32 μs |  3,477.0 μs |  4.16 |    0.05 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.81 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 |  8,480.4 μs |    46.49 μs |  30.75 μs |  8,475.7 μs |  1.00 |    0.00 |  4765.6250 |         - |         - | 2343.83 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 38,006.3 μs |   173.93 μs | 115.04 μs | 37,997.0 μs |  4.48 |    0.02 |  7307.6923 | 1076.9231 | 1076.9231 |    4255 KB |        1.82 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  2,286.7 μs |     6.07 μs |   3.61 μs |  2,287.7 μs |  1.00 |    0.00 |  1355.4688 |         - |         - |  656.27 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,446.9 μs |     7.63 μs |   4.54 μs |  3,446.6 μs |  1.51 |    0.00 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.65 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 23,234.5 μs |    75.56 μs |  49.98 μs | 23,238.0 μs |  1.00 |    0.00 | 13531.2500 |         - |         - | 6562.66 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 38,145.9 μs |   208.12 μs | 137.66 μs | 38,137.5 μs |  1.64 |    0.01 |  7307.6923 | 1076.9231 | 1076.9231 |    4255 KB |        0.65 |
