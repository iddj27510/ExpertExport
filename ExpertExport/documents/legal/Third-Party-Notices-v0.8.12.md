# Expert Export v0.8.12 - Third-Party Notices

This file identifies third-party components distributed with Expert Export v0.8.12. It applies to the release ZIP, the Inno Setup EXE installer, and the WiX MSI installer.

## Distribution scope

The release contains binaries built for `net48`, `net8.0-windows`, and `net10.0-windows`. Only the components listed below are distributed. Project references to Autodesk APIs and the `stdole` COM support assembly are compile-time/runtime references supplied by Autodesk Inventor and Windows; `Autodesk.Inventor.Interop.dll` and `stdole.dll` are explicitly excluded from the release ZIP and both installers.

## Component inventory

| Package | Version | Distributed with | Role |
|---|---:|---|---|
| CommunityToolkit.Mvvm | 8.3.2 | net48, net8.0-windows, net10.0-windows | MVVM helpers |
| Newtonsoft.Json | 13.0.3 | net48, net8.0-windows, net10.0-windows | JSON serialization |
| Microsoft.Bcl.AsyncInterfaces | 8.0.0 | net48 only | Transitive async interfaces |
| System.Buffers | 4.5.1 | net48 only | Transitive buffer support |
| System.ComponentModel.Annotations | 5.0.0 | net48 only | Transitive annotations support |
| System.Memory | 4.5.5 | net48 only | Transitive memory support |
| System.Numerics.Vectors | 4.5.0 | net48 only | Transitive numerics support |
| System.Runtime.CompilerServices.Unsafe | 6.0.0 | net48 only | Transitive unsafe/runtime support |
| System.Threading.Tasks.Extensions | 4.5.4 | net48 only | Transitive task support |

## Distributed binary hashes

| Target framework | Binary | Bytes | File version | Product version | SHA-256 |
|---|---|---:|---|---|---|
| net10.0-windows | CommunityToolkit.Mvvm.dll | 120616 | 8.3.2.1 | 8.3.2.1+5320d4f621 | F278B6CDF2AFF2FFB27F01D83C88AB1AF540D45B41129274F367EEBC601AC00B |
| net10.0-windows | Newtonsoft.Json.dll | 712464 | 13.0.3.27908 | 13.0.3+0a2e291c0d9c0c7675d445703e51750363a549ef | 22C649F75FCE5BE7C7CCDA8880473B634EF69ECF33F5D1AB8AD892CAF47D5A07 |
| net48 | CommunityToolkit.Mvvm.dll | 115496 | 8.3.2.1 | 8.3.2.1+5320d4f621 | E899BB3F1C4C484E4E901BBB889AE9A4A51C0727499F576FE33FF40FFD9B862A |
| net48 | Microsoft.Bcl.AsyncInterfaces.dll | 26904 | 8.0.23.53103 | 8.0.0+5535e31a712343a63f5d7d796cd874e563e5ac14 | 80678203BD0203A6594F4E330B22543C0DE5059382BB1C9334B7868B8F31B1BC |
| net48 | Newtonsoft.Json.dll | 711952 | 13.0.3.27908 | 13.0.3+0a2e291c0d9c0c7675d445703e51750363a549ef | E1E27AF7B07EEEDF5CE71A9255F0422816A6FC5849A483C6714E1B472044FA9D |
| net48 | System.Buffers.dll | 20856 | 4.6.28619.01 | 4.6.28619.01 @BuiltBy: dlab14-DDVSOWINAGE069 @Branch: release/2.1 @SrcCode: https://github.com/dotnet/corefx/tree/7601f4f6225089ffb291dc7d58293c7bbf5c5d4f | ACCCCFBE45D9F08FFEED9916E37B33E98C65BE012CFFF6E7FA7B67210CE1FEFB |
| net48 | System.ComponentModel.Annotations.dll | 43152 | 4.6.26515.06 | 4.6.26515.06 @BuiltBy: dlab-DDVSOWINAGE059 @Branch: release/2.1 @SrcCode: https://github.com/dotnet/corefx/tree/30ab651fcb4354552bd4891619a0bdd81e0ebdbf | 04113C8549185519F3202790CEB23DF609644872B9C249A56D2BCF59566102C4 |
| net48 | System.Memory.dll | 142240 | 4.6.31308.01 | 4.6.31308.01 @BuiltBy: cloudtest-841353dfc000000 @Branch: release/2.1-MSRC @SrcCode: https://github.com/dotnet/corefx/tree/32b491939fbd125f304031c35038b1e14b4e3958 | BF3FB84664F4097F1A8A9BC71A51DCF8CF1A905D4080A4D290DA1730866E856F |
| net48 | System.Numerics.Vectors.dll | 115856 | 4.6.26515.06 | 4.6.26515.06 @BuiltBy: dlab-DDVSOWINAGE059 @Branch: release/2.1 @SrcCode: https://github.com/dotnet/corefx/tree/30ab651fcb4354552bd4891619a0bdd81e0ebdbf | 1D3EF8698281E7CF7371D1554AFEF5872B39F96C26DA772210A33DA041BA1183 |
| net48 | System.Runtime.CompilerServices.Unsafe.dll | 18024 | 6.0.21.52210 | 6.0.0+4822e3c3aa77eb82b2fb33c9321f923cf11ddde6 | 37768488E8EF45729BC7D9A2677633C6450042975BB96516E186DA6CB9CD0DCF |
| net48 | System.Threading.Tasks.Extensions.dll | 25984 | 4.6.28619.01 | 4.6.28619.01 @BuiltBy: dlab14-DDVSOWINAGE069 @Branch: release/2.1 @SrcCode: https://github.com/dotnet/corefx/tree/7601f4f6225089ffb291dc7d58293c7bbf5c5d4f | 4F81FFD0DC7204DB75AFC35EA4291769B07C440592F28894260EEA76626A23C6 |
| net8.0-windows | CommunityToolkit.Mvvm.dll | 120616 | 8.3.2.1 | 8.3.2.1+5320d4f621 | F278B6CDF2AFF2FFB27F01D83C88AB1AF540D45B41129274F367EEBC601AC00B |
| net8.0-windows | Newtonsoft.Json.dll | 712464 | 13.0.3.27908 | 13.0.3+0a2e291c0d9c0c7675d445703e51750363a549ef | 22C649F75FCE5BE7C7CCDA8880473B634EF69ECF33F5D1AB8AD892CAF47D5A07 |

