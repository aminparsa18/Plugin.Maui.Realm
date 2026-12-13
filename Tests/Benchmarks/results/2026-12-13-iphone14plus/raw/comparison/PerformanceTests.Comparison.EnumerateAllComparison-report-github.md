```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.073 ms | 0.0309 ms | 0.0204 ms |  1.071 ms |  1.00 |    0.03 |  296.8750 |   50.7813 |   50.7813 |  157.96 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.639 ms | 0.0148 ms | 0.0077 ms |  2.638 ms |  2.46 |    0.05 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.465 ms | 0.0923 ms | 0.0611 ms |  2.492 ms |  2.30 |    0.07 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.146 ms | 0.0968 ms | 0.0576 ms | 11.161 ms |  1.00 |    0.01 | 2812.5000 |  296.8750 |  296.8750 | 1565.58 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 27.405 ms | 1.4020 ms | 0.9273 ms | 26.870 ms |  2.46 |    0.08 | 7312.5000 | 1093.7500 | 1093.7500 | 4253.53 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.247 ms | 1.1556 ms | 0.7644 ms | 25.571 ms |  2.27 |    0.07 | 7281.2500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.533 ms | 0.0178 ms | 0.0118 ms |  2.539 ms |  1.00 |    0.01 |  937.5000 |   58.5938 |   58.5938 |  486.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.983 ms | 0.1280 ms | 0.0846 ms |  3.022 ms |  1.18 |    0.03 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.831 ms | 0.0132 ms | 0.0087 ms |  2.829 ms |  1.12 |    0.01 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 28.354 ms | 0.6064 ms | 0.4011 ms | 28.237 ms |  1.00 |    0.02 | 9562.5000 |  281.2500 |  281.2500 | 4846.88 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 31.101 ms | 0.2226 ms | 0.1472 ms | 31.057 ms |  1.10 |    0.02 | 7218.7500 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 28.254 ms | 0.1124 ms | 0.0669 ms | 28.255 ms |  1.00 |    0.01 | 7812.5000 |  937.5000 |  937.5000 | 4246.69 KB |        0.88 |
