```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  1,857.5 μs |  13.33 μs |   8.82 μs |  1,859.0 μs |  1.00 |    0.01 |  1037.1094 |         - |         - |  500.01 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  3,460.3 μs |  13.16 μs |   8.70 μs |  3,463.5 μs |  1.86 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        0.85 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 18,720.7 μs |  84.44 μs |  55.85 μs | 18,720.1 μs |  1.00 |    0.00 | 10375.0000 |         - |         - | 5000.21 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 37,737.2 μs | 230.54 μs | 152.49 μs | 37,720.6 μs |  2.02 |    0.01 |  7214.2857 | 1071.4286 | 1071.4286 | 4256.81 KB |        0.85 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    410.2 μs |   1.53 μs |   0.91 μs |    409.8 μs |  1.00 |    0.00 |   351.5625 |         - |         - |  171.88 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,424.6 μs |  22.70 μs |  13.51 μs |  3,421.6 μs |  8.35 |    0.04 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        2.47 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  4,151.5 μs |  17.02 μs |  10.13 μs |  4,149.9 μs |  1.00 |    0.00 |  3515.6250 |         - |         - |  1718.8 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 37,527.6 μs |  42.84 μs |  22.41 μs | 37,515.3 μs |  9.04 |    0.02 |  7285.7143 | 1071.4286 | 1071.4286 | 4256.81 KB |        2.48 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |    833.1 μs |   4.03 μs |   2.67 μs |    832.8 μs |  1.00 |    0.00 |   495.1172 |         - |         - |  242.19 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,453.8 μs |  18.06 μs |  10.75 μs |  3,456.6 μs |  4.15 |    0.02 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        1.75 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 |  8,353.6 μs |  29.38 μs |  19.43 μs |  8,353.9 μs |  1.00 |    0.00 |  4953.1250 |         - |         - | 2421.98 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 37,750.8 μs | 135.43 μs |  80.59 μs | 37,724.0 μs |  4.52 |    0.01 |  7214.2857 | 1071.4286 | 1071.4286 | 4256.81 KB |        1.76 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  2,335.5 μs |  11.30 μs |   7.48 μs |  2,334.5 μs |  1.00 |    0.00 |  1394.5313 |         - |         - |   671.9 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,505.3 μs |  12.90 μs |   8.53 μs |  3,507.1 μs |  1.50 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        0.63 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 23,513.9 μs |  99.10 μs |  58.97 μs | 23,508.4 μs |  1.00 |    0.00 | 13906.2500 |         - |         - | 6718.96 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 38,411.2 μs | 218.06 μs | 144.23 μs | 38,399.9 μs |  1.63 |    0.01 |  7307.6923 | 1076.9231 | 1076.9231 | 4256.89 KB |        0.63 |
