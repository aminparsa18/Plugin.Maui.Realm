```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2.032 ms | 0.0586 ms | 0.0388 ms |  2.030 ms |  1.00 |    0.03 |  1007.8125 |   11.7188 |   11.7188 |  476.63 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2.864 ms | 0.1203 ms | 0.0796 ms |  2.862 ms |  1.41 |    0.05 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.89 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 21.503 ms | 0.2676 ms | 0.1770 ms | 21.521 ms |  1.00 |    0.01 | 10000.0000 |   93.7500 |   93.7500 | 4766.28 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 33.127 ms | 0.7355 ms | 0.4865 ms | 33.139 ms |  1.54 |    0.02 |  7312.5000 | 1125.0000 | 1125.0000 | 4255.17 KB |        0.89 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |  1.031 ms | 0.0088 ms | 0.0058 ms |  1.032 ms |  1.00 |    0.01 |   287.1094 |   15.6250 |   15.6250 |  148.53 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3.034 ms | 0.1483 ms | 0.0981 ms |  3.038 ms |  2.94 |    0.09 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.85 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 | 10.939 ms | 0.4914 ms | 0.3251 ms | 10.808 ms |  1.00 |    0.04 |  2921.8750 |  109.3750 |  109.3750 | 1485.03 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 34.087 ms | 0.9171 ms | 0.6066 ms | 34.292 ms |  3.12 |    0.10 |  7333.3333 | 1133.3333 | 1133.3333 | 4255.24 KB |        2.87 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1.476 ms | 0.0471 ms | 0.0312 ms |  1.459 ms |  1.00 |    0.03 |   431.6406 |   17.5781 |   17.5781 |  218.85 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3.323 ms | 0.0882 ms | 0.0583 ms |  3.281 ms |  2.25 |    0.06 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.94 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 14.707 ms | 0.1456 ms | 0.0963 ms | 14.724 ms |  1.00 |    0.01 |  4359.3750 |  140.6250 |  140.6250 | 2188.23 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 36.873 ms | 0.2482 ms | 0.1642 ms | 36.884 ms |  2.51 |    0.02 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        1.94 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3.367 ms | 0.0189 ms | 0.0125 ms |  3.366 ms |  1.00 |    0.01 |  1316.4063 |   31.2500 |   31.2500 |  625.18 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3.350 ms | 0.0094 ms | 0.0062 ms |  3.350 ms |  0.99 |    0.00 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.68 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 33.610 ms | 0.1414 ms | 0.0935 ms | 33.625 ms |  1.00 |    0.00 | 13266.6667 |  200.0000 |  200.0000 | 6251.39 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 36.827 ms | 0.1869 ms | 0.1236 ms | 36.769 ms |  1.10 |    0.00 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        0.68 |
