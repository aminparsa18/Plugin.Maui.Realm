```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.864 μs | 0.0380 μs | 0.0251 μs |  2.868 μs |  1.00 |    0.01 |  0.9961 | 0.0195 | 0.0195 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 37.588 μs | 0.0600 μs | 0.0397 μs | 37.581 μs | 13.13 |    0.11 | 14.9219 |      - |      - |    7457 B |       14.80 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  6.929 μs | 0.0129 μs | 0.0085 μs |  6.928 μs |  2.42 |    0.02 |  2.0313 |      - |      - |     998 B |        1.98 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.967 μs | 0.0397 μs | 0.0263 μs |  2.961 μs |  1.00 |    0.01 |  1.0059 | 0.0098 | 0.0098 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 38.411 μs | 0.4814 μs | 0.3184 μs | 38.529 μs | 12.95 |    0.15 | 14.9219 |      - |      - |    7457 B |       14.80 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  7.129 μs | 0.0518 μs | 0.0343 μs |  7.129 μs |  2.40 |    0.02 |  2.0313 |      - |      - |     998 B |        1.98 |
