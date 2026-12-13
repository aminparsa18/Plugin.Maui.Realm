```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  InvocationCount=1  IterationCount=10  
UnrollFactor=1  WarmupCount=3  

```
| Method                                 | Rows  | Mean     | Error     | StdDev    | Median   | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------------------------------- |------ |---------:|----------:|----------:|---------:|------:|--------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find + Remove&#39;     | 1000  | 3.047 ms | 0.8933 ms | 0.5316 ms | 3.104 ms |  1.03 |    0.26 |   4.33 KB |        1.00 |
| &#39;sqlite-net-pcl: Delete by key&#39;        | 1000  | 1.557 ms | 0.4334 ms | 0.2579 ms | 1.643 ms |  0.53 |    0.13 |   4.65 KB |        1.07 |
| &#39;Microsoft.Data.Sqlite: DELETE by key&#39; | 1000  | 1.480 ms | 0.5462 ms | 0.2857 ms | 1.524 ms |  0.50 |    0.13 |   5.06 KB |        1.17 |
|                                        |       |          |           |           |          |       |         |           |             |
| &#39;Plugin.Maui.Realm: Find + Remove&#39;     | 10000 | 3.706 ms | 0.8061 ms | 0.4797 ms | 3.656 ms |  1.02 |    0.19 |   4.98 KB |        1.00 |
| &#39;sqlite-net-pcl: Delete by key&#39;        | 10000 | 1.553 ms | 0.4244 ms | 0.2807 ms | 1.600 ms |  0.43 |    0.09 |   4.65 KB |        0.93 |
| &#39;Microsoft.Data.Sqlite: DELETE by key&#39; | 10000 | 1.704 ms | 0.1881 ms | 0.1244 ms | 1.673 ms |  0.47 |    0.07 |   5.06 KB |        1.02 |
