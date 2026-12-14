```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                           | Rows  | Mean     | Error     | StdDev    | Median   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------------------------- |------ |---------:|----------:|----------:|---------:|------:|--------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 1000  | 2.514 ms | 0.0745 ms | 0.0443 ms | 2.529 ms |  1.00 |    0.02 |      - |     655 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 1000  | 1.209 ms | 0.0219 ms | 0.0130 ms | 1.204 ms |  0.48 |    0.01 |      - |     444 B |        0.68 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 1000  | 1.233 ms | 0.0340 ms | 0.0225 ms | 1.234 ms |  0.49 |    0.01 | 1.9531 |    1100 B |        1.68 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 10000 | 2.293 ms | 0.9094 ms | 0.6015 ms | 2.008 ms |  1.05 |    0.35 |      - |     655 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 10000 | 1.045 ms | 0.2453 ms | 0.1623 ms | 1.109 ms |  0.48 |    0.12 |      - |     444 B |        0.68 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 10000 | 1.214 ms | 0.0244 ms | 0.0145 ms | 1.212 ms |  0.56 |    0.12 | 1.9531 |    1100 B |        1.68 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 1000  | 2.560 ms | 0.0891 ms | 0.0589 ms | 2.576 ms |  1.00 |    0.03 |      - |     503 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 1000  | 1.252 ms | 0.0149 ms | 0.0098 ms | 1.254 ms |  0.49 |    0.01 | 3.9063 |    2572 B |        5.11 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 10000 | 1.983 ms | 0.6833 ms | 0.4519 ms | 1.907 ms |  1.06 |    0.37 |      - |     503 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 10000 | 1.239 ms | 0.0323 ms | 0.0214 ms | 1.241 ms |  0.66 |    0.17 | 3.9063 |    2572 B |        5.11 |
