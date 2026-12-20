```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  1,527.9 μs |  74.81 μs |  49.48 μs |  1,533.6 μs |  1.00 |    0.04 |  1025.3906 |         - |         - |   492.2 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,872.8 μs |  78.49 μs |  51.92 μs |  2,871.7 μs |  1.88 |    0.07 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.86 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 16,468.5 μs | 482.15 μs | 318.91 μs | 16,560.1 μs |  1.00 |    0.03 | 10156.2500 |         - |         - | 4921.96 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 33,311.4 μs | 613.86 μs | 406.03 μs | 33,245.7 μs |  2.02 |    0.05 |  7250.0000 | 1062.5000 | 1062.5000 | 4254.85 KB |        0.86 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    379.6 μs |   9.92 μs |   6.56 μs |    381.6 μs |  1.00 |    0.02 |   337.8906 |         - |         - |  164.07 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,024.6 μs | 108.03 μs |  71.46 μs |  3,004.7 μs |  7.97 |    0.23 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.58 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  3,899.1 μs |  45.95 μs |  30.39 μs |  3,886.4 μs |  1.00 |    0.01 |  3375.0000 |         - |         - | 1640.65 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 36,991.7 μs | 172.39 μs | 114.03 μs | 36,993.2 μs |  9.49 |    0.08 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        2.59 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |    841.3 μs |   3.00 μs |   1.98 μs |    841.5 μs |  1.00 |    0.00 |   477.5391 |         - |         - |  234.38 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,470.7 μs |  15.69 μs |  10.38 μs |  3,472.1 μs |  4.13 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.81 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 |  8,621.8 μs |  43.53 μs |  28.79 μs |  8,617.2 μs |  1.00 |    0.00 |  4765.6250 |         - |         - | 2343.83 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 38,461.2 μs | 261.10 μs | 172.70 μs | 38,439.3 μs |  4.46 |    0.02 |  7230.7692 | 1076.9231 | 1076.9231 |    4255 KB |        1.82 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  2,332.9 μs |  11.85 μs |   7.84 μs |  2,333.3 μs |  1.00 |    0.00 |  1355.4688 |         - |         - |  656.27 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,492.9 μs |   2.29 μs |   1.20 μs |  3,492.9 μs |  1.50 |    0.00 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.65 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 23,705.7 μs | 129.54 μs |  85.68 μs | 23,706.6 μs |  1.00 |    0.00 | 13562.5000 |         - |         - | 6562.66 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 38,635.6 μs | 267.65 μs | 177.03 μs | 38,629.5 μs |  1.63 |    0.01 |  7307.6923 | 1076.9231 | 1076.9231 |    4255 KB |        0.65 |
