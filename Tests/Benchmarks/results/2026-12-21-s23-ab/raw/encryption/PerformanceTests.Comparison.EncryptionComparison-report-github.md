```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                            | Encrypted | Mean          | Error       | StdDev      | Median        | Gen0      | Gen1    | Gen2    | Allocated |
|-------------------------------------------------- |---------- |--------------:|------------:|------------:|--------------:|----------:|--------:|--------:|----------:|
| &#39;Load all rows + read all columns&#39;                | False     | 32,546.628 μs | 190.5104 μs | 126.0108 μs | 32,533.035 μs | 1187.5000 | 62.5000 | 62.5000 | 5122140 B |
|                                                   |           |               |             |             |               |           |         |         |           |
| &#39;Load all rows + read all columns&#39;                | True      | 40,278.096 μs | 342.3750 μs | 203.7419 μs | 40,265.541 μs | 1153.8462 | 76.9231 | 76.9231 | 5122303 B |
|                                                   |           |               |             |             |               |           |         |         |           |
| &#39;Filter + order + read all columns of the result&#39; | False     |  6,547.355 μs | 213.5373 μs | 141.2417 μs |  6,469.586 μs |  179.6875 |  7.8125 |  7.8125 |  741200 B |
|                                                   |           |               |             |             |               |           |         |         |           |
| &#39;Filter + order + read all columns of the result&#39; | True      |  8,346.418 μs | 331.8074 μs | 219.4700 μs |  8,469.505 μs |  171.8750 |       - |       - |  741200 B |
|                                                   |           |               |             |             |               |           |         |         |           |
| &#39;Find by key + read all columns&#39;                  | False     |      4.442 μs |   0.0070 μs |   0.0042 μs |      4.443 μs |    0.1221 |       - |       - |     504 B |
|                                                   |           |               |             |             |               |           |         |         |           |
| &#39;Find by key + read all columns&#39;                  | True      |      5.678 μs |   0.0302 μs |   0.0199 μs |      5.678 μs |    0.1172 |       - |       - |     504 B |
|                                                   |           |               |             |             |               |           |         |         |           |
| &#39;Write one row and commit&#39;                        | False     |  2,426.112 μs | 421.8843 μs | 251.0566 μs |  2,384.686 μs |         - |       - |       - |     795 B |
|                                                   |           |               |             |             |               |           |         |         |           |
| &#39;Write one row and commit&#39;                        | True      |  4,935.471 μs | 305.0308 μs | 201.7590 μs |  4,972.886 μs |         - |       - |       - |     806 B |
