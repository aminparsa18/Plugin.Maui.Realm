```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   470.0 μs |  8.14 μs |  5.38 μs |   468.9 μs |  1.00 |    0.02 |  131.8359 |   2.4414 |   2.4414 |  64.91 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   444.8 μs |  6.77 μs |  4.48 μs |   444.7 μs |  0.95 |    0.01 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   395.0 μs |  2.12 μs |  1.26 μs |   394.9 μs |  0.84 |    0.01 |   81.0547 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,756.3 μs | 67.71 μs | 44.78 μs | 4,751.5 μs |  1.00 |    0.01 | 1367.1875 |  15.6250 |  15.6250 | 669.08 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,210.4 μs | 40.46 μs | 26.76 μs | 5,210.3 μs |  1.10 |    0.01 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,629.4 μs | 20.25 μs | 13.40 μs | 4,628.8 μs |  0.97 |    0.01 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
