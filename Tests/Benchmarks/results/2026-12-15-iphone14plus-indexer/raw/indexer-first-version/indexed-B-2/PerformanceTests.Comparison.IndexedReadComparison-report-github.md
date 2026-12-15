```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2.020 ms | 0.0514 ms | 0.0340 ms |  2.022 ms |  1.00 |    0.02 |  1007.8125 |   11.7188 |   11.7188 |  476.62 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2.843 ms | 0.1087 ms | 0.0719 ms |  2.842 ms |  1.41 |    0.04 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.89 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 21.403 ms | 0.1976 ms | 0.1307 ms | 21.437 ms |  1.00 |    0.01 | 10000.0000 |   93.7500 |   93.7500 | 4766.28 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 33.183 ms | 0.9336 ms | 0.6175 ms | 33.226 ms |  1.55 |    0.03 |  7200.0000 | 1066.6667 | 1066.6667 | 4254.89 KB |        0.89 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |  1.027 ms | 0.0104 ms | 0.0055 ms |  1.030 ms |  1.00 |    0.01 |   287.1094 |   15.6250 |   15.6250 |  148.53 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3.015 ms | 0.1586 ms | 0.1049 ms |  3.006 ms |  2.94 |    0.10 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.85 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 | 10.865 ms | 0.3149 ms | 0.2083 ms | 10.770 ms |  1.00 |    0.03 |  2921.8750 |  109.3750 |  109.3750 | 1485.03 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 33.839 ms | 0.6900 ms | 0.4564 ms | 33.996 ms |  3.12 |    0.07 |  7312.5000 | 1125.0000 | 1125.0000 | 4255.17 KB |        2.87 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1.485 ms | 0.0305 ms | 0.0182 ms |  1.478 ms |  1.00 |    0.02 |   431.6406 |   17.5781 |   17.5781 |  218.85 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3.360 ms | 0.0852 ms | 0.0564 ms |  3.393 ms |  2.26 |    0.04 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.94 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 14.483 ms | 0.0688 ms | 0.0455 ms | 14.485 ms |  1.00 |    0.00 |  4359.3750 |  125.0000 |  125.0000 | 2188.23 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 36.548 ms | 0.1070 ms | 0.0559 ms | 36.553 ms |  2.52 |    0.01 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        1.94 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3.348 ms | 0.0175 ms | 0.0116 ms |  3.342 ms |  1.00 |    0.00 |  1316.4063 |   31.2500 |   31.2500 |  625.18 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3.343 ms | 0.0245 ms | 0.0162 ms |  3.342 ms |  1.00 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.68 |
|                                                                          |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 33.414 ms | 0.1261 ms | 0.0834 ms | 33.421 ms |  1.00 |    0.00 | 13266.6667 |  200.0000 |  200.0000 | 6251.39 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 36.349 ms | 0.1214 ms | 0.0803 ms | 36.313 ms |  1.09 |    0.00 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        0.68 |
