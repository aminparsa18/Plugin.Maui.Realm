```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error       | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|------------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2,067.4 μs |    41.97 μs |  27.76 μs |  2,068.9 μs |  1.00 |    0.02 |  1007.8125 |   11.7188 |   11.7188 |  476.62 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,773.6 μs |    83.89 μs |  55.49 μs |  2,765.5 μs |  1.34 |    0.03 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.89 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 22,700.4 μs |   232.98 μs | 154.10 μs | 22,710.1 μs |  1.00 |    0.01 | 10031.2500 |   93.7500 |   93.7500 | 4766.28 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 32,863.4 μs |   511.82 μs | 338.54 μs | 32,726.5 μs |  1.45 |    0.02 |  7375.0000 | 1125.0000 | 1125.0000 | 4255.17 KB |        0.89 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    985.6 μs |    15.42 μs |  10.20 μs |    982.8 μs |  1.00 |    0.01 |   288.0859 |   15.6250 |   15.6250 |  148.52 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,001.9 μs |   130.37 μs |  86.23 μs |  2,957.4 μs |  3.05 |    0.09 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.85 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 | 10,641.3 μs |   431.95 μs | 285.71 μs | 10,669.9 μs |  1.00 |    0.04 |  2921.8750 |  109.3750 |  109.3750 | 1485.03 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 34,176.3 μs | 1,059.83 μs | 701.01 μs | 34,581.1 μs |  3.21 |    0.10 |  7266.6667 | 1133.3333 | 1133.3333 | 4255.24 KB |        2.87 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1,441.6 μs |     9.53 μs |   6.31 μs |  1,440.5 μs |  1.00 |    0.01 |   435.5469 |   13.6719 |   13.6719 |  218.83 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,381.9 μs |    73.82 μs |  48.83 μs |  3,405.3 μs |  2.35 |    0.03 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.94 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 15,006.5 μs |   100.64 μs |  59.89 μs | 15,003.7 μs |  1.00 |    0.01 |  4375.0000 |  109.3750 |  109.3750 | 2188.15 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 36,832.5 μs |   196.35 μs | 129.87 μs | 36,899.4 μs |  2.45 |    0.01 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        1.94 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3,526.2 μs |    15.54 μs |  10.28 μs |  3,522.4 μs |  1.00 |    0.00 |  1316.4063 |   27.3438 |   27.3438 |  625.16 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,386.6 μs |    31.21 μs |  20.64 μs |  3,381.5 μs |  0.96 |    0.01 |   796.8750 |  199.2188 |  199.2188 |  423.99 KB |        0.68 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 35,986.8 μs |   455.48 μs | 301.27 μs | 36,072.4 μs |  1.00 |    0.01 | 13214.2857 |  214.2857 |  214.2857 | 6251.49 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 37,091.6 μs |   208.11 μs | 137.65 μs | 37,095.3 μs |  1.03 |    0.01 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        0.68 |
