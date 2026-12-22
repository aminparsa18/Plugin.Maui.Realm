```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|---------:|---------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.178 ms | 0.0098 ms | 0.0065 ms |  1.180 ms |  1.00 |    0.01 |   48.8281 |   9.7656 |   9.7656 |  173.27 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  5.840 ms | 0.0278 ms | 0.0166 ms |  5.845 ms |  4.96 |    0.03 |  117.1875 |  23.4375 |  23.4375 |  421.77 KB |        2.43 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  6.136 ms | 0.0458 ms | 0.0273 ms |  6.148 ms |  5.21 |    0.04 |  117.1875 |  23.4375 |  23.4375 |  415.71 KB |        2.40 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.255 ms | 0.0941 ms | 0.0622 ms | 11.257 ms |  1.00 |    0.01 |  406.2500 |  78.1250 |  78.1250 |  1720.6 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 58.094 ms | 0.4357 ms | 0.2882 ms | 58.005 ms |  5.16 |    0.04 | 1111.1111 | 222.2222 | 222.2222 | 4249.41 KB |        2.47 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 61.382 ms | 0.4005 ms | 0.2095 ms | 61.420 ms |  5.45 |    0.03 | 1111.1111 | 222.2222 | 222.2222 | 4243.34 KB |        2.47 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  4.355 ms | 0.0225 ms | 0.0134 ms |  4.356 ms |  1.00 |    0.00 |  125.0000 |   7.8125 |   7.8125 |  501.48 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  5.874 ms | 0.0306 ms | 0.0203 ms |  5.870 ms |  1.35 |    0.01 |  117.1875 |  23.4375 |  23.4375 |  421.81 KB |        0.84 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  6.181 ms | 0.0395 ms | 0.0262 ms |  6.188 ms |  1.42 |    0.01 |  117.1875 |  23.4375 |  23.4375 |  415.75 KB |        0.83 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 43.949 ms | 0.1726 ms | 0.1142 ms | 43.959 ms |  1.00 |    0.00 | 1166.6667 |  83.3333 |  83.3333 | 5002.27 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 58.362 ms | 0.2313 ms | 0.1377 ms | 58.351 ms |  1.33 |    0.00 | 1111.1111 | 222.2222 | 222.2222 | 4249.45 KB |        0.85 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 58.669 ms | 0.2387 ms | 0.1420 ms | 58.649 ms |  1.33 |    0.00 | 1111.1111 | 222.2222 | 222.2222 | 4243.38 KB |        0.85 |
