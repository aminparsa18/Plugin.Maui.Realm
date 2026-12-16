```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   420.3 μs |  1.38 μs |  0.92 μs |   420.3 μs |  1.00 |  131.3477 |   2.4414 |   2.4414 |   64.9 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   440.5 μs |  9.21 μs |  6.09 μs |   443.4 μs |  1.05 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   391.1 μs |  1.50 μs |  1.00 μs |   390.8 μs |  0.93 |   81.0547 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,363.6 μs | 26.72 μs | 17.67 μs | 4,356.2 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 669.07 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,189.5 μs | 56.64 μs | 37.46 μs | 5,178.4 μs |  1.19 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,617.7 μs | 18.41 μs | 10.96 μs | 4,615.9 μs |  1.06 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
