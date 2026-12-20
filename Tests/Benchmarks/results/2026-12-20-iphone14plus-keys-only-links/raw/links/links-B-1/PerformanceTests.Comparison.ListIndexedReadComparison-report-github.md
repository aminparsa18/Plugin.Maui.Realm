```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                       | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|----------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: list indexer, read every column&#39;                         | 1000  |  2,136.2 μs |  11.22 μs |   6.68 μs |  2,135.0 μs |  1.00 |    0.00 |  1015.6250 |         - |         - |  492.21 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read every column&#39;                     | 1000  |  3,523.4 μs |  22.21 μs |  14.69 μs |  3,517.8 μs |  1.65 |    0.01 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        0.86 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read every column&#39;                         | 10000 | 21,558.2 μs | 121.31 μs |  72.19 μs | 21,545.1 μs |  1.00 |    0.00 | 10187.5000 |         - |         - | 4922.09 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read every column&#39;                     | 10000 | 40,396.4 μs | 191.60 μs | 126.73 μs | 40,407.3 μs |  1.87 |    0.01 |  7307.6923 | 1076.9231 | 1076.9231 | 4255.37 KB |        0.86 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, no reads&#39;                                  | 1000  |    426.0 μs |   2.30 μs |   1.52 μs |    426.5 μs |  1.00 |    0.00 |   337.8906 |         - |         - |  164.07 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, no reads&#39;                              | 1000  |  3,605.5 μs |  16.46 μs |  10.89 μs |  3,607.3 μs |  8.46 |    0.04 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        2.58 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, no reads&#39;                                  | 10000 |  4,225.4 μs |  17.54 μs |  10.44 μs |  4,222.7 μs |  1.00 |    0.00 |  3375.0000 |         - |         - | 1640.68 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, no reads&#39;                              | 10000 | 40,783.9 μs | 234.67 μs | 155.22 μs | 40,741.2 μs |  9.65 |    0.04 |  7307.6923 | 1076.9231 | 1076.9231 | 4255.37 KB |        2.59 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read one column&#39;                           | 1000  |    856.3 μs |   5.25 μs |   2.75 μs |    857.1 μs |  1.00 |    0.00 |   477.5391 |         - |         - |  234.38 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read one column&#39;                       | 1000  |  3,563.2 μs |  11.35 μs |   7.51 μs |  3,561.6 μs |  4.16 |    0.02 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        1.80 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read one column&#39;                           | 10000 |  8,564.1 μs |  36.41 μs |  24.08 μs |  8,561.8 μs |  1.00 |    0.00 |  4765.6250 |         - |         - | 2343.86 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read one column&#39;                       | 10000 | 40,773.4 μs | 140.84 μs |  93.16 μs | 40,778.1 μs |  4.76 |    0.02 |  7307.6923 | 1076.9231 | 1076.9231 | 4255.37 KB |        1.82 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer twice, read every column of the second&#39;     | 1000  |  2,638.6 μs |  11.03 μs |   7.29 μs |  2,637.3 μs |  1.00 |    0.00 |  1351.5625 |         - |         - |  656.28 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer twice, read every column of the second&#39; | 1000  |  3,632.4 μs |  87.46 μs |  57.85 μs |  3,610.4 μs |  1.38 |    0.02 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        0.64 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer twice, read every column of the second&#39;     | 10000 | 26,798.0 μs | 147.45 μs |  97.53 μs | 26,818.6 μs |  1.00 |    0.00 | 13531.2500 |         - |         - | 6562.71 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer twice, read every column of the second&#39; | 10000 | 41,541.7 μs | 108.14 μs |  56.56 μs | 41,559.1 μs |  1.55 |    0.01 |  7250.0000 | 1083.3333 | 1083.3333 | 4255.46 KB |        0.65 |
