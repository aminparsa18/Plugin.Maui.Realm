```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error       | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|------------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  1,542.1 μs |    36.56 μs |  24.18 μs |  1,543.0 μs |  1.00 |    0.02 |  1025.3906 |         - |         - |   492.2 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,887.0 μs |    97.18 μs |  64.28 μs |  2,914.2 μs |  1.87 |    0.05 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.86 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 16,073.1 μs |   678.09 μs | 448.52 μs | 16,334.1 μs |  1.00 |    0.04 | 10125.0000 |         - |         - | 4922.04 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 32,921.5 μs |   699.97 μs | 462.98 μs | 32,785.9 μs |  2.05 |    0.06 |  7250.0000 | 1062.5000 | 1062.5000 | 4254.85 KB |        0.86 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    372.5 μs |    14.57 μs |   9.64 μs |    377.0 μs |  1.00 |    0.04 |   337.4023 |         - |         - |  164.07 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,016.7 μs |   116.09 μs |  76.79 μs |  3,003.9 μs |  8.10 |    0.28 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.58 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  3,802.9 μs |   136.42 μs |  81.18 μs |  3,824.4 μs |  1.00 |    0.03 |  3371.0938 |         - |         - | 1640.65 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 35,349.1 μs | 1,033.86 μs | 683.83 μs | 34,959.8 μs |  9.30 |    0.26 |  7266.6667 | 1066.6667 | 1066.6667 | 4254.89 KB |        2.59 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |    813.0 μs |     3.80 μs |   1.99 μs |    813.7 μs |  1.00 |    0.00 |   476.5625 |         - |         - |  234.38 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,447.8 μs |    16.20 μs |  10.72 μs |  3,448.2 μs |  4.24 |    0.02 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.81 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 |  8,520.9 μs |    23.65 μs |  15.65 μs |  8,519.8 μs |  1.00 |    0.00 |  4765.6250 |         - |         - | 2343.83 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 37,846.1 μs |   208.13 μs | 137.67 μs | 37,866.8 μs |  4.44 |    0.02 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        1.82 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  2,317.8 μs |    13.30 μs |   7.92 μs |  2,320.9 μs |  1.00 |    0.00 |  1351.5625 |         - |         - |  656.27 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,472.3 μs |    12.87 μs |   7.66 μs |  3,470.8 μs |  1.50 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.65 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 23,630.9 μs |   178.82 μs | 118.28 μs | 23,645.5 μs |  1.00 |    0.01 | 13531.2500 |         - |         - | 6562.66 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 38,663.1 μs |   199.73 μs | 132.11 μs | 38,675.4 μs |  1.64 |    0.01 |  7307.6923 | 1076.9231 | 1076.9231 |    4255 KB |        0.65 |
