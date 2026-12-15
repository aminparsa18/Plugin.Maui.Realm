```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2,050.9 μs |  66.96 μs |  44.29 μs |  2,044.2 μs |  1.00 |    0.03 |  1009.7656 |   11.7188 |   11.7188 |  476.62 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,857.5 μs | 107.67 μs |  71.21 μs |  2,848.8 μs |  1.39 |    0.04 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.89 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 21,591.8 μs | 266.31 μs | 176.15 μs | 21,594.0 μs |  1.00 |    0.01 | 10031.2500 |   93.7500 |   93.7500 | 4766.28 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 33,166.0 μs | 536.48 μs | 354.85 μs | 33,088.8 μs |  1.54 |    0.02 |  7250.0000 | 1125.0000 | 1125.0000 | 4255.17 KB |        0.89 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    938.0 μs |   8.41 μs |   5.56 μs |    938.8 μs |  1.00 |    0.01 |   287.1094 |   16.6016 |   16.6016 |  148.53 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,075.3 μs | 167.54 μs | 110.82 μs |  3,079.3 μs |  3.28 |    0.11 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.85 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  9,544.9 μs | 176.14 μs | 104.82 μs |  9,526.4 μs |  1.00 |    0.01 |  2906.2500 |  125.0000 |  125.0000 | 1485.11 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 34,747.4 μs | 834.48 μs | 551.96 μs | 34,943.3 μs |  3.64 |    0.07 |  7333.3333 | 1133.3333 | 1133.3333 | 4255.24 KB |        2.87 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1,473.7 μs |  19.22 μs |  12.71 μs |  1,469.5 μs |  1.00 |    0.01 |   435.5469 |   13.6719 |   13.6719 |  218.83 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,369.0 μs | 100.46 μs |  66.45 μs |  3,410.5 μs |  2.29 |    0.05 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.94 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 15,029.0 μs | 109.39 μs |  72.36 μs | 15,017.1 μs |  1.00 |    0.01 |  4390.6250 |  109.3750 |  109.3750 | 2188.15 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 37,050.7 μs | 162.87 μs | 107.73 μs | 37,053.8 μs |  2.47 |    0.01 |  7357.1429 | 1142.8571 | 1142.8571 | 4255.31 KB |        1.94 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3,254.9 μs |  16.75 μs |  11.08 μs |  3,250.8 μs |  1.00 |    0.00 |  1316.4063 |   27.3438 |   27.3438 |  625.16 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,400.7 μs |  14.68 μs |   8.74 μs |  3,401.2 μs |  1.04 |    0.00 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.68 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 32,964.7 μs | 109.38 μs |  72.35 μs | 32,969.8 μs |  1.00 |    0.00 | 13250.0000 |  187.5000 |  187.5000 |  6251.3 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 36,885.5 μs | 107.35 μs |  63.88 μs | 36,889.8 μs |  1.12 |    0.00 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        0.68 |
