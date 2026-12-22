```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  4.860 μs | 0.0108 μs | 0.0071 μs |  4.862 μs |  1.00 |    0.00 | 0.1221 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 67.920 μs | 0.3731 μs | 0.2468 μs | 67.857 μs | 13.98 |    0.05 | 1.7969 |    7457 B |       14.80 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  | 16.241 μs | 0.0478 μs | 0.0316 μs | 16.237 μs |  3.34 |    0.01 | 0.2344 |     998 B |        1.98 |
|                                              |       |           |           |           |           |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  4.948 μs | 0.0086 μs | 0.0057 μs |  4.949 μs |  1.00 |    0.00 | 0.1172 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 70.445 μs | 3.3418 μs | 2.2104 μs | 70.497 μs | 14.24 |    0.43 | 1.7969 |    7457 B |       14.80 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 | 17.196 μs | 0.1270 μs | 0.0664 μs | 17.206 μs |  3.47 |    0.01 | 0.2344 |     998 B |        1.98 |
