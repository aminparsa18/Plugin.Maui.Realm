```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   424.2 μs |  8.02 μs |  5.30 μs |   423.0 μs |  1.00 |    0.02 |  131.8359 |   2.4414 |   2.4414 |  65.06 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   426.4 μs | 10.14 μs |  6.70 μs |   428.2 μs |  1.01 |    0.02 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.74 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   390.1 μs |  0.67 μs |  0.35 μs |   390.1 μs |  0.92 |    0.01 |   80.5664 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,943.6 μs | 29.11 μs | 19.25 μs | 4,938.3 μs |  1.00 |    0.01 | 1367.1875 |  15.6250 |  15.6250 | 669.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,149.9 μs | 16.82 μs | 11.12 μs | 5,146.7 μs |  1.04 |    0.00 |  859.3750 | 140.6250 | 140.6250 | 470.67 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,509.8 μs |  9.37 μs |  6.20 μs | 4,508.2 μs |  0.91 |    0.00 |  914.0625 |        - |        - | 438.98 KB |        0.66 |
