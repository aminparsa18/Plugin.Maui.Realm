```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.252 μs | 0.0071 μs | 0.0042 μs |  2.252 μs |  1.00 |    0.00 |  1.0156 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 39.162 μs | 0.2612 μs | 0.1728 μs | 39.116 μs | 17.39 |    0.08 | 14.9219 |    7456 B |       14.79 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  6.936 μs | 0.0236 μs | 0.0156 μs |  6.934 μs |  3.08 |    0.01 |  2.0410 |     998 B |        1.98 |
|                                              |       |           |           |           |           |       |         |         |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.416 μs | 0.0280 μs | 0.0185 μs |  2.410 μs |  1.00 |    0.01 |  1.0205 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 39.563 μs | 0.1811 μs | 0.1198 μs | 39.584 μs | 16.38 |    0.13 | 14.9219 |    7457 B |       14.80 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  7.114 μs | 0.0204 μs | 0.0121 μs |  7.111 μs |  2.94 |    0.02 |  2.0410 |     998 B |        1.98 |
