```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   482.2 μs |  4.61 μs |  2.74 μs |   481.5 μs |  1.00 |  130.8594 |   2.4414 |   2.4414 |  64.77 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   446.2 μs |  2.08 μs |  1.38 μs |   446.4 μs |  0.93 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   389.2 μs |  1.02 μs |  0.67 μs |   389.3 μs |  0.81 |   81.0547 |        - |        - |   38.6 KB |        0.60 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,898.1 μs | 22.06 μs | 14.59 μs | 4,896.4 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 668.92 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,148.1 μs | 18.52 μs | 12.25 μs | 5,151.4 μs |  1.05 |  859.3750 | 140.6250 | 140.6250 | 470.72 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,556.7 μs | 15.23 μs | 10.07 μs | 4,554.7 μs |  0.93 |  914.0625 |        - |        - | 438.98 KB |        0.66 |
