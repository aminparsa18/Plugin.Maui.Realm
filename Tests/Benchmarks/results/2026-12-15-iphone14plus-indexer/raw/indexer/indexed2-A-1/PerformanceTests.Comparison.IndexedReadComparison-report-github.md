```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2,036.6 μs |  28.10 μs |  18.58 μs |  2,040.3 μs |  1.00 |    0.01 |  1007.8125 |   11.7188 |   11.7188 |  476.62 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,790.4 μs |  95.65 μs |  63.27 μs |  2,815.4 μs |  1.37 |    0.03 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.89 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 22,068.6 μs | 172.01 μs | 113.78 μs | 22,052.8 μs |  1.00 |    0.01 | 10031.2500 |   93.7500 |   93.7500 | 4766.28 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 32,051.9 μs | 449.45 μs | 297.29 μs | 32,058.7 μs |  1.45 |    0.01 |  7312.5000 | 1125.0000 | 1125.0000 | 4255.17 KB |        0.89 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    898.6 μs |   9.84 μs |   6.51 μs |    897.1 μs |  1.00 |    0.01 |   289.0625 |   14.6484 |   14.6484 |  148.52 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  2,966.0 μs | 110.65 μs |  73.19 μs |  3,002.6 μs |  3.30 |    0.08 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.85 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  9,216.9 μs |  74.22 μs |  44.17 μs |  9,217.2 μs |  1.00 |    0.01 |  2921.8750 |  109.3750 |  109.3750 | 1485.03 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 32,974.0 μs | 576.91 μs | 381.59 μs | 32,852.7 μs |  3.58 |    0.04 |  7250.0000 | 1125.0000 | 1125.0000 | 4255.17 KB |        2.87 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1,259.5 μs |   4.52 μs |   2.36 μs |  1,259.5 μs |  1.00 |    0.00 |   435.5469 |   13.6719 |   13.6719 |  218.83 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,250.8 μs | 122.05 μs |  80.73 μs |  3,285.6 μs |  2.58 |    0.06 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.94 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 14,707.7 μs | 201.90 μs | 133.54 μs | 14,758.5 μs |  1.00 |    0.01 |  4390.6250 |  109.3750 |  109.3750 | 2188.15 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 35,492.2 μs | 780.37 μs | 516.17 μs | 35,791.6 μs |  2.41 |    0.04 |  7333.3333 | 1133.3333 | 1133.3333 | 4255.24 KB |        1.94 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3,376.3 μs |  18.75 μs |  12.40 μs |  3,374.5 μs |  1.00 |    0.00 |  1320.3125 |   27.3438 |   27.3438 |  625.16 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,245.5 μs |  37.82 μs |  25.01 μs |  3,249.7 μs |  0.96 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.68 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 34,183.2 μs | 175.72 μs | 116.23 μs | 34,149.3 μs |  1.00 |    0.00 | 13266.6667 |  200.0000 |  200.0000 | 6251.39 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 35,330.6 μs | 296.02 μs | 195.80 μs | 35,354.3 μs |  1.03 |    0.01 |  7266.6667 | 1133.3333 | 1133.3333 | 4255.24 KB |        0.68 |
