```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  1,549.5 μs |  54.83 μs |  36.27 μs |  1,548.5 μs |  1.00 |    0.03 |  1023.4375 |         - |         - |   492.2 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,895.2 μs | 103.48 μs |  68.45 μs |  2,890.8 μs |  1.87 |    0.06 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.86 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 16,646.4 μs | 450.27 μs | 297.82 μs | 16,736.4 μs |  1.00 |    0.02 | 10156.2500 |         - |         - | 4922.04 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 33,302.1 μs | 821.51 μs | 543.38 μs | 33,293.6 μs |  2.00 |    0.05 |  7250.0000 | 1062.5000 | 1062.5000 | 4254.85 KB |        0.86 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    385.8 μs |   6.48 μs |   3.86 μs |    387.0 μs |  1.00 |    0.01 |   336.9141 |         - |         - |  164.07 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,075.0 μs | 153.42 μs | 101.48 μs |  3,134.7 μs |  7.97 |    0.26 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.58 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  3,822.2 μs | 178.68 μs | 118.18 μs |  3,877.0 μs |  1.00 |    0.04 |  3371.0938 |         - |         - | 1640.65 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 35,199.2 μs | 361.93 μs | 215.38 μs | 35,265.9 μs |  9.22 |    0.29 |  7266.6667 | 1066.6667 | 1066.6667 | 4254.89 KB |        2.59 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |    807.1 μs |   5.43 μs |   3.23 μs |    808.5 μs |  1.00 |    0.01 |   477.5391 |         - |         - |  234.38 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,455.7 μs |  30.09 μs |  19.90 μs |  3,446.9 μs |  4.28 |    0.03 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.81 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 |  8,439.7 μs |  26.80 μs |  15.95 μs |  8,436.3 μs |  1.00 |    0.00 |  4765.6250 |         - |         - | 2343.83 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 38,025.7 μs | 125.28 μs |  82.86 μs | 38,038.7 μs |  4.51 |    0.01 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        1.82 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  2,325.2 μs |  17.41 μs |  11.51 μs |  2,321.6 μs |  1.00 |    0.01 |  1351.5625 |         - |         - |  656.27 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,507.9 μs |  29.97 μs |  19.82 μs |  3,500.4 μs |  1.51 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.65 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 23,583.4 μs | 171.81 μs | 113.64 μs | 23,608.5 μs |  1.00 |    0.01 | 13562.5000 |         - |         - | 6562.66 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 38,738.0 μs | 236.96 μs | 156.74 μs | 38,758.7 μs |  1.64 |    0.01 |  7307.6923 | 1076.9231 | 1076.9231 |    4255 KB |        0.65 |
