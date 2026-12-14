```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                           | Rows  | Mean     | Error     | StdDev    | Median   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------------------------- |------ |---------:|----------:|----------:|---------:|------:|--------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 1000  | 2.484 ms | 0.0999 ms | 0.0661 ms | 2.505 ms |  1.00 |    0.04 |      - |     644 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 1000  | 1.196 ms | 0.0295 ms | 0.0195 ms | 1.196 ms |  0.48 |    0.01 |      - |     444 B |        0.69 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 1000  | 1.206 ms | 0.0288 ms | 0.0190 ms | 1.204 ms |  0.49 |    0.01 | 1.9531 |    1100 B |        1.71 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 10000 | 2.783 ms | 0.8642 ms | 0.5716 ms | 2.964 ms |  1.05 |    0.33 |      - |     655 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 10000 | 1.048 ms | 0.2172 ms | 0.1437 ms | 1.134 ms |  0.39 |    0.11 |      - |     444 B |        0.68 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 10000 | 1.163 ms | 0.0514 ms | 0.0340 ms | 1.156 ms |  0.44 |    0.11 | 1.9531 |    1100 B |        1.68 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 1000  | 2.370 ms | 0.3041 ms | 0.2011 ms | 2.434 ms |  1.01 |    0.13 |      - |     503 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 1000  | 1.223 ms | 0.0354 ms | 0.0234 ms | 1.226 ms |  0.52 |    0.05 | 3.9063 |    2572 B |        5.11 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 10000 | 2.135 ms | 0.6368 ms | 0.4212 ms | 2.181 ms |  1.04 |    0.29 |      - |     503 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 10000 | 1.051 ms | 0.2435 ms | 0.1611 ms | 1.099 ms |  0.51 |    0.13 | 3.9063 |    2572 B |        5.11 |
