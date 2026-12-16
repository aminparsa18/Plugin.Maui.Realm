```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2.516 ms | 0.0113 ms | 0.0067 ms |  2.516 ms |  1.00 |    0.00 |   996.0938 |   11.7188 |   11.7188 |  476.67 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  3.313 ms | 0.0319 ms | 0.0211 ms |  3.309 ms |  1.32 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        0.89 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 25.228 ms | 0.1820 ms | 0.1204 ms | 25.204 ms |  1.00 |    0.01 | 10000.0000 |   93.7500 |   93.7500 | 4766.48 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 36.323 ms | 0.2519 ms | 0.1666 ms | 36.257 ms |  1.44 |    0.01 |  7400.0000 | 1066.6667 | 1066.6667 | 4256.75 KB |        0.89 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |  1.072 ms | 0.0248 ms | 0.0164 ms |  1.066 ms |  1.00 |    0.02 |   287.1094 |   15.6250 |   15.6250 |  148.56 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3.319 ms | 0.0436 ms | 0.0288 ms |  3.325 ms |  3.10 |    0.05 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        2.86 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 | 10.994 ms | 0.1981 ms | 0.1310 ms | 10.992 ms |  1.00 |    0.02 |  2921.8750 |  109.3750 |  109.3750 | 1485.23 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 36.256 ms | 0.1181 ms | 0.0781 ms | 36.265 ms |  3.30 |    0.04 |  7333.3333 | 1066.6667 | 1066.6667 | 4256.75 KB |        2.87 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1.492 ms | 0.0251 ms | 0.0166 ms |  1.493 ms |  1.00 |    0.02 |   433.5938 |   15.6250 |   15.6250 |  218.87 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3.380 ms | 0.1087 ms | 0.0719 ms |  3.342 ms |  2.27 |    0.05 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        1.94 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 14.850 ms | 0.2055 ms | 0.1359 ms | 14.813 ms |  1.00 |    0.01 |  4390.6250 |  109.3750 |  109.3750 | 2188.36 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 36.539 ms | 0.2425 ms | 0.1443 ms | 36.530 ms |  2.46 |    0.02 |  7333.3333 | 1066.6667 | 1066.6667 | 4256.75 KB |        1.95 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3.253 ms | 0.0138 ms | 0.0091 ms |  3.252 ms |  1.00 |    0.00 |  1320.3125 |   27.3438 |   27.3438 |  625.21 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3.386 ms | 0.0556 ms | 0.0368 ms |  3.368 ms |  1.04 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  424.33 KB |        0.68 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 32.756 ms | 0.1212 ms | 0.0802 ms | 32.747 ms |  1.00 |    0.00 | 13250.0000 |  187.5000 |  187.5000 | 6251.71 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 36.787 ms | 0.2638 ms | 0.1745 ms | 36.752 ms |  1.12 |    0.01 |  7285.7143 | 1071.4286 | 1071.4286 | 4256.81 KB |        0.68 |
