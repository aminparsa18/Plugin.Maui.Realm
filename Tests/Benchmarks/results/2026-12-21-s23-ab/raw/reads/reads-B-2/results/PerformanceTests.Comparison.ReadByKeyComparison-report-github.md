```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  4.365 μs | 0.0054 μs | 0.0032 μs |  4.365 μs |  1.00 |    0.00 | 0.1221 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 60.548 μs | 0.3688 μs | 0.2440 μs | 60.582 μs | 13.87 |    0.05 | 1.7969 |    7457 B |       14.80 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  | 14.607 μs | 0.0807 μs | 0.0534 μs | 14.625 μs |  3.35 |    0.01 | 0.2344 |     998 B |        1.98 |
|                                              |       |           |           |           |           |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  4.420 μs | 0.0085 μs | 0.0050 μs |  4.421 μs |  1.00 |    0.00 | 0.1221 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 60.672 μs | 0.3170 μs | 0.2097 μs | 60.646 μs | 13.73 |    0.05 | 1.7969 |    7457 B |       14.80 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 | 14.692 μs | 0.0549 μs | 0.0287 μs | 14.693 μs |  3.32 |    0.01 | 0.2344 |     998 B |        1.98 |
