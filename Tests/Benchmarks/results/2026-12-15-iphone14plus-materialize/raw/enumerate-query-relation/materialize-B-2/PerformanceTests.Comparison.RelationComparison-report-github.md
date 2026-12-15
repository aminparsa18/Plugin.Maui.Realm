```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   433.0 μs |  2.40 μs |  1.59 μs |   432.8 μs |  1.00 |    0.00 |  131.3477 |   2.4414 |   2.4414 |  64.79 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   437.6 μs | 11.87 μs |  7.85 μs |   434.4 μs |  1.01 |    0.02 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   392.5 μs |  2.99 μs |  1.97 μs |   392.6 μs |  0.91 |    0.01 |   81.0547 |        - |        - |   38.6 KB |        0.60 |
|                                                         |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,624.7 μs | 36.34 μs | 24.04 μs | 4,611.6 μs |  1.00 |    0.01 | 1367.1875 |  15.6250 |  15.6250 | 668.96 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,149.6 μs | 45.40 μs | 30.03 μs | 5,153.1 μs |  1.11 |    0.01 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,587.4 μs | 16.83 μs | 10.02 μs | 4,586.8 μs |  0.99 |    0.01 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
