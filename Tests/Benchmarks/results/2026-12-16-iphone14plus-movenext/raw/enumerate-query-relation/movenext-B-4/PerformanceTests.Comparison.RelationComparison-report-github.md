```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   408.2 μs |  2.13 μs |  1.41 μs |   408.4 μs |  1.00 |  131.3477 |   2.4414 |   2.4414 |  65.04 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   427.8 μs |  5.63 μs |  3.72 μs |   429.0 μs |  1.05 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.74 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   386.3 μs |  2.08 μs |  1.37 μs |   386.1 μs |  0.95 |   80.5664 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,313.6 μs | 24.37 μs | 16.12 μs | 4,316.7 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 669.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,078.7 μs | 52.25 μs | 34.56 μs | 5,091.4 μs |  1.18 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,470.1 μs | 21.19 μs | 14.02 μs | 4,470.3 μs |  1.04 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
