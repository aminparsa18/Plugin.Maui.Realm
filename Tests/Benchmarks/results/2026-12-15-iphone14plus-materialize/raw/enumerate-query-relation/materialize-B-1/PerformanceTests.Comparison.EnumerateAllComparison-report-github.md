```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.036 ms | 0.0436 ms | 0.0288 ms |  1.035 ms |  1.00 |    0.04 |  297.8516 |   50.7813 |   50.7813 |  157.97 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.679 ms | 0.1027 ms | 0.0679 ms |  2.718 ms |  2.59 |    0.09 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.448 ms | 0.1163 ms | 0.0769 ms |  2.492 ms |  2.36 |    0.10 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.199 ms | 0.1230 ms | 0.0813 ms | 11.215 ms |  1.00 |    0.01 | 2765.6250 |  328.1250 |  328.1250 | 1565.77 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 27.805 ms | 1.4030 ms | 0.9280 ms | 27.793 ms |  2.48 |    0.08 | 7218.7500 | 1093.7500 | 1093.7500 | 4253.53 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.358 ms | 1.1839 ms | 0.7831 ms | 25.710 ms |  2.26 |    0.07 | 7281.2500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.302 ms | 0.0311 ms | 0.0185 ms |  2.301 ms |  1.00 |    0.01 |  937.5000 |   58.5938 |   58.5938 |  486.22 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.927 ms | 0.1174 ms | 0.0777 ms |  2.962 ms |  1.27 |    0.03 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.905 ms | 0.0196 ms | 0.0130 ms |  2.901 ms |  1.26 |    0.01 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 25.199 ms | 0.2889 ms | 0.1719 ms | 25.217 ms |  1.00 |    0.01 | 9500.0000 |  312.5000 |  312.5000 | 4847.06 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 30.651 ms | 0.2163 ms | 0.1287 ms | 30.654 ms |  1.22 |    0.01 | 7281.2500 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 27.931 ms | 0.1636 ms | 0.0974 ms | 27.909 ms |  1.11 |    0.01 | 7718.7500 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
