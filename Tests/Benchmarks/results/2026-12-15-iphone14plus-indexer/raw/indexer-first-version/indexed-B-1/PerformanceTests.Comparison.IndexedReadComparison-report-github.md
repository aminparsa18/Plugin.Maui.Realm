```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2.052 ms | 0.0673 ms | 0.0445 ms |  2.053 ms |  1.00 |    0.03 |  1007.8125 |   11.7188 |   11.7188 |  476.62 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2.864 ms | 0.1300 ms | 0.0860 ms |  2.859 ms |  1.40 |    0.05 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.89 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 21.486 ms | 0.1513 ms | 0.1000 ms | 21.499 ms |  1.00 |    0.01 | 10000.0000 |   93.7500 |   93.7500 | 4766.28 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 33.173 ms | 1.0032 ms | 0.6636 ms | 33.060 ms |  1.54 |    0.03 |  7333.3333 | 1133.3333 | 1133.3333 | 4255.24 KB |        0.89 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |  1.035 ms | 0.0110 ms | 0.0073 ms |  1.033 ms |  1.00 |    0.01 |   287.1094 |   15.6250 |   15.6250 |  148.53 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3.010 ms | 0.1627 ms | 0.1076 ms |  2.939 ms |  2.91 |    0.10 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.85 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 | 10.699 ms | 0.3854 ms | 0.2293 ms | 10.642 ms |  1.00 |    0.03 |  2906.2500 |  125.0000 |  125.0000 | 1485.11 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 33.646 ms | 1.2472 ms | 0.8249 ms | 33.111 ms |  3.15 |    0.10 |  7200.0000 | 1066.6667 | 1066.6667 | 4254.89 KB |        2.87 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1.467 ms | 0.0489 ms | 0.0291 ms |  1.471 ms |  1.00 |    0.03 |   431.6406 |   17.5781 |   17.5781 |  218.85 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3.324 ms | 0.0685 ms | 0.0407 ms |  3.301 ms |  2.27 |    0.05 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.94 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 14.882 ms | 0.2163 ms | 0.1287 ms | 14.840 ms |  1.00 |    0.01 |  4359.3750 |  125.0000 |  125.0000 | 2188.23 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 36.372 ms | 0.2298 ms | 0.1520 ms | 36.386 ms |  2.44 |    0.02 |  7214.2857 | 1071.4286 | 1071.4286 | 4254.94 KB |        1.94 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3.341 ms | 0.0263 ms | 0.0174 ms |  3.335 ms |  1.00 |    0.01 |  1312.5000 |   31.2500 |   31.2500 |  625.18 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3.263 ms | 0.0305 ms | 0.0181 ms |  3.268 ms |  0.98 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.68 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 33.820 ms | 0.2567 ms | 0.1698 ms | 33.808 ms |  1.00 |    0.01 | 13250.0000 |  187.5000 |  187.5000 |  6251.3 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 36.232 ms | 0.1823 ms | 0.1206 ms | 36.241 ms |  1.07 |    0.01 |  7214.2857 | 1071.4286 | 1071.4286 | 4254.94 KB |        0.68 |
