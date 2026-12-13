```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                           | Rows  | Mean     | Error     | StdDev    | Median   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------------------------- |------ |---------:|----------:|----------:|---------:|------:|--------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 1000  | 2.795 ms | 0.1225 ms | 0.0810 ms | 2.805 ms |  1.00 |    0.04 |      - |     632 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 1000  | 1.340 ms | 0.0222 ms | 0.0147 ms | 1.335 ms |  0.48 |    0.01 |      - |     442 B |        0.70 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 1000  | 1.367 ms | 0.0181 ms | 0.0120 ms | 1.367 ms |  0.49 |    0.01 | 1.9531 |    1098 B |        1.74 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: Find + set property&#39;         | 10000 | 3.708 ms | 1.3555 ms | 0.8067 ms | 4.093 ms |  1.06 |    0.38 |      - |     652 B |        1.00 |
| &#39;sqlite-net-pcl: UPDATE ... SET Priority&#39;        | 10000 | 1.070 ms | 0.4572 ms | 0.3024 ms | 1.208 ms |  0.31 |    0.12 |      - |     442 B |        0.68 |
| &#39;Microsoft.Data.Sqlite: UPDATE ... SET Priority&#39; | 10000 | 1.366 ms | 0.0257 ms | 0.0170 ms | 1.368 ms |  0.39 |    0.11 | 1.9531 |    1098 B |        1.68 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 1000  | 2.820 ms | 0.0719 ms | 0.0475 ms | 2.815 ms |  1.00 |    0.02 |      - |     501 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 1000  | 1.377 ms | 0.0366 ms | 0.0242 ms | 1.383 ms |  0.49 |    0.01 | 3.9063 |    2570 B |        5.13 |
|                                                  |       |          |           |           |          |       |         |        |           |             |
| &#39;Plugin.Maui.Realm: set property of held object&#39; | 10000 | 2.621 ms | 0.1221 ms | 0.0808 ms | 2.626 ms |  1.00 |    0.04 |      - |     490 B |        1.00 |
| &#39;sqlite-net-pcl: Update(object), all columns&#39;    | 10000 | 1.367 ms | 0.0337 ms | 0.0223 ms | 1.367 ms |  0.52 |    0.02 | 3.9063 |    2570 B |        5.24 |
