```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   407.4 μs |  0.62 μs |  0.41 μs |   407.4 μs |  1.00 |  131.3477 |   2.4414 |   2.4414 |  64.88 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   419.5 μs |  6.13 μs |  4.06 μs |   419.5 μs |  1.03 |  100.5859 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   377.1 μs |  1.27 μs |  0.84 μs |   377.1 μs |  0.93 |   81.0547 |        - |        - |   38.6 KB |        0.60 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,361.2 μs | 38.13 μs | 25.22 μs | 4,357.4 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 669.05 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 4,857.9 μs | 37.93 μs | 22.57 μs | 4,861.5 μs |  1.11 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,347.8 μs | 93.52 μs | 61.86 μs | 4,313.2 μs |  1.00 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
