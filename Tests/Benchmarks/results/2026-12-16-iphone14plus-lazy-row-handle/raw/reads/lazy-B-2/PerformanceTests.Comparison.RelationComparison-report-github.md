```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   393.3 μs |  3.06 μs |  2.02 μs |   392.7 μs |  1.00 |    0.01 |  138.6719 |   2.4414 |   2.4414 |  68.79 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   448.3 μs |  1.58 μs |  0.94 μs |   448.6 μs |  1.14 |    0.01 |  100.5859 |   0.4883 |   0.4883 |  48.41 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   396.6 μs |  2.08 μs |  1.38 μs |   396.3 μs |  1.01 |    0.01 |   80.5664 |        - |        - |   38.6 KB |        0.56 |
|                                                         |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,080.6 μs | 63.84 μs | 42.23 μs | 4,089.2 μs |  1.00 |    0.01 | 1453.1250 |  15.6250 |  15.6250 |  715.1 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,354.1 μs | 51.86 μs | 34.30 μs | 5,353.6 μs |  1.31 |    0.02 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.66 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,664.2 μs | 31.54 μs | 20.86 μs | 4,654.4 μs |  1.14 |    0.01 |  914.0625 |        - |        - | 438.99 KB |        0.61 |
