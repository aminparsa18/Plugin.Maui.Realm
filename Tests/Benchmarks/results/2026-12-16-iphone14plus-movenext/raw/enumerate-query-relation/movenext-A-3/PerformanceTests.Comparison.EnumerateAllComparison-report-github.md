```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.072 ms | 0.1108 ms | 0.0733 ms |  1.082 ms |  1.00 |    0.09 |  297.8516 |   50.7813 |   50.7813 |  158.01 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.852 ms | 0.1313 ms | 0.0869 ms |  2.891 ms |  2.67 |    0.19 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.67 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.577 ms | 0.1087 ms | 0.0719 ms |  2.568 ms |  2.41 |    0.17 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 10.783 ms | 0.3022 ms | 0.1999 ms | 10.728 ms |  1.00 |    0.02 | 2953.1250 |  328.1250 |  328.1250 | 1565.78 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 28.541 ms | 1.5612 ms | 1.0326 ms | 29.211 ms |  2.65 |    0.10 | 7250.0000 | 1093.7500 | 1093.7500 | 4253.53 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.547 ms | 1.4502 ms | 0.9592 ms | 24.857 ms |  2.37 |    0.09 | 7281.2500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.308 ms | 0.0801 ms | 0.0530 ms |  2.333 ms |  1.00 |    0.03 |  937.5000 |   58.5938 |   58.5938 |  486.27 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  3.018 ms | 0.0438 ms | 0.0289 ms |  3.029 ms |  1.31 |    0.03 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.920 ms | 0.0054 ms | 0.0036 ms |  2.919 ms |  1.27 |    0.03 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 24.180 ms | 0.2294 ms | 0.1517 ms | 24.146 ms |  1.00 |    0.01 | 9531.2500 |  281.2500 |  281.2500 | 4846.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 31.730 ms | 0.1587 ms | 0.1050 ms | 31.735 ms |  1.31 |    0.01 | 7281.2500 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 29.075 ms | 0.0646 ms | 0.0385 ms | 29.077 ms |  1.20 |    0.01 | 7843.7500 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
