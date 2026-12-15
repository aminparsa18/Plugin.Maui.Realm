```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   436.9 μs |  1.06 μs |  0.55 μs |   436.9 μs |  1.00 |  130.8594 |   2.4414 |   2.4414 |  64.77 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   429.0 μs |  5.97 μs |  3.95 μs |   428.8 μs |  0.98 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   388.6 μs |  2.44 μs |  1.61 μs |   388.3 μs |  0.89 |   81.0547 |        - |        - |   38.6 KB |        0.60 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,700.6 μs | 46.38 μs | 30.68 μs | 4,695.5 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 668.94 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,133.1 μs | 39.92 μs | 23.76 μs | 5,140.0 μs |  1.09 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,496.2 μs | 13.40 μs |  8.87 μs | 4,495.4 μs |  0.96 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
