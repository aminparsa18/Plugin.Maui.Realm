```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                           | Rows  | Mean     | Error     | StdDev    | Median   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------------------------- |------ |---------:|----------:|----------:|---------:|------:|--------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 1000  | 2.467 ms | 0.0803 ms | 0.0531 ms | 2.472 ms |  1.00 |    0.03 |      - |     655 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 1000  | 1.067 ms | 0.2892 ms | 0.1913 ms | 1.190 ms |  0.43 |    0.07 |      - |     444 B |        0.68 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 1000  | 1.241 ms | 0.0169 ms | 0.0111 ms | 1.242 ms |  0.50 |    0.01 | 1.9531 |    1107 B |        1.69 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 10000 | 3.650 ms | 0.1225 ms | 0.0810 ms | 3.670 ms |  1.00 |    0.03 |      - |     644 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 10000 | 1.185 ms | 0.0434 ms | 0.0287 ms | 1.192 ms |  0.32 |    0.01 |      - |     444 B |        0.69 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 10000 | 1.146 ms | 0.1851 ms | 0.1224 ms | 1.191 ms |  0.31 |    0.03 | 1.9531 |    1100 B |        1.71 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 1000  | 2.562 ms | 0.0564 ms | 0.0373 ms | 2.571 ms |  1.00 |    0.02 |      - |     513 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 1000  | 1.250 ms | 0.0274 ms | 0.0163 ms | 1.250 ms |  0.49 |    0.01 | 3.9063 |    2572 B |        5.01 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 10000 | 2.420 ms | 0.2225 ms | 0.1324 ms | 2.466 ms |  1.00 |    0.08 |      - |     492 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 10000 | 1.215 ms | 0.0500 ms | 0.0331 ms | 1.223 ms |  0.50 |    0.03 | 3.9063 |    2572 B |        5.23 |
