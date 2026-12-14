```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.142 μs | 0.0636 μs | 0.0420 μs |  2.150 μs |  1.00 |    0.03 |  1.0059 | 0.0122 | 0.0122 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 32.690 μs | 1.8550 μs | 1.2270 μs | 32.877 μs | 15.27 |    0.62 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  5.854 μs | 0.2699 μs | 0.1785 μs |  5.930 μs |  2.73 |    0.09 |  2.0410 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.360 μs | 0.0188 μs | 0.0124 μs |  2.359 μs |  1.00 |    0.01 |  1.0034 | 0.0073 | 0.0073 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 34.835 μs | 1.4373 μs | 0.9507 μs | 35.242 μs | 14.76 |    0.39 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  6.313 μs | 0.3425 μs | 0.2266 μs |  6.450 μs |  2.68 |    0.09 |  2.0313 |      - |      - |     998 B |        2.05 |
