```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error       | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|------------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  2,036.8 μs |    64.96 μs |  42.97 μs |  2,046.0 μs |  1.00 |    0.03 |  1007.8125 |   11.7188 |   11.7188 |  476.62 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  2,866.4 μs |   109.72 μs |  72.57 μs |  2,868.0 μs |  1.41 |    0.04 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.89 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 21,620.7 μs |   327.94 μs | 216.91 μs | 21,631.6 μs |  1.00 |    0.01 | 10000.0000 |   93.7500 |   93.7500 | 4766.28 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 33,333.3 μs | 1,130.97 μs | 748.07 μs | 32,910.8 μs |  1.54 |    0.04 |  7200.0000 | 1133.3333 | 1133.3333 | 4255.24 KB |        0.89 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    920.0 μs |    11.25 μs |   7.44 μs |    922.3 μs |  1.00 |    0.01 |   287.1094 |   16.6016 |   16.6016 |  148.53 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,081.5 μs |   167.24 μs | 110.62 μs |  3,075.9 μs |  3.35 |    0.12 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        2.85 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  9,508.2 μs |   117.74 μs |  70.06 μs |  9,514.0 μs |  1.00 |    0.01 |  2906.2500 |  125.0000 |  125.0000 | 1485.11 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 34,683.4 μs |   853.50 μs | 507.90 μs | 34,858.2 μs |  3.65 |    0.06 |  7333.3333 | 1133.3333 | 1133.3333 | 4255.24 KB |        2.87 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |  1,502.6 μs |    16.67 μs |   9.92 μs |  1,503.9 μs |  1.00 |    0.01 |   433.5938 |   15.6250 |   15.6250 |  218.84 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,327.5 μs |    85.42 μs |  56.50 μs |  3,299.0 μs |  2.21 |    0.04 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        1.94 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 | 15,112.7 μs |   218.35 μs | 144.43 μs | 15,085.9 μs |  1.00 |    0.01 |  4375.0000 |  109.3750 |  109.3750 | 2188.15 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 36,838.7 μs |   148.25 μs |  98.06 μs | 36,848.8 μs |  2.44 |    0.02 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        1.94 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  3,239.6 μs |    19.20 μs |  11.42 μs |  3,240.4 μs |  1.00 |    0.00 |  1312.5000 |   27.3438 |   27.3438 |  625.16 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,355.7 μs |    75.31 μs |  49.81 μs |  3,385.1 μs |  1.04 |    0.02 |   800.7813 |  199.2188 |  199.2188 |  423.99 KB |        0.68 |
|                                                                          |       |             |             |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 32,191.2 μs |   187.64 μs | 124.11 μs | 32,195.5 μs |  1.00 |    0.01 | 13187.5000 |  187.5000 |  187.5000 |  6251.3 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 36,052.7 μs |    85.60 μs |  50.94 μs | 36,042.2 μs |  1.12 |    0.00 |  7285.7143 | 1071.4286 | 1071.4286 | 4254.94 KB |        0.68 |
