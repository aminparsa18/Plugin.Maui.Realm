```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                           | Rows  | Mean     | Error     | StdDev    | Median   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------------------------- |------ |---------:|----------:|----------:|---------:|------:|--------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 1000  | 2.454 ms | 0.1165 ms | 0.0771 ms | 2.473 ms |  1.00 |    0.04 |      - |     655 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 1000  | 1.206 ms | 0.0382 ms | 0.0253 ms | 1.209 ms |  0.49 |    0.02 |      - |     444 B |        0.68 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 1000  | 1.225 ms | 0.0291 ms | 0.0193 ms | 1.220 ms |  0.50 |    0.02 | 1.9531 |    1100 B |        1.68 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 10000 | 3.062 ms | 0.4750 ms | 0.3142 ms | 3.121 ms |  1.01 |    0.14 |      - |     655 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 10000 | 1.121 ms | 0.2337 ms | 0.1545 ms | 1.173 ms |  0.37 |    0.06 |      - |     444 B |        0.68 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 10000 | 1.134 ms | 0.2243 ms | 0.1484 ms | 1.185 ms |  0.37 |    0.06 | 1.9531 |    1100 B |        1.68 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 1000  | 2.607 ms | 0.0447 ms | 0.0296 ms | 2.610 ms |  1.00 |    0.02 |      - |     492 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 1000  | 1.249 ms | 0.0275 ms | 0.0182 ms | 1.249 ms |  0.48 |    0.01 | 3.9063 |    2572 B |        5.23 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 10000 | 2.358 ms | 0.1814 ms | 0.1200 ms | 2.409 ms |  1.00 |    0.07 |      - |     492 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 10000 | 1.051 ms | 0.3156 ms | 0.2087 ms | 1.090 ms |  0.45 |    0.09 | 3.9063 |    2572 B |        5.23 |
