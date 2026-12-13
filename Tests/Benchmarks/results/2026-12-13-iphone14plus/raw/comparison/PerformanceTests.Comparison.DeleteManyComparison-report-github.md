```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  InvocationCount=1  IterationCount=10  
UnrollFactor=1  WarmupCount=3  

```
| Method                                    | Rows  | Mean     | Error     | StdDev    | Median   | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------------------------------ |------ |---------:|----------:|----------:|---------:|------:|--------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: RemoveRange(query)&#39;   | 1000  | 4.417 ms | 0.7889 ms | 0.5218 ms | 4.592 ms |  1.01 |    0.17 |   7.16 KB |        1.00 |
| &#39;sqlite-net-pcl: DELETE ... WHERE&#39;        | 1000  | 2.589 ms | 0.4132 ms | 0.2459 ms | 2.693 ms |  0.59 |    0.09 |   4.89 KB |        0.68 |
| &#39;Microsoft.Data.Sqlite: DELETE ... WHERE&#39; | 1000  | 2.430 ms | 0.8273 ms | 0.4923 ms | 2.689 ms |  0.56 |    0.13 |    5.4 KB |        0.75 |
|                                           |       |          |           |           |          |       |         |           |             |
| &#39;Plugin.Maui.Realm: RemoveRange(query)&#39;   | 10000 | 8.967 ms | 1.0235 ms | 0.6091 ms | 8.912 ms |  1.00 |    0.09 |   8.48 KB |        1.00 |
| &#39;sqlite-net-pcl: DELETE ... WHERE&#39;        | 10000 | 7.795 ms | 3.0066 ms | 1.9887 ms | 8.117 ms |  0.87 |    0.22 |   4.89 KB |        0.58 |
| &#39;Microsoft.Data.Sqlite: DELETE ... WHERE&#39; | 10000 | 7.708 ms | 2.8863 ms | 1.9091 ms | 8.063 ms |  0.86 |    0.21 |    5.4 KB |        0.64 |
