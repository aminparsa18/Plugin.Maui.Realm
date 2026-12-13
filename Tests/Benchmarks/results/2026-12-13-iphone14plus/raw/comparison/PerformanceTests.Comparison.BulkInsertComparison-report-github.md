```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  InvocationCount=1  IterationCount=10  
UnrollFactor=1  WarmupCount=3  

```
| Method                | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0       | Allocated   | Alloc Ratio |
|---------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-----------:|------------:|------------:|
| Plugin.Maui.Realm     | 1000  |  7.714 ms | 0.2910 ms | 0.1731 ms |  7.698 ms |  1.00 |    0.03 |          - |   438.94 KB |        1.00 |
| sqlite-net-pcl        | 1000  |  5.166 ms | 0.2762 ms | 0.1827 ms |  5.183 ms |  0.67 |    0.03 |          - |   325.34 KB |        0.74 |
| Microsoft.Data.Sqlite | 1000  |  7.010 ms | 0.1901 ms | 0.1257 ms |  7.042 ms |  0.91 |    0.02 |  2000.0000 |  1014.78 KB |        2.31 |
|                       |       |           |           |           |           |       |         |            |             |             |
| Plugin.Maui.Realm     | 10000 | 43.479 ms | 0.8924 ms | 0.5311 ms | 43.410 ms |  1.00 |    0.02 |  9000.0000 |  4380.66 KB |        1.00 |
| sqlite-net-pcl        | 10000 | 28.263 ms | 3.6264 ms | 2.3986 ms | 27.127 ms |  0.65 |    0.05 |  6000.0000 |  3208.15 KB |        0.73 |
| Microsoft.Data.Sqlite | 10000 | 44.202 ms | 3.9513 ms | 2.6135 ms | 42.882 ms |  1.02 |    0.06 | 20000.0000 | 10085.09 KB |        2.30 |
