```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error       | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|------------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2,049.0 μs |    46.65 μs |  30.86 μs |  2,049.6 μs |  1.00 |    0.02 |  1003.9063 |   11.7188 |   11.7188 |  476.62 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,801.3 μs |    18.78 μs |   9.82 μs |  2,801.8 μs |  1.37 |    0.02 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.89 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 21,714.3 μs |   204.22 μs | 135.08 μs | 21,684.7 μs |  1.00 |    0.01 | 10000.0000 |   93.7500 |   93.7500 | 4766.28 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 33,283.5 μs |   947.85 μs | 626.95 μs | 32,881.3 μs |  1.53 |    0.03 |  7266.6667 | 1133.3333 | 1133.3333 | 4255.24 KB |        0.89 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    910.2 μs |     5.45 μs |   3.60 μs |    909.3 μs |  1.00 |    0.01 |   287.1094 |   16.6016 |   16.6016 |  148.53 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,088.2 μs |   170.09 μs | 112.50 μs |  3,158.1 μs |  3.39 |    0.12 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.85 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  9,226.6 μs |   150.55 μs |  89.59 μs |  9,221.7 μs |  1.00 |    0.01 |  2906.2500 |  125.0000 |  125.0000 | 1485.11 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 34,411.6 μs | 1,060.06 μs | 701.16 μs | 34,393.1 μs |  3.73 |    0.08 |  7266.6667 | 1133.3333 | 1133.3333 | 4255.24 KB |        2.87 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1,495.4 μs |    25.62 μs |  16.95 μs |  1,491.7 μs |  1.00 |    0.02 |   433.5938 |   15.6250 |   15.6250 |  218.84 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,382.6 μs |    66.23 μs |  43.80 μs |  3,399.1 μs |  2.26 |    0.04 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.94 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 14,920.5 μs |   149.01 μs |  88.67 μs | 14,927.5 μs |  1.00 |    0.01 |  4359.3750 |  125.0000 |  125.0000 | 2188.23 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 36,972.0 μs |   335.76 μs | 222.09 μs | 36,955.0 μs |  2.48 |    0.02 |  7214.2857 | 1071.4286 | 1071.4286 | 4254.94 KB |        1.94 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3,250.7 μs |    11.95 μs |   7.11 μs |  3,248.1 μs |  1.00 |    0.00 |  1316.4063 |   27.3438 |   27.3438 |  625.16 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,384.9 μs |    19.63 μs |  12.98 μs |  3,383.1 μs |  1.04 |    0.00 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.68 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 32,812.5 μs |   156.50 μs |  93.13 μs | 32,869.8 μs |  1.00 |    0.00 | 13187.5000 |  187.5000 |  187.5000 |  6251.3 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 37,036.4 μs |   120.52 μs |  79.72 μs | 37,034.4 μs |  1.13 |    0.00 |  7357.1429 | 1142.8571 | 1142.8571 | 4255.31 KB |        0.68 |
