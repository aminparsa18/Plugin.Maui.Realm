```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|----------------------------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: list indexer, read every column&#39;                         | 1000  |  2.666 ms | 0.0124 ms | 0.0082 ms |  2.666 ms |  1.00 |    0.00 |   996.0938 |   19.5313 |   19.5313 |  492.35 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read every column&#39;                     | 1000  |  3.518 ms | 0.0241 ms | 0.0160 ms |  3.519 ms |  1.32 |    0.01 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        0.86 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read every column&#39;                         | 10000 | 27.203 ms | 0.3964 ms | 0.2622 ms | 27.194 ms |  1.00 |    0.01 | 10031.2500 |  125.0000 |  125.0000 | 4922.94 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read every column&#39;                     | 10000 | 40.378 ms | 0.2163 ms | 0.1431 ms | 40.399 ms |  1.48 |    0.01 |  7384.6154 | 1076.9231 | 1076.9231 | 4255.37 KB |        0.86 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, no reads&#39;                                  | 1000  |  1.123 ms | 0.0223 ms | 0.0148 ms |  1.124 ms |  1.00 |    0.02 |   316.4063 |   21.4844 |   21.4844 |  164.15 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, no reads&#39;                              | 1000  |  3.538 ms | 0.0310 ms | 0.0205 ms |  3.538 ms |  3.15 |    0.04 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        2.58 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, no reads&#39;                                  | 10000 | 11.186 ms | 0.2463 ms | 0.1629 ms | 11.221 ms |  1.00 |    0.02 |  3250.0000 |  125.0000 |  125.0000 | 1641.16 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, no reads&#39;                              | 10000 | 39.946 ms | 0.1145 ms | 0.0757 ms | 39.952 ms |  3.57 |    0.05 |  7230.7692 | 1076.9231 | 1076.9231 | 4255.37 KB |        2.59 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read one column&#39;                           | 1000  |  1.512 ms | 0.0126 ms | 0.0084 ms |  1.513 ms |  1.00 |    0.01 |   457.0313 |   21.4844 |   21.4844 |  234.54 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read one column&#39;                       | 1000  |  3.562 ms | 0.0416 ms | 0.0275 ms |  3.571 ms |  2.36 |    0.02 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        1.80 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer, read one column&#39;                           | 10000 | 15.245 ms | 0.1176 ms | 0.0778 ms | 15.263 ms |  1.00 |    0.01 |  4640.6250 |  140.6250 |  140.6250 | 2344.82 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer, read one column&#39;                       | 10000 | 40.638 ms | 0.2810 ms | 0.1859 ms | 40.663 ms |  2.67 |    0.02 |  7307.6923 | 1076.9231 | 1076.9231 | 4255.37 KB |        1.81 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer twice, read every column of the second&#39;     | 1000  |  3.473 ms | 0.0212 ms | 0.0126 ms |  3.471 ms |  1.00 |    0.00 |  1320.3125 |   39.0625 |   39.0625 |  656.54 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer twice, read every column of the second&#39; | 1000  |  3.543 ms | 0.0333 ms | 0.0220 ms |  3.546 ms |  1.02 |    0.01 |   800.7813 |  199.2188 |  199.2188 |   422.8 KB |        0.64 |
|                                                                              |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: list indexer twice, read every column of the second&#39;     | 10000 | 34.727 ms | 0.5652 ms | 0.3364 ms | 34.885 ms |  1.00 |    0.01 | 13312.5000 |  250.0000 |  250.0000 | 6564.73 KB |        1.00 |
| &#39;sqlite-net-pcl: list query, indexer twice, read every column of the second&#39; | 10000 | 40.554 ms | 0.1119 ms | 0.0666 ms | 40.547 ms |  1.17 |    0.01 |  7307.6923 | 1076.9231 | 1076.9231 | 4255.37 KB |        0.65 |
