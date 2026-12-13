```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                            | Encrypted | Mean          | Error       | StdDev      | Median        | Gen0      | Gen1     | Gen2     | Allocated |
|-------------------------------------------------- |---------- |--------------:|------------:|------------:|--------------:|----------:|---------:|---------:|----------:|
| &#39;Load all rows + read all columns&#39;                | False     | 22,948.371 μs | 610.3406 μs | 403.7025 μs | 22,906.370 μs | 9531.2500 | 375.0000 | 375.0000 | 4963016 B |
|                                                   |           |               |             |             |               |           |          |          |           |
| &#39;Load all rows + read all columns&#39;                | True      | 26,264.823 μs | 783.1321 μs | 517.9934 μs | 26,280.301 μs | 9531.2500 | 312.5000 | 312.5000 | 4963029 B |
|                                                   |           |               |             |             |               |           |          |          |           |
| &#39;Filter + order + read all columns of the result&#39; | False     |  4,109.448 μs |  55.8243 μs |  36.9243 μs |  4,114.699 μs | 1398.4375 |  54.6875 |  54.6875 |  718974 B |
|                                                   |           |               |             |             |               |           |          |          |           |
| &#39;Filter + order + read all columns of the result&#39; | True      |  4,726.073 μs |  30.9461 μs |  20.4690 μs |  4,729.363 μs | 1390.6250 |  54.6875 |  54.6875 |  718974 B |
|                                                   |           |               |             |             |               |           |          |          |           |
| &#39;Find by key + read all columns&#39;                  | False     |      2.798 μs |   0.0523 μs |   0.0346 μs |      2.799 μs |    0.9961 |   0.0146 |   0.0146 |     488 B |
|                                                   |           |               |             |             |               |           |          |          |           |
| &#39;Find by key + read all columns&#39;                  | True      |      3.207 μs |   0.1012 μs |   0.0669 μs |      3.210 μs |    0.9961 |   0.0146 |   0.0146 |     488 B |
|                                                   |           |               |             |             |               |           |          |          |           |
| &#39;Write one row and commit&#39;                        | False     |  2,765.760 μs | 346.1880 μs | 181.0630 μs |  2,834.504 μs |         - |        - |        - |    1023 B |
|                                                   |           |               |             |             |               |           |          |          |           |
| &#39;Write one row and commit&#39;                        | True      |  5,218.544 μs | 542.4067 μs | 358.7684 μs |  5,344.229 μs |         - |        - |        - |     999 B |
