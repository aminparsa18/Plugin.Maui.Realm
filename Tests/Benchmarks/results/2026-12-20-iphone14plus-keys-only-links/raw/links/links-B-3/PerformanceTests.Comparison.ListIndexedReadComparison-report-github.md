```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                       | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|----------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: list indexer, read every column&#39;                         | 1000  |  2,105.2 μs |   6.20 μs |   3.69 μs |  2,105.1 μs |  1.00 |    0.00 |  1011.7188 |         - |         - |  492.21 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read every column&#39;                     | 1000  |  3,489.9 μs |  13.72 μs |   9.08 μs |  3,492.8 μs |  1.66 |    0.00 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        0.86 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read every column&#39;                         | 10000 | 21,618.3 μs | 160.77 μs | 106.34 μs | 21,643.4 μs |  1.00 |    0.01 | 10125.0000 |         - |         - | 4922.09 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read every column&#39;                     | 10000 | 40,807.3 μs | 157.92 μs | 104.45 μs | 40,833.4 μs |  1.89 |    0.01 |  7461.5385 | 1076.9231 | 1076.9231 | 4255.37 KB |        0.86 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, no reads&#39;                                  | 1000  |    413.5 μs |   2.67 μs |   1.76 μs |    413.6 μs |  1.00 |    0.01 |   336.9141 |         - |         - |  164.07 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, no reads&#39;                              | 1000  |  3,570.8 μs |  34.10 μs |  22.56 μs |  3,571.5 μs |  8.64 |    0.06 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        2.58 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, no reads&#39;                                  | 10000 |  4,222.9 μs |  55.27 μs |  36.55 μs |  4,231.9 μs |  1.00 |    0.01 |  3375.0000 |         - |         - | 1640.68 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, no reads&#39;                              | 10000 | 40,800.3 μs | 189.88 μs | 125.59 μs | 40,843.1 μs |  9.66 |    0.09 |  7384.6154 | 1076.9231 | 1076.9231 | 4255.37 KB |        2.59 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read one column&#39;                           | 1000  |    846.4 μs |   2.94 μs |   1.95 μs |    846.5 μs |  1.00 |    0.00 |   477.5391 |         - |         - |  234.38 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read one column&#39;                       | 1000  |  3,502.8 μs |  12.05 μs |   7.97 μs |  3,502.6 μs |  4.14 |    0.01 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        1.80 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read one column&#39;                           | 10000 |  8,520.9 μs |  46.96 μs |  31.06 μs |  8,515.2 μs |  1.00 |    0.00 |  4765.6250 |         - |         - | 2343.86 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read one column&#39;                       | 10000 | 40,906.1 μs | 144.88 μs |  95.83 μs | 40,913.7 μs |  4.80 |    0.02 |  7307.6923 | 1076.9231 | 1076.9231 | 4255.37 KB |        1.82 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer twice, read every column of the second&#39;     | 1000  |  2,636.7 μs |  10.82 μs |   7.16 μs |  2,636.6 μs |  1.00 |    0.00 |  1355.4688 |         - |         - |  656.29 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer twice, read every column of the second&#39; | 1000  |  3,585.3 μs |   6.85 μs |   4.08 μs |  3,586.2 μs |  1.36 |    0.00 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        0.64 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer twice, read every column of the second&#39;     | 10000 | 26,193.6 μs | 168.52 μs | 100.28 μs | 26,233.2 μs |  1.00 |    0.01 | 13531.2500 |         - |         - | 6562.71 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer twice, read every column of the second&#39; | 10000 | 40,612.9 μs | 141.76 μs |  84.36 μs | 40,633.3 μs |  1.55 |    0.01 |  7384.6154 | 1076.9231 | 1076.9231 | 4255.37 KB |        0.65 |
