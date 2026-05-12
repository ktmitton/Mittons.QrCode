# Mittons.QrCode

## What is Mittons.QrCode?

Mittons.QrCode is meant as a C# library to do everything as natively as possible and using as few dependencies. To accomplish this, PNG and SVG generation is done in this library, meaning we don't have to depend on other libraries that may in turn depend on specific libraries being installed on the system running the code.

Long-term, the goal is also to implement the matrix logic for QR codes, but for now we use ZXing.Net for this.
