```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.15 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  7.005 μs | 0.3959 μs | 0.2618 μs |  7.159 μs |  1.00 |    0.05 | 0.1172 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 67.242 μs | 0.2407 μs | 0.1592 μs | 67.247 μs |  9.61 |    0.35 | 1.7969 |    7457 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  | 16.171 μs | 0.1181 μs | 0.0703 μs | 16.182 μs |  2.31 |    0.08 | 0.2344 |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  6.791 μs | 0.0691 μs | 0.0411 μs |  6.811 μs |  1.00 |    0.01 | 0.1172 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 63.484 μs | 0.2637 μs | 0.1379 μs | 63.535 μs |  9.35 |    0.06 | 1.7969 |    7457 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 | 15.272 μs | 0.0701 μs | 0.0464 μs | 15.263 μs |  2.25 |    0.01 | 0.2344 |     998 B |        2.05 |
