```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   483.5 μs |  5.19 μs |  3.09 μs |   481.7 μs |  1.00 |  130.8594 |   2.4414 |   2.4414 |  64.77 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   446.6 μs |  2.10 μs |  1.39 μs |   446.7 μs |  0.92 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   391.9 μs |  0.66 μs |  0.40 μs |   392.0 μs |  0.81 |   81.0547 |        - |        - |  38.61 KB |        0.60 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,898.5 μs | 17.39 μs | 10.35 μs | 4,900.4 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 668.94 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,203.5 μs | 45.91 μs | 30.37 μs | 5,194.6 μs |  1.06 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,595.6 μs | 24.22 μs | 12.67 μs | 4,600.1 μs |  0.94 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
