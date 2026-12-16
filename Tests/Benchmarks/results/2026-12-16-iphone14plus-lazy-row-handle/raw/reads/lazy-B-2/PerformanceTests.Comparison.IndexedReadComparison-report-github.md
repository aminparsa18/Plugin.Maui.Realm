```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  1,860.5 μs |  15.64 μs |  10.34 μs |  1,863.1 μs |  1.00 |    0.01 |  1037.1094 |         - |         - |  500.01 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  3,483.7 μs |  18.54 μs |  12.26 μs |  3,481.2 μs |  1.87 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        0.85 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 18,745.3 μs |  88.69 μs |  58.66 μs | 18,735.5 μs |  1.00 |    0.00 | 10375.0000 |         - |         - | 5000.21 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 38,053.5 μs | 240.43 μs | 159.03 μs | 38,051.6 μs |  2.03 |    0.01 |  7214.2857 | 1071.4286 | 1071.4286 | 4256.81 KB |        0.85 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    418.4 μs |   6.07 μs |   4.02 μs |    418.2 μs |  1.00 |    0.01 |   351.5625 |         - |         - |  171.88 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,509.0 μs |  18.99 μs |  12.56 μs |  3,511.2 μs |  8.39 |    0.08 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        2.47 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  4,300.3 μs |  10.82 μs |   7.16 μs |  4,299.6 μs |  1.00 |    0.00 |  3515.6250 |         - |         - |  1718.8 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 38,577.1 μs | 144.30 μs |  95.45 μs | 38,612.8 μs |  8.97 |    0.03 |  7307.6923 | 1076.9231 | 1076.9231 | 4256.89 KB |        2.48 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |    853.8 μs |  15.61 μs |  10.33 μs |    854.2 μs |  1.00 |    0.02 |   495.1172 |         - |         - |  242.19 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,553.0 μs |  13.02 μs |   7.75 μs |  3,552.6 μs |  4.16 |    0.05 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        1.75 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 |  8,491.4 μs |  61.58 μs |  40.73 μs |  8,488.3 μs |  1.00 |    0.01 |  4937.5000 |         - |         - | 2421.98 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 38,469.9 μs | 140.84 μs |  93.15 μs | 38,489.1 μs |  4.53 |    0.02 |  7307.6923 | 1076.9231 | 1076.9231 | 4256.89 KB |        1.76 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  2,369.1 μs |  13.04 μs |   8.63 μs |  2,371.6 μs |  1.00 |    0.00 |  1394.5313 |         - |         - |   671.9 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,532.6 μs |  11.67 μs |   7.72 μs |  3,533.3 μs |  1.49 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        0.63 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 23,793.5 μs |  84.71 μs |  56.03 μs | 23,778.4 μs |  1.00 |    0.00 | 13937.5000 |         - |         - | 6718.96 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 38,593.4 μs | 221.13 μs | 146.26 μs | 38,580.4 μs |  1.62 |    0.01 |  7230.7692 | 1076.9231 | 1076.9231 | 4256.89 KB |        0.63 |
