```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  4.562 μs | 0.0088 μs | 0.0058 μs |  4.563 μs |  1.00 |    0.00 | 0.1221 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 63.341 μs | 0.2547 μs | 0.1515 μs | 63.323 μs | 13.89 |    0.04 | 1.7969 |    7457 B |       14.80 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  | 14.695 μs | 0.0931 μs | 0.0554 μs | 14.708 μs |  3.22 |    0.01 | 0.2344 |     998 B |        1.98 |
|                                              |       |           |           |           |           |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  4.642 μs | 0.0120 μs | 0.0079 μs |  4.641 μs |  1.00 |    0.00 | 0.1221 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 63.378 μs | 0.1138 μs | 0.0753 μs | 63.393 μs | 13.65 |    0.03 | 1.7969 |    7457 B |       14.80 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 | 14.744 μs | 0.1544 μs | 0.1021 μs | 14.705 μs |  3.18 |    0.02 | 0.2344 |     998 B |        1.98 |
