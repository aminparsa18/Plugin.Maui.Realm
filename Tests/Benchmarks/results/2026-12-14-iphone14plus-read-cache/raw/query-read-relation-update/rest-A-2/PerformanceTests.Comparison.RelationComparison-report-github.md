```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   507.7 μs |  6.85 μs |  4.53 μs |   506.0 μs |  1.00 |  130.8594 |   2.9297 |   2.9297 |  64.78 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   445.7 μs |  3.51 μs |  2.32 μs |   446.7 μs |  0.88 |  100.5859 |   0.4883 |   0.4883 |   48.4 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   392.7 μs |  0.86 μs |  0.45 μs |   392.9 μs |  0.77 |   81.0547 |        - |        - |   38.6 KB |        0.60 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 5,057.0 μs | 38.70 μs | 25.60 μs | 5,055.1 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 668.92 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,190.6 μs | 34.94 μs | 23.11 μs | 5,192.5 μs |  1.03 |  859.3750 | 140.6250 | 140.6250 | 470.72 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,576.4 μs | 17.99 μs | 11.90 μs | 4,576.5 μs |  0.90 |  914.0625 |        - |        - | 438.98 KB |        0.66 |
