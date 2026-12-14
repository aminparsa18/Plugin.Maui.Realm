```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                           | Rows  | Mean     | Error     | StdDev    | Median   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------------------------- |------ |---------:|----------:|----------:|---------:|------:|--------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 1000  | 2.456 ms | 0.0814 ms | 0.0538 ms | 2.455 ms |  1.00 |    0.03 |      - |     655 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 1000  | 1.091 ms | 0.2576 ms | 0.1704 ms | 1.162 ms |  0.44 |    0.07 |      - |     444 B |        0.68 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 1000  | 1.209 ms | 0.0266 ms | 0.0176 ms | 1.207 ms |  0.49 |    0.01 | 1.9531 |    1100 B |        1.68 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 10000 | 2.989 ms | 0.7871 ms | 0.5206 ms | 3.120 ms |  1.04 |    0.29 |      - |     657 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 10000 | 1.128 ms | 0.1155 ms | 0.0764 ms | 1.152 ms |  0.39 |    0.09 |      - |     444 B |        0.68 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 10000 | 1.186 ms | 0.0365 ms | 0.0241 ms | 1.173 ms |  0.41 |    0.09 | 1.9531 |    1100 B |        1.67 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 1000  | 2.302 ms | 0.6122 ms | 0.4049 ms | 2.512 ms |  1.03 |    0.28 |      - |     527 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 1000  | 1.140 ms | 0.0200 ms | 0.0119 ms | 1.139 ms |  0.51 |    0.10 | 3.9063 |    2582 B |        4.90 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 10000 | 2.250 ms | 0.4282 ms | 0.2832 ms | 2.348 ms |  1.02 |    0.19 |      - |     503 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 10000 | 1.206 ms | 0.0455 ms | 0.0301 ms | 1.212 ms |  0.55 |    0.08 | 3.9063 |    2572 B |        5.11 |
