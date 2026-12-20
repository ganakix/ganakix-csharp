# NuGet packages (.NET Standard 2.0 build only)

The .NET 8 build needs no package. The .NET Standard 2.0 build needs System.Text.Json, pinned to one
version, and NETStandard.Library 2.0.3. They were downloaded from nuget.org only (`nuget.config` clears
every other source). The rest come with those two.

`src/Ganakix/packages.lock.json` holds each package's SHA-512 content hash, and restore checks it. The
SHA-256 below is of the `.nupkg` file as downloaded.

| Package | Version | Why | SHA-256 of the .nupkg |
|---|---|---|---|
| NETStandard.Library | 2.0.3 | direct | `3eb87644f79bcffb3c0331dbdac3c7837265f2cdf58a7bfd93e431776f77c9ba` |
| System.Text.Json | 10.0.16 | direct | `017dfc648fb2acd4d3d0e9e650a43725fdbedf2cd3cef9ce07da4246a9eee5ed` |
| Microsoft.Bcl.AsyncInterfaces | 10.0.16 | comes with the two above | `bde6e975da89d97dbaa3d049219b63c2f64c5625ab91fb20f3dfaf9bcff75ff8` |
| Microsoft.NETCore.Platforms | 1.1.0 | comes with the two above | `15e338d24b5c39b4099389cc612841eb51ff13c07bb4829f97d39b27420e7023` |
| System.Buffers | 4.6.1 | comes with the two above | `b00451e91d016fbec091ad1e361f3a7015e1d91d4047f7e48a74455b2a673d79` |
| System.IO.Pipelines | 10.0.16 | comes with the two above | `8dde2b09afda3d8f30f1dd5057109e9137f2cf575639d9c968ee3391a78237b3` |
| System.Memory | 4.6.3 | comes with the two above | `26078aeb758c9ae985e8bf851f973026061da6a5eb4837204d0c2d2204c72955` |
| System.Numerics.Vectors | 4.6.1 | comes with the two above | `2bc500a86dcb02f2032d6d877f9e2d6e9e4a79080e57239b4198679d4031f2c7` |
| System.Runtime.CompilerServices.Unsafe | 6.1.2 | comes with the two above | `5f6a7f53af3465f92beb6da873ebe0e496206c313313b98badee4355a6b25937` |
| System.Text.Encodings.Web | 10.0.16 | comes with the two above | `fe42ab593dd56a97ccca21b9d9cf7d372387ffcab1eb790222d83ca95f62a553` |
| System.Threading.Tasks.Extensions | 4.6.3 | comes with the two above | `1abc92c7517a021ead7e79d0b7f3c70be75bce0fac7cfe3b38e157d32245ff1a` |

Re-check them with a clean restore:

```sh
dotnet restore src/Ganakix/Ganakix.csproj --locked-mode
```
