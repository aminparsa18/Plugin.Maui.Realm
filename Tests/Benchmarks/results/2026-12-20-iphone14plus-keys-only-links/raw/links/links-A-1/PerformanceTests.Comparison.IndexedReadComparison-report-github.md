```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error       | StdDev      | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|------------:|------------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  1,537.3 μs |    65.71 μs |    43.47 μs |  1,546.7 μs |  1.00 |    0.04 |  1027.3438 |         - |         - |  492.19 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,865.1 μs |    99.33 μs |    65.70 μs |  2,876.4 μs |  1.87 |    0.07 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.86 |
|                                                                          |       |             |             |             |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 16,143.5 μs |   629.07 μs |   416.09 μs | 16,404.2 μs |  1.00 |    0.04 | 10187.5000 |         - |         - | 4922.04 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 32,608.9 μs |   477.29 μs |   284.03 μs | 32,506.1 μs |  2.02 |    0.05 |  7312.5000 | 1062.5000 | 1062.5000 | 4254.85 KB |        0.86 |
|                                                                          |       |             |             |             |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    365.6 μs |    10.36 μs |     6.85 μs |    368.1 μs |  1.00 |    0.03 |   337.4023 |         - |         - |  164.07 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,012.7 μs |    96.44 μs |    57.39 μs |  3,031.5 μs |  8.24 |    0.21 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.58 |
|                                                                          |       |             |             |             |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  3,699.4 μs |     7.62 μs |     3.99 μs |  3,699.1 μs |  1.00 |    0.00 |  3378.9063 |         - |         - | 1640.65 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 34,545.6 μs |   129.69 μs |    77.18 μs | 34,534.4 μs |  9.34 |    0.02 |  7266.6667 | 1066.6667 | 1066.6667 | 4254.89 KB |        2.59 |
|                                                                          |       |             |             |             |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |    809.5 μs |    11.25 μs |     7.44 μs |    813.5 μs |  1.00 |    0.01 |   477.5391 |         - |         - |  234.38 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,429.2 μs |   242.19 μs |   160.19 μs |  3,334.5 μs |  4.24 |    0.19 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.81 |
|                                                                          |       |             |             |             |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 10,512.5 μs | 3,541.38 μs | 2,342.40 μs | 10,059.6 μs |  1.05 |    0.31 |  4773.4375 |         - |         - | 2343.79 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 36,331.1 μs | 1,120.21 μs |   740.95 μs | 36,636.7 μs |  3.61 |    0.75 |  7266.6667 | 1066.6667 | 1066.6667 | 4254.89 KB |        1.82 |
|                                                                          |       |             |             |             |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  2,271.5 μs |    53.65 μs |    35.49 μs |  2,248.8 μs |  1.00 |    0.02 |  1355.4688 |         - |         - |  656.27 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,445.8 μs |    20.24 μs |    13.38 μs |  3,448.2 μs |  1.52 |    0.02 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.65 |
|                                                                          |       |             |             |             |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 23,083.5 μs |   143.14 μs |    94.68 μs | 23,081.0 μs |  1.00 |    0.01 | 13562.5000 |         - |         - | 6562.66 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 36,897.9 μs |   123.35 μs |    81.59 μs | 36,917.0 μs |  1.60 |    0.01 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        0.65 |
