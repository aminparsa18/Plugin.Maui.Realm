```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                   | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0    | Allocated | Alloc Ratio |
|--------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|--------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: open + Find + close&#39;                 | 1000  |   746.1 μs | 18.97 μs | 12.55 μs |   747.0 μs |  1.00 |    0.02 | 14.6484 |   7.19 KB |        1.00 |
| &#39;Plugin.Maui.Realm (encrypted): open + Find + close&#39;     | 1000  |   847.0 μs | 11.33 μs |  6.74 μs |   848.6 μs |  1.14 |    0.02 | 14.6484 |   7.22 KB |        1.00 |
| &#39;sqlite-net-pcl: open + PRAGMAs + Find + close&#39;          | 1000  |   917.0 μs | 10.92 μs |  7.22 μs |   917.8 μs |  1.23 |    0.02 | 22.4609 |  11.18 KB |        1.55 |
| &#39;Microsoft.Data.Sqlite: open + PRAGMAs + SELECT + close&#39; | 1000  |   919.6 μs |  6.10 μs |  3.63 μs |   920.2 μs |  1.23 |    0.02 | 14.6484 |   7.33 KB |        1.02 |
|                                                          |       |            |          |          |            |       |         |         |           |             |
| &#39;Plugin.Maui.Realm: open + Find + close&#39;                 | 10000 |   850.2 μs |  9.31 μs |  4.87 μs |   850.7 μs |  1.00 |    0.01 | 14.6484 |   7.19 KB |        1.00 |
| &#39;Plugin.Maui.Realm (encrypted): open + Find + close&#39;     | 10000 |   917.5 μs |  8.84 μs |  5.85 μs |   918.2 μs |  1.08 |    0.01 | 14.6484 |   7.22 KB |        1.00 |
| &#39;sqlite-net-pcl: open + PRAGMAs + Find + close&#39;          | 10000 | 1,010.3 μs | 42.38 μs | 28.03 μs | 1,027.0 μs |  1.19 |    0.03 | 22.4609 |  11.18 KB |        1.55 |
| &#39;Microsoft.Data.Sqlite: open + PRAGMAs + SELECT + close&#39; | 10000 | 1,051.5 μs | 31.37 μs | 20.75 μs | 1,059.1 μs |  1.24 |    0.02 | 13.6719 |   7.33 KB |        1.02 |
