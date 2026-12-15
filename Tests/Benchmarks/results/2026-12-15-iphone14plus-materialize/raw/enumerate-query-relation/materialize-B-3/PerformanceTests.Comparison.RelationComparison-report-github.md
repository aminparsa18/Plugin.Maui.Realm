```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   428.7 μs |  1.38 μs |  0.91 μs |   429.0 μs |  1.00 |  131.3477 |   2.4414 |   2.4414 |  64.79 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   435.6 μs |  9.07 μs |  6.00 μs |   432.8 μs |  1.02 |  100.5859 |   0.4883 |   0.4883 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   389.2 μs |  1.78 μs |  1.18 μs |   389.2 μs |  0.91 |   81.0547 |        - |        - |  38.61 KB |        0.60 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,555.8 μs | 39.10 μs | 25.86 μs | 4,554.2 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 668.96 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,148.3 μs | 38.77 μs | 25.64 μs | 5,157.9 μs |  1.13 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,587.1 μs | 19.21 μs | 11.43 μs | 4,586.1 μs |  1.01 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
