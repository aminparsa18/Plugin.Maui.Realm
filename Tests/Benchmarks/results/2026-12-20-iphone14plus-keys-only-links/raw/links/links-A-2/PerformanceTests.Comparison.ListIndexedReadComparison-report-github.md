```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|----------------------------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: list indexer, read every column&#39;                         | 1000  |  2.683 ms | 0.0135 ms | 0.0089 ms |  2.681 ms |  1.00 |    0.00 |   992.1875 |   19.5313 |   19.5313 |  492.35 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read every column&#39;                     | 1000  |  3.507 ms | 0.0141 ms | 0.0074 ms |  3.509 ms |  1.31 |    0.00 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        0.86 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read every column&#39;                         | 10000 | 26.724 ms | 0.0617 ms | 0.0408 ms | 26.730 ms |  1.00 |    0.00 | 10031.2500 |  125.0000 |  125.0000 | 4922.94 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read every column&#39;                     | 10000 | 39.958 ms | 0.1043 ms | 0.0621 ms | 39.975 ms |  1.50 |    0.00 |  7307.6923 | 1076.9231 | 1076.9231 | 4255.37 KB |        0.86 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, no reads&#39;                                  | 1000  |  1.107 ms | 0.0102 ms | 0.0061 ms |  1.105 ms |  1.00 |    0.01 |   318.3594 |   17.5781 |   17.5781 |  164.09 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, no reads&#39;                              | 1000  |  3.520 ms | 0.0414 ms | 0.0274 ms |  3.527 ms |  3.18 |    0.03 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        2.58 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, no reads&#39;                                  | 10000 | 11.160 ms | 0.1926 ms | 0.1274 ms | 11.204 ms |  1.00 |    0.02 |  3265.6250 |   93.7500 |   93.7500 | 1640.84 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, no reads&#39;                              | 10000 | 40.146 ms | 0.2239 ms | 0.1333 ms | 40.188 ms |  3.60 |    0.04 |  7307.6923 | 1076.9231 | 1076.9231 | 4255.37 KB |        2.59 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read one column&#39;                           | 1000  |  1.522 ms | 0.0147 ms | 0.0097 ms |  1.520 ms |  1.00 |    0.01 |   453.1250 |   23.4375 |   23.4375 |  234.55 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read one column&#39;                       | 1000  |  3.553 ms | 0.0524 ms | 0.0347 ms |  3.555 ms |  2.33 |    0.03 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        1.80 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read one column&#39;                           | 10000 | 15.367 ms | 0.1827 ms | 0.1209 ms | 15.373 ms |  1.00 |    0.01 |  4609.3750 |  156.2500 |  156.2500 | 2344.93 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read one column&#39;                       | 10000 | 40.500 ms | 0.2016 ms | 0.1333 ms | 40.464 ms |  2.64 |    0.02 |  7384.6154 | 1076.9231 | 1076.9231 | 4255.49 KB |        1.81 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer twice, read every column of the second&#39;     | 1000  |  3.520 ms | 0.0335 ms | 0.0222 ms |  3.515 ms |  1.00 |    0.01 |  1320.3125 |   39.0625 |   39.0625 |  656.54 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer twice, read every column of the second&#39; | 1000  |  3.548 ms | 0.0491 ms | 0.0324 ms |  3.555 ms |  1.01 |    0.01 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        0.64 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer twice, read every column of the second&#39;     | 10000 | 35.724 ms | 0.4748 ms | 0.3141 ms | 35.768 ms |  1.00 |    0.01 | 13312.5000 |  250.0000 |  250.0000 | 6564.64 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer twice, read every column of the second&#39; | 10000 | 41.263 ms | 0.2954 ms | 0.1758 ms | 41.263 ms |  1.16 |    0.01 |  7307.6923 | 1076.9231 | 1076.9231 | 4255.37 KB |        0.65 |
