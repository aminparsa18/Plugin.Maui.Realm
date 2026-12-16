```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                   | Rows  | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 1000  |  1,861.0 μs |  70.13 μs |  46.38 μs |  1,868.3 μs |  1.00 |    0.03 |  1039.0625 |         - |         - |  500.01 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 1000  |  3,457.9 μs |  17.47 μs |  11.56 μs |  3,457.0 μs |  1.86 |    0.04 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        0.85 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read every column&#39;                          | 10000 | 18,706.5 μs | 114.15 μs |  75.50 μs | 18,698.0 μs |  1.00 |    0.01 | 10406.2500 |         - |         - | 5000.21 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read every column&#39;                     | 10000 | 37,483.8 μs |  48.45 μs |  25.34 μs | 37,478.6 μs |  2.00 |    0.01 |  7285.7143 | 1071.4286 | 1071.4286 | 4256.81 KB |        0.85 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 1000  |    410.9 μs |   1.37 μs |   0.91 μs |    410.9 μs |  1.00 |    0.00 |   352.5391 |         - |         - |  171.88 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 1000  |  3,422.0 μs |  21.76 μs |  14.39 μs |  3,412.6 μs |  8.33 |    0.04 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        2.47 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, no reads&#39;                                   | 10000 |  4,170.5 μs |  15.93 μs |   9.48 μs |  4,167.3 μs |  1.00 |    0.00 |  3523.4375 |         - |         - |  1718.8 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, no reads&#39;                              | 10000 | 37,041.1 μs | 154.60 μs | 102.26 μs | 37,021.9 μs |  8.88 |    0.03 |  7285.7143 | 1071.4286 | 1071.4286 | 4256.81 KB |        2.48 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 1000  |    839.7 μs |   7.48 μs |   4.95 μs |    837.8 μs |  1.00 |    0.01 |   496.0938 |         - |         - |  242.19 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 1000  |  3,456.6 μs |   8.91 μs |   5.90 μs |  3,457.9 μs |  4.12 |    0.02 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        1.75 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer, read one column&#39;                            | 10000 |  8,481.4 μs |  53.30 μs |  35.25 μs |  8,491.0 μs |  1.00 |    0.01 |  4953.1250 |         - |         - | 2421.98 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer, read one column&#39;                       | 10000 | 38,359.1 μs | 168.69 μs | 111.57 μs | 38,360.6 μs |  4.52 |    0.02 |  7307.6923 | 1076.9231 | 1076.9231 | 4256.89 KB |        1.76 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 1000  |  2,349.9 μs |  12.83 μs |   8.48 μs |  2,349.1 μs |  1.00 |    0.00 |  1394.5313 |         - |         - |   671.9 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 1000  |  3,471.3 μs |  17.00 μs |  11.25 μs |  3,471.4 μs |  1.48 |    0.01 |   800.7813 |  199.2188 |  199.2188 |  424.32 KB |        0.63 |
|                                                                          |       |             |           |           |             |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: indexer twice, read every column of the second&#39;      | 10000 | 23,722.4 μs |  98.06 μs |  64.86 μs | 23,722.4 μs |  1.00 |    0.00 | 13937.5000 |         - |         - | 6718.96 KB |        1.00 |
| &#39;sqlite-net-pcl: ToList, indexer twice, read every column of the second&#39; | 10000 | 38,284.7 μs | 259.22 μs | 171.46 μs | 38,288.7 μs |  1.61 |    0.01 |  7230.7692 | 1076.9231 | 1076.9231 | 4256.89 KB |        0.63 |
