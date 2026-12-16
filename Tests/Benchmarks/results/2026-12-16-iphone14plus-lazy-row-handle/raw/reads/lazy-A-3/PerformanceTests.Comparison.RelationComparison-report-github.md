```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   424.4 μs |  2.56 μs |  1.69 μs |   424.6 μs |  1.00 |    0.01 |  130.8594 |   2.4414 |   2.4414 |   64.9 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   452.2 μs | 12.25 μs |  8.10 μs |   453.6 μs |  1.07 |    0.02 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   405.2 μs |  2.12 μs |  1.40 μs |   404.7 μs |  0.95 |    0.00 |   81.0547 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,492.4 μs | 66.57 μs | 44.03 μs | 4,481.9 μs |  1.00 |    0.01 | 1367.1875 |  15.6250 |  15.6250 | 669.07 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,268.8 μs | 57.94 μs | 38.32 μs | 5,271.8 μs |  1.17 |    0.01 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,635.8 μs | 33.40 μs | 22.09 μs | 4,637.4 μs |  1.03 |    0.01 |  906.2500 |        - |        - | 438.99 KB |        0.66 |
