```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.15 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  6.717 μs | 0.2168 μs | 0.1434 μs |  6.670 μs |  1.00 |    0.03 | 0.1172 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 63.849 μs | 0.2313 μs | 0.1377 μs | 63.790 μs |  9.51 |    0.19 | 1.7969 |    7457 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  | 15.194 μs | 0.0449 μs | 0.0297 μs | 15.192 μs |  2.26 |    0.05 | 0.2344 |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  6.807 μs | 0.1214 μs | 0.0803 μs |  6.803 μs |  1.00 |    0.02 | 0.1172 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 64.048 μs | 0.2671 μs | 0.1767 μs | 64.023 μs |  9.41 |    0.11 | 1.7969 |    7457 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 | 15.263 μs | 0.0849 μs | 0.0505 μs | 15.249 μs |  2.24 |    0.03 | 0.2344 |     998 B |        2.05 |
