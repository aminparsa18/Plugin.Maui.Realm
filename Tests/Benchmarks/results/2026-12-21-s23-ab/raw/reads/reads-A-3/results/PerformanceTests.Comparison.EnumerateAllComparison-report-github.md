```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.15 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|---------:|---------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  3.878 ms | 0.0570 ms | 0.0298 ms |  3.884 ms |  1.00 |    0.01 |   42.9688 |   7.8125 |   7.8125 |  157.74 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  6.554 ms | 0.0163 ms | 0.0097 ms |  6.557 ms |  1.69 |    0.01 |  117.1875 |  23.4375 |  23.4375 |  421.77 KB |        2.67 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  6.915 ms | 0.0217 ms | 0.0143 ms |  6.915 ms |  1.78 |    0.01 |  117.1875 |  23.4375 |  23.4375 |  415.71 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 29.934 ms | 1.8274 ms | 1.0875 ms | 29.668 ms |  1.00 |    0.05 |  375.0000 |  62.5000 |  62.5000 | 1564.46 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 61.458 ms | 0.2673 ms | 0.1768 ms | 61.539 ms |  2.06 |    0.07 | 1111.1111 | 222.2222 | 222.2222 | 4249.41 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 63.630 ms | 0.3497 ms | 0.2313 ms | 63.676 ms |  2.13 |    0.07 | 1000.0000 | 125.0000 | 125.0000 | 4242.91 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  6.434 ms | 0.0451 ms | 0.0298 ms |  6.431 ms |  1.00 |    0.01 |  125.0000 |   7.8125 |   7.8125 |  485.96 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  6.216 ms | 0.0263 ms | 0.0174 ms |  6.211 ms |  0.97 |    0.00 |  117.1875 |  23.4375 |  23.4375 |  421.81 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  6.334 ms | 0.2845 ms | 0.1882 ms |  6.231 ms |  0.98 |    0.03 |  117.1875 |  23.4375 |  23.4375 |  415.75 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 55.561 ms | 0.5588 ms | 0.3696 ms | 55.584 ms |  1.00 |    0.01 | 1100.0000 |        - |        - | 4845.78 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 58.922 ms | 0.5372 ms | 0.3197 ms | 58.773 ms |  1.06 |    0.01 | 1111.1111 | 222.2222 | 222.2222 | 4249.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 62.742 ms | 2.7941 ms | 1.8481 ms | 63.985 ms |  1.13 |    0.03 | 1000.0000 | 125.0000 | 125.0000 | 4242.95 KB |        0.88 |
