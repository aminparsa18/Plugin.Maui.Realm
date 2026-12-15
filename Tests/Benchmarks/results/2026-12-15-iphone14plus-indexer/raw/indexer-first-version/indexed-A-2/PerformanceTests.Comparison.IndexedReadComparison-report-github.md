```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2,070.1 μs |  44.54 μs |  29.46 μs |  2,065.8 μs |  1.00 |    0.02 |  1007.8125 |   11.7188 |   11.7188 |  476.63 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,878.6 μs |   7.53 μs |   4.98 μs |  2,879.8 μs |  1.39 |    0.02 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.89 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 22,512.0 μs | 130.14 μs |  86.08 μs | 22,484.8 μs |  1.00 |    0.01 | 10000.0000 |   93.7500 |   93.7500 | 4766.28 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 32,966.9 μs | 693.75 μs | 458.87 μs | 32,931.9 μs |  1.46 |    0.02 |  7187.5000 | 1125.0000 | 1125.0000 | 4255.17 KB |        0.89 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    980.4 μs |  11.44 μs |   7.57 μs |    980.9 μs |  1.00 |    0.01 |   288.0859 |   14.6484 |   14.6484 |  148.52 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,028.0 μs | 149.34 μs |  98.78 μs |  2,961.0 μs |  3.09 |    0.10 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.85 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  9,982.0 μs | 161.08 μs | 106.55 μs |  9,976.5 μs |  1.00 |    0.01 |  2921.8750 |  109.3750 |  109.3750 | 1485.03 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 34,049.2 μs | 891.96 μs | 589.98 μs | 34,001.5 μs |  3.41 |    0.07 |  7266.6667 | 1133.3333 | 1133.3333 | 4255.24 KB |        2.87 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1,470.4 μs |  16.06 μs |  10.62 μs |  1,467.6 μs |  1.00 |    0.01 |   435.5469 |   13.6719 |   13.6719 |  218.83 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,291.8 μs |  30.11 μs |  15.75 μs |  3,300.0 μs |  2.24 |    0.02 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.94 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 14,865.7 μs | 139.25 μs |  82.87 μs | 14,876.1 μs |  1.00 |    0.01 |  4375.0000 |  109.3750 |  109.3750 | 2188.15 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 36,735.5 μs | 158.54 μs | 104.86 μs | 36,770.7 μs |  2.47 |    0.01 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        1.94 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3,467.3 μs |   8.87 μs |   5.28 μs |  3,466.6 μs |  1.00 |    0.00 |  1316.4063 |   27.3438 |   27.3438 |  625.16 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,369.8 μs |  42.78 μs |  25.46 μs |  3,377.3 μs |  0.97 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.68 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 35,097.3 μs | 123.97 μs |  82.00 μs | 35,113.7 μs |  1.00 |    0.00 | 13200.0000 |  200.0000 |  200.0000 | 6251.39 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 36,507.7 μs | 156.71 μs |  93.26 μs | 36,504.9 μs |  1.04 |    0.00 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        0.68 |
