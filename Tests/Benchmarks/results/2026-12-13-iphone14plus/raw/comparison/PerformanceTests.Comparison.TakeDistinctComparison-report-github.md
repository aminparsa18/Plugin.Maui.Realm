```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                               | Rows  | Mean       | Error     | StdDev   | Median     | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------------------------------- |------ |-----------:|----------:|---------:|-----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: OrderBy(Id) + DistinctBy(Priority)&#39;              | 1000  |   278.1 μs |  11.52 μs |  7.62 μs |   277.4 μs |  1.00 |    0.04 | 22.4609 | 0.7324 | 0.7324 |  11.24 KB |        1.00 |
| &#39;sqlite-net-pcl: WHERE Id IN (SELECT MIN(Id) ... GROUP BY Priority)&#39; | 1000  |   213.8 μs |   9.54 μs |  6.31 μs |   214.0 μs |  0.77 |    0.03 | 22.7051 |      - |      - |  11.04 KB |        0.98 |
|                                                                      |       |            |           |          |            |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: OrderBy(Id) + DistinctBy(Priority)&#39;              | 10000 | 2,990.4 μs | 119.29 μs | 78.90 μs | 2,997.4 μs |  1.00 |    0.04 | 19.5313 |      - |      - |  11.25 KB |        1.00 |
| &#39;sqlite-net-pcl: WHERE Id IN (SELECT MIN(Id) ... GROUP BY Priority)&#39; | 10000 | 2,187.7 μs |  93.93 μs | 62.13 μs | 2,214.8 μs |  0.73 |    0.03 | 19.5313 |      - |      - |  11.06 KB |        0.98 |
|                                                                      |       |            |           |          |            |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: OrderByDescending + Take(20)&#39;                    | 1000  |   200.7 μs |   2.37 μs |  1.41 μs |   200.6 μs |  1.00 |    0.01 | 30.5176 | 0.7324 | 0.7324 |  15.01 KB |        1.00 |
| &#39;sqlite-net-pcl: ORDER BY ... LIMIT 20&#39;                              | 1000  |   172.9 μs |   8.11 μs |  5.37 μs |   175.2 μs |  0.86 |    0.03 | 35.8887 |      - |      - |   17.2 KB |        1.15 |
|                                                                      |       |            |           |          |            |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: OrderByDescending + Take(20)&#39;                    | 10000 | 1,343.5 μs |  61.42 μs | 40.62 μs | 1,360.7 μs |  1.00 |    0.04 | 31.2500 |      - |      - |  15.02 KB |        1.00 |
| &#39;sqlite-net-pcl: ORDER BY ... LIMIT 20&#39;                              | 10000 |   915.4 μs |  34.88 μs | 23.07 μs |   922.7 μs |  0.68 |    0.03 | 35.1563 |      - |      - |  17.21 KB |        1.15 |
