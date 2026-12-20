```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.223 μs | 0.0090 μs | 0.0060 μs |  2.222 μs |  1.00 |    0.00 |  1.0132 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 39.014 μs | 0.8081 μs | 0.5345 μs | 39.104 μs | 17.55 |    0.23 | 14.9609 |    7456 B |       14.79 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  6.971 μs | 0.0354 μs | 0.0234 μs |  6.978 μs |  3.14 |    0.01 |  2.0410 |     998 B |        1.98 |
|                                              |       |           |           |           |           |       |         |         |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.372 μs | 0.0450 μs | 0.0297 μs |  2.387 μs |  1.00 |    0.02 |  1.0181 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 38.980 μs | 0.2754 μs | 0.1821 μs | 38.954 μs | 16.43 |    0.21 | 14.8828 |    7456 B |       14.79 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  7.032 μs | 0.0390 μs | 0.0258 μs |  7.033 μs |  2.96 |    0.04 |  2.0313 |     998 B |        1.98 |
