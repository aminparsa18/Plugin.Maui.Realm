```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|----------------------------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: list indexer, read every column&#39;                         | 1000  |  2.597 ms | 0.0253 ms | 0.0167 ms |  2.590 ms |  1.00 |    0.01 |   996.0938 |   19.5313 |   19.5313 |  492.35 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read every column&#39;                     | 1000  |  3.341 ms | 0.0335 ms | 0.0222 ms |  3.342 ms |  1.29 |    0.01 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        0.86 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read every column&#39;                         | 10000 | 26.150 ms | 0.1419 ms | 0.0844 ms | 26.147 ms |  1.00 |    0.00 | 10062.5000 |  125.0000 |  125.0000 | 4922.94 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read every column&#39;                     | 10000 | 38.444 ms | 0.2061 ms | 0.1363 ms | 38.419 ms |  1.47 |    0.01 |  7357.1429 | 1071.4286 | 1071.4286 |  4255.3 KB |        0.86 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, no reads&#39;                                  | 1000  |  1.073 ms | 0.0070 ms | 0.0042 ms |  1.075 ms |  1.00 |    0.01 |   317.3828 |   20.5078 |   20.5078 |   164.2 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, no reads&#39;                              | 1000  |  3.379 ms | 0.0344 ms | 0.0205 ms |  3.390 ms |  3.15 |    0.02 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        2.57 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, no reads&#39;                                  | 10000 | 10.937 ms | 0.1229 ms | 0.0813 ms | 10.940 ms |  1.00 |    0.01 |  3234.3750 |  140.6250 |  140.6250 | 1641.69 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, no reads&#39;                              | 10000 | 38.941 ms | 0.2313 ms | 0.1530 ms | 38.990 ms |  3.56 |    0.03 |  7285.7143 | 1071.4286 | 1071.4286 |  4255.3 KB |        2.59 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read one column&#39;                           | 1000  |  1.498 ms | 0.0209 ms | 0.0138 ms |  1.499 ms |  1.00 |    0.01 |   455.0781 |   21.4844 |   21.4844 |  234.54 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read one column&#39;                       | 1000  |  3.428 ms | 0.0899 ms | 0.0595 ms |  3.422 ms |  2.29 |    0.04 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        1.80 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read one column&#39;                           | 10000 | 14.846 ms | 0.1449 ms | 0.0959 ms | 14.840 ms |  1.00 |    0.01 |  4609.3750 |  156.2500 |  156.2500 | 2344.93 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read one column&#39;                       | 10000 | 38.652 ms | 0.2629 ms | 0.1739 ms | 38.676 ms |  2.60 |    0.02 |  7357.1429 | 1071.4286 | 1071.4286 |  4255.3 KB |        1.81 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer twice, read every column of the second&#39;     | 1000  |  3.383 ms | 0.0157 ms | 0.0104 ms |  3.384 ms |  1.00 |    0.00 |  1316.4063 |   39.0625 |   39.0625 |  656.54 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer twice, read every column of the second&#39; | 1000  |  3.397 ms | 0.0215 ms | 0.0128 ms |  3.404 ms |  1.00 |    0.00 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        0.64 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer twice, read every column of the second&#39;     | 10000 | 33.891 ms | 0.1467 ms | 0.0970 ms | 33.907 ms |  1.00 |    0.00 | 13312.5000 |  250.0000 |  250.0000 | 6564.64 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer twice, read every column of the second&#39; | 10000 | 39.517 ms | 0.7604 ms | 0.5029 ms | 39.314 ms |  1.17 |    0.01 |  7307.6923 | 1076.9231 | 1076.9231 | 4255.37 KB |        0.65 |