## Package notices and license texts

### CommunityToolkit.Mvvm 8.3.2

- Distribution: net48, net8.0-windows, net10.0-windows
- Project: https://github.com/CommunityToolkit/dotnet
- License expression: MIT
- License file SHA-256: License.md=651997EF19DBB9ECB8DD660DBC86444A65AF21F18CFE08DAA69BF201CD5CFDFC

```text
#### File: License.md
# .NET Community Toolkit

Copyright © .NET Foundation and Contributors

All rights reserved.

## MIT License (MIT)

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the “Software”), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED *AS IS*, WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NON-INFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

```

### Newtonsoft.Json 13.0.3

- Distribution: net48, net8.0-windows, net10.0-windows
- Project: https://www.newtonsoft.com/json
- License expression: MIT
- License file SHA-256: LICENSE.md=B98A397897FF55F76CDDC380041507A95A896B2946E0188703BF0496793D6516

```text
#### File: LICENSE.md
The MIT License (MIT)

Copyright (c) 2007 James Newton-King

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of
the Software, and to permit persons to whom the Software is furnished to do so,
subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS
FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR
COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER
IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN
CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

```

### Microsoft.Bcl.AsyncInterfaces 8.0.0

- Distribution: net48 only (transitive)
- Project: https://dot.net/
- License expression: MIT
- License file SHA-256: LICENSE.TXT=D7A68596AB69B06F51CA278A6545148E4269A9381C26D597C13DF5D88E08CF5B

```text
#### File: LICENSE.TXT
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

```

### System.Buffers 4.5.1

- Distribution: net48 only (transitive)
- Project: https://dot.net/
- License URL: https://github.com/dotnet/corefx/blob/master/LICENSE.TXT
- License file SHA-256: LICENSE.TXT=D7A68596AB69B06F51CA278A6545148E4269A9381C26D597C13DF5D88E08CF5B

```text
#### File: LICENSE.TXT
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

```

### System.ComponentModel.Annotations 5.0.0

- Distribution: net48 only (transitive)
- Project: https://github.com/dotnet/runtime
- License expression: MIT
- License file SHA-256: LICENSE.TXT=D7A68596AB69B06F51CA278A6545148E4269A9381C26D597C13DF5D88E08CF5B

```text
#### File: LICENSE.TXT
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

```

### System.Memory 4.5.5

- Distribution: net48 only (transitive)
- Project: https://dot.net/
- License URL: https://github.com/dotnet/corefx/blob/master/LICENSE.TXT
- License file SHA-256: LICENSE.TXT=D7A68596AB69B06F51CA278A6545148E4269A9381C26D597C13DF5D88E08CF5B

```text
#### File: LICENSE.TXT
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

```

### System.Numerics.Vectors 4.5.0

- Distribution: net48 only (transitive)
- Project: https://dot.net/
- License URL: https://github.com/dotnet/corefx/blob/master/LICENSE.TXT
- License file SHA-256: LICENSE.TXT=D7A68596AB69B06F51CA278A6545148E4269A9381C26D597C13DF5D88E08CF5B

```text
#### File: LICENSE.TXT
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

```

### System.Runtime.CompilerServices.Unsafe 6.0.0

- Distribution: net48 only (transitive)
- Project: https://dot.net/
- License expression: MIT
- License file SHA-256: LICENSE.TXT=D7A68596AB69B06F51CA278A6545148E4269A9381C26D597C13DF5D88E08CF5B

```text
#### File: LICENSE.TXT
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

```

### System.Threading.Tasks.Extensions 4.5.4

- Distribution: net48 only (transitive)
- Project: https://dot.net/
- License URL: https://github.com/dotnet/corefx/blob/master/LICENSE.TXT
- License file SHA-256: LICENSE.TXT=D7A68596AB69B06F51CA278A6545148E4269A9381C26D597C13DF5D88E08CF5B

```text
#### File: LICENSE.TXT
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

```

## No other third-party binaries are distributed

The following are project-owned binaries: `InventorExport.MainAddIn.dll`, `InventorExport.Core.dll`, `InventorExport.Engines.dll`, and `InventorExport.UI.dll`. The add-in manifest files, `.deps.json` files, and `.runtimeconfig.json` files are project-generated configuration files. Installer bootstrap components are generated by Inno Setup or WiX and are not application dependencies distributed under the Expert Export component inventory.

## Verification performed

- Release ZIP inventory: PASS - no `Autodesk.Inventor.Interop.dll`, no `stdole.dll`, and no license files were previously present in the release ZIP.
- Inno Setup source: PASS - all publish entries exclude `Autodesk.Inventor.Interop.dll`, `stdole.dll`, `*.pdb`, and `ExpertExport.Inventor.addin`.
- WiX staging source: PASS - staging excludes `Autodesk.Inventor.Interop.dll`, `stdole.dll`, `*.pdb`, and `ExpertExport.Inventor.addin`; generated `year2022.wxs` through `year2027.wxs` contain only staged application files.
- Package references and transitive packages: PASS - all distributed third-party package references have a corresponding local NuGet package and license file.
