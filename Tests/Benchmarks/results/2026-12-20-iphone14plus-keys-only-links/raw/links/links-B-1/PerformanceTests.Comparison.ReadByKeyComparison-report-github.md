```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.266 μs | 0.0118 μs | 0.0070 μs |  2.264 μs |  1.00 |    0.00 |  1.0132 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 39.492 μs | 0.6134 μs | 0.4058 μs | 39.489 μs | 17.43 |    0.18 | 14.9609 |    7456 B |       14.79 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  7.092 μs | 0.0229 μs | 0.0151 μs |  7.094 μs |  3.13 |    0.01 |  2.0410 |     998 B |        1.98 |
|                                              |       |           |           |           |           |       |         |         |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.401 μs | 0.0072 μs | 0.0038 μs |  2.401 μs |  1.00 |    0.00 |  1.0181 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 39.497 μs | 0.1616 μs | 0.1069 μs | 39.493 μs | 16.45 |    0.05 | 14.9219 |    7456 B |       14.79 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  7.218 μs | 0.0168 μs | 0.0100 μs |  7.220 μs |  3.01 |    0.01 |  2.0410 |     998 B |        1.98 |
