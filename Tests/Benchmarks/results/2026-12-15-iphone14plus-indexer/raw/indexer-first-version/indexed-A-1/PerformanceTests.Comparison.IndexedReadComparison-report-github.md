```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2,028.1 μs |  32.96 μs |  21.80 μs |  2,027.7 μs |  1.00 |    0.01 |  1011.7188 |   11.7188 |   11.7188 |  476.62 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,699.7 μs |  97.37 μs |  64.40 μs |  2,676.1 μs |  1.33 |    0.03 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.89 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 22,171.8 μs | 284.50 μs | 188.18 μs | 22,223.5 μs |  1.00 |    0.01 | 10031.2500 |   93.7500 |   93.7500 | 4766.28 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 31,893.9 μs | 523.55 μs | 346.30 μs | 31,771.5 μs |  1.44 |    0.02 |  7312.5000 | 1125.0000 | 1125.0000 | 4255.17 KB |        0.89 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    923.8 μs |   9.54 μs |   6.31 μs |    923.3 μs |  1.00 |    0.01 |   290.0391 |   14.6484 |   14.6484 |  148.52 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  2,923.8 μs | 130.58 μs |  86.37 μs |  2,979.1 μs |  3.17 |    0.09 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.85 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  9,321.3 μs |  64.40 μs |  42.60 μs |  9,311.8 μs |  1.00 |    0.01 |  2921.8750 |  109.3750 |  109.3750 | 1485.03 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 33,034.8 μs | 639.67 μs | 423.10 μs | 32,963.7 μs |  3.54 |    0.05 |  7375.0000 | 1125.0000 | 1125.0000 | 4255.17 KB |        2.87 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1,337.9 μs |  22.32 μs |  14.76 μs |  1,340.5 μs |  1.00 |    0.02 |   433.5938 |   15.6250 |   15.6250 |  218.84 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,055.2 μs |  23.90 μs |  15.81 μs |  3,062.1 μs |  2.28 |    0.03 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.94 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 14,348.8 μs | 148.04 μs |  97.92 μs | 14,309.0 μs |  1.00 |    0.01 |  4375.0000 |  125.0000 |  125.0000 | 2188.23 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 34,800.0 μs | 179.33 μs | 118.62 μs | 34,829.1 μs |  2.43 |    0.02 |  7400.0000 | 1133.3333 | 1133.3333 | 4255.24 KB |        1.94 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3,376.4 μs |  23.13 μs |  13.76 μs |  3,373.9 μs |  1.00 |    0.01 |  1316.4063 |   27.3438 |   27.3438 |  625.16 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,186.7 μs |  32.88 μs |  21.75 μs |  3,187.5 μs |  0.94 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.68 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 34,287.9 μs | 406.56 μs | 268.92 μs | 34,145.1 μs |  1.00 |    0.01 | 13200.0000 |  200.0000 |  200.0000 | 6251.39 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 34,856.9 μs | 147.16 μs |  97.34 μs | 34,901.8 μs |  1.02 |    0.01 |  7266.6667 | 1066.6667 | 1066.6667 | 4254.89 KB |        0.68 |
