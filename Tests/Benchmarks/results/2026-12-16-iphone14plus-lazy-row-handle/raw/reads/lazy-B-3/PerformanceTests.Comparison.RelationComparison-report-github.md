```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   392.1 μs |  2.11 μs |  1.39 μs |   392.0 μs |  1.00 |  140.6250 |   1.9531 |   1.9531 |  68.92 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   446.3 μs |  6.81 μs |  4.50 μs |   447.2 μs |  1.14 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   397.5 μs |  1.50 μs |  0.99 μs |   397.2 μs |  1.01 |   81.0547 |        - |        - |   38.6 KB |        0.56 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,124.7 μs | 66.27 μs | 43.83 μs | 4,123.7 μs |  1.00 | 1453.1250 |  15.6250 |  15.6250 | 715.24 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,287.8 μs | 34.32 μs | 20.42 μs | 5,291.0 μs |  1.28 |  867.1875 | 132.8125 | 132.8125 | 470.81 KB |        0.66 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,635.1 μs | 18.09 μs | 10.76 μs | 4,639.2 μs |  1.12 |  914.0625 |        - |        - | 438.99 KB |        0.61 |
