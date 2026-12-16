```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2.542 ms | 0.0057 ms | 0.0038 ms |  2.541 ms |  1.00 |    0.00 |  1000.0000 |   11.7188 |   11.7188 |  476.67 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  3.397 ms | 0.0170 ms | 0.0113 ms |  3.398 ms |  1.34 |    0.00 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        0.89 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 25.604 ms | 0.0784 ms | 0.0518 ms | 25.602 ms |  1.00 |    0.00 | 10031.2500 |   93.7500 |   93.7500 | 4766.48 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 36.918 ms | 0.0920 ms | 0.0547 ms | 36.924 ms |  1.44 |    0.00 |  7214.2857 | 1071.4286 | 1071.4286 | 4256.81 KB |        0.89 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |  1.093 ms | 0.0232 ms | 0.0138 ms |  1.092 ms |  1.00 |    0.02 |   287.1094 |   15.6250 |   15.6250 |   148.5 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3.368 ms | 0.0800 ms | 0.0529 ms |  3.353 ms |  3.08 |    0.06 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        2.86 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 | 10.995 ms | 0.1173 ms | 0.0776 ms | 10.990 ms |  1.00 |    0.01 |  2921.8750 |  109.3750 |  109.3750 | 1485.23 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 37.173 ms | 0.3993 ms | 0.2641 ms | 37.133 ms |  3.38 |    0.03 |  7285.7143 | 1071.4286 | 1071.4286 | 4256.81 KB |        2.87 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1.522 ms | 0.0329 ms | 0.0217 ms |  1.518 ms |  1.00 |    0.02 |   431.6406 |   17.5781 |   17.5781 |  218.88 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3.436 ms | 0.0836 ms | 0.0553 ms |  3.457 ms |  2.26 |    0.05 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        1.94 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 15.263 ms | 0.1867 ms | 0.1235 ms | 15.291 ms |  1.00 |    0.01 |  4390.6250 |  109.3750 |  109.3750 | 2188.36 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 37.536 ms | 0.2519 ms | 0.1499 ms | 37.578 ms |  2.46 |    0.02 |  7357.1429 | 1071.4286 | 1071.4286 | 4256.81 KB |        1.95 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3.316 ms | 0.0413 ms | 0.0273 ms |  3.317 ms |  1.00 |    0.01 |  1316.4063 |   27.3438 |   27.3438 |  625.21 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3.453 ms | 0.0415 ms | 0.0275 ms |  3.451 ms |  1.04 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        0.68 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 33.860 ms | 0.2536 ms | 0.1677 ms | 33.885 ms |  1.00 |    0.01 | 13266.6667 |  200.0000 |  200.0000 | 6251.83 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 37.545 ms | 0.0618 ms | 0.0368 ms | 37.553 ms |  1.11 |    0.01 |  7285.7143 | 1071.4286 | 1071.4286 | 4256.81 KB |        0.68 |
