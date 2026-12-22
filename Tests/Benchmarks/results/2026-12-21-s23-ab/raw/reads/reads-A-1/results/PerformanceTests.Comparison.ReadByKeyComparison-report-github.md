```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.15 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  6.536 μs | 0.0681 μs | 0.0405 μs |  6.537 μs |  1.00 |    0.01 | 0.1172 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 63.940 μs | 0.1770 μs | 0.1170 μs | 63.942 μs |  9.78 |    0.06 | 1.7969 |    7457 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  | 15.144 μs | 0.0510 μs | 0.0337 μs | 15.136 μs |  2.32 |    0.01 | 0.2344 |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  6.631 μs | 0.0978 μs | 0.0582 μs |  6.646 μs |  1.00 |    0.01 | 0.1172 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 64.119 μs | 0.2572 μs | 0.1701 μs | 64.175 μs |  9.67 |    0.08 | 1.7969 |    7457 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 | 15.225 μs | 0.0894 μs | 0.0532 μs | 15.211 μs |  2.30 |    0.02 | 0.2344 |     998 B |        2.05 |
