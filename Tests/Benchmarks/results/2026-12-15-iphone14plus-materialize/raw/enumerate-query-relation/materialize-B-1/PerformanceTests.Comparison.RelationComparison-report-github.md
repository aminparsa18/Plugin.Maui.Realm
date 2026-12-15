```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error     | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|----------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   425.3 μs |   2.37 μs |  1.57 μs |   425.5 μs |  1.00 |    0.00 |  131.3477 |   2.4414 |   2.4414 |  64.93 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   426.6 μs |   6.91 μs |  4.57 μs |   428.6 μs |  1.00 |    0.01 |  100.5859 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   386.0 μs |   0.88 μs |  0.53 μs |   386.1 μs |  0.91 |    0.00 |   81.0547 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |           |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,476.4 μs |  25.48 μs | 15.16 μs | 4,472.1 μs |  1.00 |    0.00 | 1367.1875 |  15.6250 |  15.6250 |  669.1 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,110.6 μs | 109.67 μs | 72.54 μs | 5,133.1 μs |  1.14 |    0.02 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,492.4 μs |  30.52 μs | 20.19 μs | 4,485.5 μs |  1.00 |    0.01 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
