```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.065 ms | 0.0314 ms | 0.0208 ms |  1.067 ms |  1.00 |    0.03 |  297.8516 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.647 ms | 0.1080 ms | 0.0714 ms |  2.645 ms |  2.49 |    0.08 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.330 ms | 0.0109 ms | 0.0057 ms |  2.331 ms |  2.19 |    0.04 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 10.943 ms | 0.0642 ms | 0.0382 ms | 10.931 ms |  1.00 |    0.00 | 2984.3750 |  328.1250 |  328.1250 | 1565.74 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 27.092 ms | 1.3309 ms | 0.8803 ms | 27.103 ms |  2.48 |    0.08 | 7250.0000 | 1093.7500 | 1093.7500 | 4253.53 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.048 ms | 0.9317 ms | 0.6162 ms | 25.336 ms |  2.29 |    0.05 | 7281.2500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.235 ms | 0.0217 ms | 0.0129 ms |  2.235 ms |  1.00 |    0.01 |  937.5000 |   58.5938 |   58.5938 |  486.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.911 ms | 0.1662 ms | 0.1099 ms |  2.896 ms |  1.30 |    0.05 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.796 ms | 0.0091 ms | 0.0060 ms |  2.796 ms |  1.25 |    0.01 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 24.680 ms | 0.1992 ms | 0.1186 ms | 24.687 ms |  1.00 |    0.01 | 9531.2500 |  312.5000 |  312.5000 | 4847.05 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 30.470 ms | 0.0799 ms | 0.0475 ms | 30.479 ms |  1.23 |    0.01 | 7281.2500 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 27.681 ms | 0.0679 ms | 0.0449 ms | 27.670 ms |  1.12 |    0.01 | 7843.7500 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
