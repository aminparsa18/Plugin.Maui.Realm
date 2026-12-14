```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.083 ms | 0.0404 ms | 0.0267 ms |  1.083 ms |  1.00 |    0.03 |  298.8281 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.615 ms | 0.0096 ms | 0.0057 ms |  2.614 ms |  2.42 |    0.06 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.408 ms | 0.1071 ms | 0.0709 ms |  2.365 ms |  2.22 |    0.08 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.264 ms | 0.1548 ms | 0.1024 ms | 11.253 ms |  1.00 |    0.01 | 2875.0000 |  328.1250 |  328.1250 | 1565.69 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 27.291 ms | 1.0590 ms | 0.7005 ms | 26.898 ms |  2.42 |    0.06 | 7218.7500 | 1125.0000 | 1125.0000 | 4253.69 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.214 ms | 1.1129 ms | 0.7361 ms | 25.618 ms |  2.24 |    0.07 | 7281.2500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.565 ms | 0.0204 ms | 0.0135 ms |  2.567 ms |  1.00 |    0.01 |  941.4063 |   54.6875 |   54.6875 |  486.19 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  3.050 ms | 0.0466 ms | 0.0308 ms |  3.060 ms |  1.19 |    0.01 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.868 ms | 0.0076 ms | 0.0050 ms |  2.868 ms |  1.12 |    0.01 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 28.485 ms | 0.2404 ms | 0.1257 ms | 28.518 ms |  1.00 |    0.01 | 9531.2500 |  281.2500 |  281.2500 | 4846.88 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 30.890 ms | 0.1244 ms | 0.0740 ms | 30.854 ms |  1.08 |    0.01 | 7218.7500 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 28.159 ms | 0.0726 ms | 0.0481 ms | 28.163 ms |  0.99 |    0.00 | 7781.2500 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
