```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                       | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|----------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: list indexer, read every column&#39;                         | 1000  |  2,145.9 μs |   9.68 μs |   5.76 μs |  2,144.7 μs |  1.00 |    0.00 |  1011.7188 |         - |         - |  492.21 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read every column&#39;                     | 1000  |  3,547.7 μs |   9.03 μs |   5.97 μs |  3,548.3 μs |  1.65 |    0.00 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        0.86 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read every column&#39;                         | 10000 | 21,678.8 μs |  71.00 μs |  42.25 μs | 21,689.9 μs |  1.00 |    0.00 | 10187.5000 |         - |         - | 4922.22 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read every column&#39;                     | 10000 | 40,874.4 μs | 175.58 μs | 116.14 μs | 40,877.4 μs |  1.89 |    0.01 |  7307.6923 | 1076.9231 | 1076.9231 | 4255.37 KB |        0.86 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, no reads&#39;                                  | 1000  |    413.1 μs |   3.41 μs |   2.26 μs |    412.3 μs |  1.00 |    0.01 |   337.4023 |         - |         - |  164.07 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, no reads&#39;                              | 1000  |  3,554.6 μs |  26.88 μs |  17.78 μs |  3,550.9 μs |  8.60 |    0.06 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        2.58 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, no reads&#39;                                  | 10000 |  4,235.9 μs |  56.42 μs |  37.32 μs |  4,235.5 μs |  1.00 |    0.01 |  3375.0000 |         - |         - | 1640.68 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, no reads&#39;                              | 10000 | 40,765.2 μs | 174.03 μs | 115.11 μs | 40,753.7 μs |  9.62 |    0.08 |  7307.6923 | 1076.9231 | 1076.9231 | 4255.37 KB |        2.59 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read one column&#39;                           | 1000  |    864.1 μs |   2.60 μs |   1.55 μs |    864.1 μs |  1.00 |    0.00 |   478.5156 |         - |         - |  234.38 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read one column&#39;                       | 1000  |  3,554.4 μs |   5.11 μs |   3.38 μs |  3,554.7 μs |  4.11 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  422.81 KB |        1.80 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read one column&#39;                           | 10000 |  8,543.7 μs |  18.34 μs |   9.59 μs |  8,546.3 μs |  1.00 |    0.00 |  4765.6250 |         - |         - | 2343.86 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read one column&#39;                       | 10000 | 40,726.9 μs | 279.01 μs | 166.03 μs | 40,785.3 μs |  4.77 |    0.02 |  7307.6923 | 1076.9231 | 1076.9231 | 4255.37 KB |        1.82 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer twice, read every column of the second&#39;     | 1000  |  2,639.8 μs |  13.10 μs |   8.66 μs |  2,640.8 μs |  1.00 |    0.00 |  1355.4688 |         - |         - |  656.28 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer twice, read every column of the second&#39; | 1000  |  3,584.1 μs |  18.74 μs |  11.15 μs |  3,585.8 μs |  1.36 |    0.01 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        0.64 |
|                                                                              |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer twice, read every column of the second&#39;     | 10000 | 26,771.5 μs |  32.03 μs |  16.75 μs | 26,773.6 μs |  1.00 |    0.00 | 13562.5000 |         - |         - | 6562.71 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer twice, read every column of the second&#39; | 10000 | 41,576.3 μs | 198.14 μs | 117.91 μs | 41,604.1 μs |  1.55 |    0.00 |  7333.3333 | 1083.3333 | 1083.3333 | 4255.46 KB |        0.65 |
