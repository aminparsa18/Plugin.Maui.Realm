```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                                                                 | Rows  | Mean        | Error        | StdDev       | Median      | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------------------------------------------------------------------------------- |------ |------------:|-------------:|-------------:|------------:|------:|--------:|-------:|----------:|------------:|
| Plugin.Maui.Realm                                                                                      | 1000  | 4,551.48 μs | 1,530.240 μs | 1,012.159 μs | 4,810.25 μs | 1.053 |    0.34 |      - |     995 B |        1.00 |
| &#39;sqlite-net-pcl (WAL, synchronous=FULL, fullfsync on Apple)&#39;                                           | 1000  | 1,252.41 μs |   351.909 μs |   232.766 μs | 1,349.13 μs | 0.290 |    0.09 |      - |     330 B |        0.33 |
| &#39;Microsoft.Data.Sqlite (WAL, synchronous=FULL, fullfsync on Apple)&#39;                                    | 1000  | 1,353.82 μs |    94.899 μs |    62.770 μs | 1,373.44 μs | 0.313 |    0.08 | 3.9063 |    2258 B |        2.27 |
| &#39;sqlite-net-pcl (WAL, synchronous=FULL, plain fsync: SQLite&#39;s default on Apple, not flushed to flash)&#39; | 1000  |    69.80 μs |     5.055 μs |     3.343 μs |    70.84 μs | 0.016 |    0.00 | 0.6104 |     321 B |        0.32 |
| &#39;sqlite-net-pcl (default: DELETE journal, synchronous=FULL)&#39;                                           | 1000  | 8,682.91 μs |   963.781 μs |   637.482 μs | 8,879.46 μs | 2.008 |    0.51 |      - |     359 B |        0.36 |
| &#39;sqlite-net-pcl (WAL, synchronous=NORMAL, less durable)&#39;                                               | 1000  |    15.07 μs |     0.435 μs |     0.287 μs |    15.15 μs | 0.003 |    0.00 | 0.6256 |     320 B |        0.32 |
|                                                                                                        |       |             |              |              |             |       |         |        |           |             |
| Plugin.Maui.Realm                                                                                      | 10000 | 3,544.62 μs |   637.290 μs |   421.528 μs | 3,520.37 μs | 1.013 |    0.17 |      - |    1024 B |        1.00 |
| &#39;sqlite-net-pcl (WAL, synchronous=FULL, fullfsync on Apple)&#39;                                           | 10000 | 1,328.40 μs |    56.620 μs |    37.451 μs | 1,327.44 μs | 0.380 |    0.05 |      - |     341 B |        0.33 |
| &#39;Microsoft.Data.Sqlite (WAL, synchronous=FULL, fullfsync on Apple)&#39;                                    | 10000 | 1,384.79 μs |    24.624 μs |    16.287 μs | 1,387.31 μs | 0.396 |    0.05 | 3.9063 |    2258 B |        2.21 |
| &#39;sqlite-net-pcl (WAL, synchronous=FULL, plain fsync: SQLite&#39;s default on Apple, not flushed to flash)&#39; | 10000 |    62.76 μs |     9.819 μs |     6.495 μs |    60.54 μs | 0.018 |    0.00 | 0.6104 |     321 B |        0.31 |
| &#39;sqlite-net-pcl (default: DELETE journal, synchronous=FULL)&#39;                                           | 10000 | 9,276.96 μs |   307.698 μs |   203.523 μs | 9,226.04 μs | 2.652 |    0.31 |      - |     341 B |        0.33 |
| &#39;sqlite-net-pcl (WAL, synchronous=NORMAL, less durable)&#39;                                               | 10000 |    14.97 μs |     0.369 μs |     0.220 μs |    15.02 μs | 0.004 |    0.00 | 0.6256 |     320 B |        0.31 |
