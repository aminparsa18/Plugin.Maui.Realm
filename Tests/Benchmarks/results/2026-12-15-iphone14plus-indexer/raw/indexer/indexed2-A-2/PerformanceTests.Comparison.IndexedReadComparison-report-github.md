```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2,067.1 μs |  44.31 μs |  29.31 μs |  2,065.7 μs |  1.00 |    0.02 |  1007.8125 |   11.7188 |   11.7188 |  476.62 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,858.7 μs | 100.08 μs |  66.20 μs |  2,888.0 μs |  1.38 |    0.04 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.89 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 22,606.7 μs | 228.21 μs | 150.95 μs | 22,613.7 μs |  1.00 |    0.01 | 10031.2500 |   93.7500 |   93.7500 | 4766.28 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 32,931.7 μs | 766.57 μs | 507.04 μs | 32,841.7 μs |  1.46 |    0.02 |  7312.5000 | 1125.0000 | 1125.0000 | 4255.17 KB |        0.89 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    949.4 μs |  14.15 μs |   9.36 μs |    952.2 μs |  1.00 |    0.01 |   290.0391 |   14.6484 |   14.6484 |  148.52 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,046.0 μs | 145.63 μs |  96.33 μs |  3,043.2 μs |  3.21 |    0.10 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.85 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  9,532.7 μs | 133.90 μs |  88.56 μs |  9,514.8 μs |  1.00 |    0.01 |  2921.8750 |  109.3750 |  109.3750 | 1485.03 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 34,083.3 μs | 958.77 μs | 634.16 μs | 34,274.3 μs |  3.58 |    0.07 |  7266.6667 | 1133.3333 | 1133.3333 | 4255.24 KB |        2.87 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1,483.1 μs |  24.73 μs |  16.36 μs |  1,488.7 μs |  1.00 |    0.01 |   433.5938 |   15.6250 |   15.6250 |  218.84 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,338.2 μs |  60.74 μs |  40.18 μs |  3,324.6 μs |  2.25 |    0.04 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.94 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 15,127.1 μs | 153.66 μs | 101.64 μs | 15,136.5 μs |  1.00 |    0.01 |  4359.3750 |  125.0000 |  125.0000 | 2188.23 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 36,546.7 μs | 189.44 μs | 125.30 μs | 36,563.5 μs |  2.42 |    0.02 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        1.94 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3,472.3 μs |   4.77 μs |   2.50 μs |  3,473.1 μs |  1.00 |    0.00 |  1316.4063 |   27.3438 |   27.3438 |  625.16 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,373.4 μs |   8.02 μs |   5.30 μs |  3,373.1 μs |  0.97 |    0.00 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.68 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 35,062.9 μs | 115.30 μs |  68.61 μs | 35,055.7 μs |  1.00 |    0.00 | 13200.0000 |  200.0000 |  200.0000 | 6251.39 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 36,573.9 μs | 120.88 μs |  79.95 μs | 36,550.7 μs |  1.04 |    0.00 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        0.68 |
