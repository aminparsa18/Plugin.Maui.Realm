```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                   | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0   | Gen1   | Gen2   | Allocated | Alloc Ratio |
|----------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + Count&#39;       | 1000  |  18.37 μs |  0.605 μs |  0.400 μs |  18.34 μs |  1.00 |    0.03 | 7.3547 | 0.3967 | 0.3967 |    3850 B |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + Count&#39;    | 1000  |  54.00 μs |  1.066 μs |  0.705 μs |  54.13 μs |  2.94 |    0.07 | 4.2725 |      - |      - |    2128 B |        0.55 |
| &#39;Microsoft.Data.Sqlite: SELECT COUNT(*)&#39; | 1000  |  50.60 μs |  0.328 μs |  0.217 μs |  50.60 μs |  2.76 |    0.06 | 1.6479 |      - |      - |     840 B |        0.22 |
|                                          |       |           |           |           |           |       |         |        |        |        |           |             |
| &#39;Plugin.Maui.Realm: Where + Count&#39;       | 10000 |  26.96 μs |  0.809 μs |  0.535 μs |  26.67 μs |  1.00 |    0.03 | 7.4463 | 0.2747 | 0.2747 |    3849 B |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + Count&#39;    | 10000 | 684.17 μs | 29.901 μs | 19.778 μs | 672.64 μs | 25.39 |    0.85 | 3.9063 |      - |      - |    2132 B |        0.55 |
| &#39;Microsoft.Data.Sqlite: SELECT COUNT(*)&#39; | 10000 | 691.49 μs | 34.442 μs | 22.781 μs | 690.67 μs | 25.66 |    0.94 | 0.9766 |      - |      - |     844 B |        0.22 |
