```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                           | Rows  | Mean     | Error     | StdDev    | Median   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------------------------- |------ |---------:|----------:|----------:|---------:|------:|--------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 1000  | 2.436 ms | 0.0654 ms | 0.0389 ms | 2.450 ms |  1.00 |    0.02 |      - |     655 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 1000  | 1.056 ms | 0.2484 ms | 0.1643 ms | 1.109 ms |  0.43 |    0.06 |      - |     444 B |        0.68 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 1000  | 1.081 ms | 0.1302 ms | 0.0861 ms | 1.108 ms |  0.44 |    0.03 |      - |    1111 B |        1.70 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 10000 | 3.087 ms | 0.7643 ms | 0.5055 ms | 3.248 ms |  1.03 |    0.27 |      - |     655 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 10000 | 1.078 ms | 0.2185 ms | 0.1445 ms | 1.136 ms |  0.36 |    0.09 |      - |     444 B |        0.68 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 10000 | 1.097 ms | 0.2580 ms | 0.1706 ms | 1.158 ms |  0.37 |    0.10 | 1.9531 |    1099 B |        1.68 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 1000  | 2.437 ms | 0.2122 ms | 0.1403 ms | 2.493 ms |  1.00 |    0.08 |      - |     503 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 1000  | 1.084 ms | 0.2591 ms | 0.1714 ms | 1.144 ms |  0.45 |    0.07 | 3.9063 |    2572 B |        5.11 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 10000 | 2.224 ms | 0.3827 ms | 0.2532 ms | 2.339 ms |  1.01 |    0.16 |      - |     492 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 10000 | 1.193 ms | 0.0321 ms | 0.0212 ms | 1.196 ms |  0.54 |    0.06 | 3.9063 |    2572 B |        5.23 |
