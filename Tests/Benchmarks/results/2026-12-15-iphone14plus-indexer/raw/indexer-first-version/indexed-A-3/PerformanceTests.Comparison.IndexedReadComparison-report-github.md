```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error       | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|------------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2,062.0 μs |    46.16 μs |  30.53 μs |  2,067.3 μs |  1.00 |    0.02 |  1007.8125 |   11.7188 |   11.7188 |  476.62 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,785.2 μs |   108.60 μs |  71.83 μs |  2,755.3 μs |  1.35 |    0.04 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.89 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 22,529.5 μs |   246.01 μs | 162.72 μs | 22,528.3 μs |  1.00 |    0.01 | 10031.2500 |   93.7500 |   93.7500 | 4766.28 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 32,828.1 μs |   675.93 μs | 447.09 μs | 32,817.4 μs |  1.46 |    0.02 |  7312.5000 | 1125.0000 | 1125.0000 | 4255.17 KB |        0.89 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    992.2 μs |    13.28 μs |   7.90 μs |    993.0 μs |  1.00 |    0.01 |   289.0625 |   14.6484 |   14.6484 |  148.52 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,026.7 μs |   165.19 μs | 109.26 μs |  2,947.9 μs |  3.05 |    0.11 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.85 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 | 10,317.6 μs |   442.20 μs | 292.49 μs | 10,191.6 μs |  1.00 |    0.04 |  2921.8750 |  109.3750 |  109.3750 | 1485.03 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 34,222.2 μs | 1,151.13 μs | 761.40 μs | 34,264.7 μs |  3.32 |    0.11 |  7333.3333 | 1133.3333 | 1133.3333 | 4255.24 KB |        2.87 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1,463.5 μs |    14.15 μs |   9.36 μs |  1,460.3 μs |  1.00 |    0.01 |   435.5469 |   13.6719 |   13.6719 |  218.83 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,342.5 μs |    84.73 μs |  56.04 μs |  3,303.0 μs |  2.28 |    0.04 |   796.8750 |  199.2188 |  199.2188 |  423.99 KB |        1.94 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 14,982.7 μs |   130.54 μs |  86.35 μs | 14,951.1 μs |  1.00 |    0.01 |  4390.6250 |  109.3750 |  109.3750 | 2188.15 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 36,766.5 μs |   280.00 μs | 185.21 μs | 36,765.0 μs |  2.45 |    0.02 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        1.94 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3,495.9 μs |     9.99 μs |   6.61 μs |  3,494.9 μs |  1.00 |    0.00 |  1316.4063 |   27.3438 |   27.3438 |  625.16 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,385.2 μs |    16.26 μs |  10.76 μs |  3,384.2 μs |  0.97 |    0.00 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.68 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 35,578.2 μs |   133.21 μs |  88.11 μs | 35,540.8 μs |  1.00 |    0.00 | 13266.6667 |  200.0000 |  200.0000 | 6251.39 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 37,111.5 μs |   218.73 μs | 144.68 μs | 37,033.5 μs |  1.04 |    0.00 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        0.68 |
