```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.069 ms | 0.0421 ms | 0.0279 ms |  1.071 ms |  1.00 |    0.04 |  298.8281 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.698 ms | 0.1123 ms | 0.0742 ms |  2.741 ms |  2.53 |    0.09 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.463 ms | 0.1055 ms | 0.0698 ms |  2.510 ms |  2.31 |    0.08 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.173 ms | 0.1373 ms | 0.0908 ms | 11.173 ms |  1.00 |    0.01 | 2765.6250 |  328.1250 |  328.1250 | 1565.68 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 27.834 ms | 1.4350 ms | 0.9492 ms | 28.444 ms |  2.49 |    0.08 | 7312.5000 | 1062.5000 | 1062.5000 | 4253.36 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 24.994 ms | 1.0889 ms | 0.7202 ms | 24.590 ms |  2.24 |    0.06 | 7312.5000 | 1062.5000 | 1062.5000 |  4247.3 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.305 ms | 0.0326 ms | 0.0216 ms |  2.305 ms |  1.00 |    0.01 |  945.3125 |   50.7813 |   50.7813 |  486.17 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.912 ms | 0.1418 ms | 0.0938 ms |  2.970 ms |  1.26 |    0.04 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.899 ms | 0.0207 ms | 0.0123 ms |  2.899 ms |  1.26 |    0.01 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 25.197 ms | 0.1407 ms | 0.0837 ms | 25.209 ms |  1.00 |    0.00 | 9531.2500 |  312.5000 |  312.5000 | 4847.05 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 30.971 ms | 0.1388 ms | 0.0918 ms | 30.964 ms |  1.23 |    0.01 | 7250.0000 | 1062.5000 | 1062.5000 |  4253.4 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 28.058 ms | 0.1361 ms | 0.0900 ms | 28.056 ms |  1.11 |    0.00 | 7812.5000 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
