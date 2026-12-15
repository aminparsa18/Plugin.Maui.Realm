```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   448.5 μs |  1.34 μs |  0.88 μs |   448.5 μs |  1.00 |  131.3477 |   2.4414 |   2.4414 |  64.77 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   434.1 μs |  3.57 μs |  1.87 μs |   433.5 μs |  0.97 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   392.7 μs |  1.53 μs |  0.91 μs |   392.8 μs |  0.88 |   81.0547 |        - |        - |  38.61 KB |        0.60 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,788.5 μs | 61.17 μs | 36.40 μs | 4,791.2 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 668.94 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,261.5 μs | 67.61 μs | 44.72 μs | 5,271.8 μs |  1.10 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,644.2 μs | 26.95 μs | 17.83 μs | 4,639.1 μs |  0.97 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
