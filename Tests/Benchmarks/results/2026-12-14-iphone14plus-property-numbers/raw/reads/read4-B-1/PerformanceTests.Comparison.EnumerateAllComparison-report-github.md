```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.042 ms | 0.0343 ms | 0.0227 ms |  1.045 ms |  1.00 |    0.03 |  298.8281 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.595 ms | 0.0081 ms | 0.0042 ms |  2.594 ms |  2.49 |    0.05 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.401 ms | 0.0963 ms | 0.0637 ms |  2.359 ms |  2.30 |    0.08 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.030 ms | 0.1458 ms | 0.0964 ms | 11.041 ms |  1.00 |    0.01 | 2921.8750 |  312.5000 |  312.5000 | 1565.67 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 27.264 ms | 1.1419 ms | 0.7553 ms | 27.271 ms |  2.47 |    0.07 | 7218.7500 | 1093.7500 | 1093.7500 | 4253.53 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 24.876 ms | 1.0165 ms | 0.6723 ms | 24.988 ms |  2.26 |    0.06 | 7281.2500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.274 ms | 0.0211 ms | 0.0139 ms |  2.276 ms |  1.00 |    0.01 |  937.5000 |   58.5938 |   58.5938 |  486.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.814 ms | 0.1123 ms | 0.0743 ms |  2.773 ms |  1.24 |    0.03 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.825 ms | 0.0622 ms | 0.0411 ms |  2.836 ms |  1.24 |    0.02 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 24.760 ms | 0.2715 ms | 0.1616 ms | 24.781 ms |  1.00 |    0.01 | 9500.0000 |  343.7500 |  343.7500 | 4847.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 30.953 ms | 0.1604 ms | 0.1061 ms | 30.959 ms |  1.25 |    0.01 | 7312.5000 | 1062.5000 | 1062.5000 |  4253.4 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 28.374 ms | 0.2017 ms | 0.1334 ms | 28.383 ms |  1.15 |    0.01 | 7812.5000 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
