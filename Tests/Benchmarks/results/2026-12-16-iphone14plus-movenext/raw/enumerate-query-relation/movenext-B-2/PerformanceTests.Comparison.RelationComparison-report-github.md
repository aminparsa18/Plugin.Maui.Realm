```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   418.9 μs |  1.67 μs |  1.00 μs |   418.8 μs |  1.00 |  131.8359 |   2.4414 |   2.4414 |  65.04 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   444.2 μs |  6.18 μs |  4.09 μs |   445.2 μs |  1.06 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.74 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   397.8 μs |  2.29 μs |  1.52 μs |   397.3 μs |  0.95 |   81.0547 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,436.7 μs | 52.93 μs | 31.50 μs | 4,443.3 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 669.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,222.7 μs | 51.07 μs | 33.78 μs | 5,230.0 μs |  1.18 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,598.8 μs | 13.79 μs |  9.12 μs | 4,598.3 μs |  1.04 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
