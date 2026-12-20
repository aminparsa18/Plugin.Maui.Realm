```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  1,532.9 μs |  67.27 μs |  44.50 μs |  1,534.6 μs |  1.00 |    0.04 |  1027.3438 |         - |         - |  492.19 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,873.9 μs |  99.03 μs |  65.50 μs |  2,915.5 μs |  1.88 |    0.07 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.86 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 16,371.0 μs | 741.36 μs | 490.37 μs | 16,666.9 μs |  1.00 |    0.04 | 10171.8750 |         - |         - | 4921.96 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 33,279.1 μs | 758.63 μs | 501.79 μs | 33,313.0 μs |  2.03 |    0.07 |  7250.0000 | 1062.5000 | 1062.5000 | 4254.85 KB |        0.86 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    373.2 μs |  17.86 μs |  11.81 μs |    378.3 μs |  1.00 |    0.04 |   336.9141 |         - |         - |  164.07 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,057.3 μs | 129.88 μs |  85.91 μs |  3,103.5 μs |  8.20 |    0.33 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.58 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  3,776.3 μs | 133.76 μs |  88.48 μs |  3,773.9 μs |  1.00 |    0.03 |  3375.0000 |         - |         - | 1640.65 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 37,303.6 μs |  49.56 μs |  29.49 μs | 37,295.2 μs |  9.88 |    0.22 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        2.59 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |    834.1 μs |   4.54 μs |   3.01 μs |    835.0 μs |  1.00 |    0.00 |   477.5391 |         - |         - |  234.38 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,484.3 μs |   9.41 μs |   5.60 μs |  3,483.2 μs |  4.18 |    0.02 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.81 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 |  8,635.3 μs |  20.69 μs |  13.69 μs |  8,634.5 μs |  1.00 |    0.00 |  4765.6250 |         - |         - | 2343.83 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 38,508.0 μs | 245.56 μs | 162.42 μs | 38,515.1 μs |  4.46 |    0.02 |  7230.7692 | 1076.9231 | 1076.9231 |    4255 KB |        1.82 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  2,322.1 μs |   9.11 μs |   6.03 μs |  2,321.4 μs |  1.00 |    0.00 |  1355.4688 |         - |         - |  656.27 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,463.2 μs |  11.15 μs |   6.64 μs |  3,463.8 μs |  1.49 |    0.00 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.65 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 23,500.3 μs | 176.92 μs | 105.28 μs | 23,493.9 μs |  1.00 |    0.01 | 13562.5000 |         - |         - | 6562.66 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 38,462.6 μs | 233.47 μs | 154.43 μs | 38,482.8 μs |  1.64 |    0.01 |  7307.6923 | 1076.9231 | 1076.9231 |    4255 KB |        0.65 |
