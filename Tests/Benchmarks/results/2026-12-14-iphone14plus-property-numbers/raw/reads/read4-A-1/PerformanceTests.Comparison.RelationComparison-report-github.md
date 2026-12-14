```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   474.2 μs |  4.23 μs |  2.80 μs |   473.6 μs |  1.00 |  131.8359 |   2.4414 |   2.4414 |  64.92 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   428.7 μs |  4.79 μs |  3.17 μs |   428.9 μs |  0.90 |  100.5859 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   380.3 μs |  3.34 μs |  2.21 μs |   380.3 μs |  0.80 |   81.0547 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,810.3 μs | 32.30 μs | 19.22 μs | 4,811.9 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 669.09 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 4,968.9 μs | 75.55 μs | 49.97 μs | 4,979.6 μs |  1.03 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,469.4 μs | 57.23 μs | 34.05 μs | 4,473.2 μs |  0.93 |  921.8750 |        - |        - | 438.99 KB |        0.66 |
