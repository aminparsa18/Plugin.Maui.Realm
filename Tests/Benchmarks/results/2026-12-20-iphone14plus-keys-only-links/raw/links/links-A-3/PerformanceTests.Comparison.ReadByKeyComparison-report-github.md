```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.764 μs | 0.0214 μs | 0.0142 μs |  2.763 μs |  1.00 |    0.01 |  0.9912 | 0.0195 | 0.0195 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 38.098 μs | 1.2853 μs | 0.8501 μs | 37.790 μs | 13.78 |    0.30 | 14.9219 |      - |      - |    7456 B |       14.79 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  6.975 μs | 0.0273 μs | 0.0180 μs |  6.973 μs |  2.52 |    0.01 |  2.0410 |      - |      - |     998 B |        1.98 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.937 μs | 0.0518 μs | 0.0342 μs |  2.934 μs |  1.00 |    0.02 |  1.0059 | 0.0098 | 0.0098 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 38.577 μs | 0.5881 μs | 0.3890 μs | 38.748 μs | 13.14 |    0.19 | 14.9219 |      - |      - |    7457 B |       14.80 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  7.060 μs | 0.0258 μs | 0.0171 μs |  7.058 μs |  2.40 |    0.03 |  2.0313 |      - |      - |     998 B |        1.98 |
