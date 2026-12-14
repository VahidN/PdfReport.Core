dotnet list package --vulnerable --include-transitive
dotnet nuget why PdfReport.Core.slnx Microsoft.Bcl.Cryptography
rem dotnet list package --include-transitive
rem dotnet list package --include-transitive | Select-String "Microsoft.Bcl.Cryptography"
pause