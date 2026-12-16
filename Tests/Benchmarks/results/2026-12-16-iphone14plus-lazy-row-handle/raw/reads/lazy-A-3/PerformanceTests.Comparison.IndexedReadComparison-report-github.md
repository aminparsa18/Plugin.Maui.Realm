```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2.543 ms | 0.0108 ms | 0.0071 ms |  2.542 ms |  1.00 |    0.00 |   996.0938 |   11.7188 |   11.7188 |  476.67 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  3.394 ms | 0.0089 ms | 0.0059 ms |  3.394 ms |  1.33 |    0.00 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        0.89 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 25.593 ms | 0.0481 ms | 0.0318 ms | 25.603 ms |  1.00 |    0.00 | 10000.0000 |   93.7500 |   93.7500 | 4766.48 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 37.040 ms | 0.1710 ms | 0.1018 ms | 37.048 ms |  1.45 |    0.00 |  7857.1429 | 1000.0000 | 1000.0000 | 4256.33 KB |        0.89 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |  1.102 ms | 0.0291 ms | 0.0193 ms |  1.103 ms |  1.00 |    0.02 |   287.1094 |   15.6250 |   15.6250 |  148.56 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3.435 ms | 0.0419 ms | 0.0277 ms |  3.443 ms |  3.12 |    0.06 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        2.86 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 | 11.145 ms | 0.1588 ms | 0.1050 ms | 11.141 ms |  1.00 |    0.01 |  2921.8750 |  109.3750 |  109.3750 | 1485.23 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 37.516 ms | 0.1650 ms | 0.1091 ms | 37.568 ms |  3.37 |    0.03 |  7214.2857 | 1071.4286 | 1071.4286 | 4256.81 KB |        2.87 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1.548 ms | 0.0217 ms | 0.0144 ms |  1.548 ms |  1.00 |    0.01 |   433.5938 |   15.6250 |   15.6250 |  218.87 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3.471 ms | 0.0310 ms | 0.0205 ms |  3.477 ms |  2.24 |    0.02 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        1.94 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 15.454 ms | 0.2047 ms | 0.1354 ms | 15.482 ms |  1.00 |    0.01 |  4406.2500 |   93.7500 |   93.7500 | 2188.25 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 37.651 ms | 0.0441 ms | 0.0263 ms | 37.654 ms |  2.44 |    0.02 |  7357.1429 | 1071.4286 | 1071.4286 | 4256.81 KB |        1.95 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3.302 ms | 0.0093 ms | 0.0061 ms |  3.299 ms |  1.00 |    0.00 |  1312.5000 |   27.3438 |   27.3438 |  625.22 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3.491 ms | 0.0483 ms | 0.0319 ms |  3.498 ms |  1.06 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        0.68 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 34.133 ms | 0.2052 ms | 0.1357 ms | 34.119 ms |  1.00 |    0.01 | 13266.6667 |  200.0000 |  200.0000 | 6251.83 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 38.142 ms | 0.0890 ms | 0.0589 ms | 38.145 ms |  1.12 |    0.00 |  7214.2857 | 1071.4286 | 1071.4286 | 4256.81 KB |        0.68 |
