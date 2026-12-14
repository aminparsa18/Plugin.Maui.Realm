```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   423.9 μs | 22.85 μs | 11.95 μs |   430.2 μs |  1.00 |    0.04 |  131.8359 |   2.4414 |   2.4414 |  64.92 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   427.2 μs |  6.65 μs |  4.40 μs |   429.0 μs |  1.01 |    0.03 |  100.5859 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   391.7 μs |  1.00 μs |  0.60 μs |   391.8 μs |  0.92 |    0.03 |   81.0547 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,721.2 μs | 44.45 μs | 29.40 μs | 4,709.7 μs |  1.00 |    0.01 | 1367.1875 |  15.6250 |  15.6250 | 669.07 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,138.1 μs | 66.92 μs | 44.27 μs | 5,140.5 μs |  1.09 |    0.01 |  859.3750 | 140.6250 | 140.6250 | 470.67 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,584.3 μs | 14.04 μs |  8.36 μs | 4,586.1 μs |  0.97 |    0.01 |  914.0625 |        - |        - | 438.98 KB |        0.66 |
