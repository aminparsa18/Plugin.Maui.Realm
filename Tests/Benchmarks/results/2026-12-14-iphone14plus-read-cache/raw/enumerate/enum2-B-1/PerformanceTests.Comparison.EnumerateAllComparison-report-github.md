```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.069 ms | 0.0349 ms | 0.0231 ms |  1.071 ms |  1.00 |    0.03 |  297.8516 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.678 ms | 0.1091 ms | 0.0721 ms |  2.673 ms |  2.51 |    0.08 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.397 ms | 0.0926 ms | 0.0612 ms |  2.364 ms |  2.24 |    0.07 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.112 ms | 0.0689 ms | 0.0410 ms | 11.094 ms |  1.00 |    0.00 | 2812.5000 |  312.5000 |  312.5000 |  1565.6 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 27.326 ms | 1.2123 ms | 0.8019 ms | 26.852 ms |  2.46 |    0.07 | 7312.5000 | 1125.0000 | 1125.0000 | 4253.69 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 24.760 ms | 1.1589 ms | 0.7665 ms | 24.752 ms |  2.23 |    0.07 | 7281.2500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.425 ms | 0.1055 ms | 0.0698 ms |  2.406 ms |  1.00 |    0.04 |  941.4063 |   58.5938 |   58.5938 |  486.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.914 ms | 0.1290 ms | 0.0854 ms |  2.855 ms |  1.20 |    0.05 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.813 ms | 0.0103 ms | 0.0068 ms |  2.815 ms |  1.16 |    0.03 |  796.8750 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 26.212 ms | 0.2402 ms | 0.1429 ms | 26.153 ms |  1.00 |    0.01 | 9531.2500 |  312.5000 |  312.5000 | 4847.05 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 29.992 ms | 0.1507 ms | 0.0996 ms | 30.030 ms |  1.14 |    0.01 | 7218.7500 | 1125.0000 | 1125.0000 | 4253.73 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 27.548 ms | 0.2392 ms | 0.1582 ms | 27.573 ms |  1.05 |    0.01 | 7812.5000 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
