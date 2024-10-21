Param(
[String] $SupportDir
)

#$SupportDir="C:\Aristocrat.Oasis.Logs"

$LocalMachine = "Cert:\LocalMachine\My"
$certFile = "$SupportDir\CertificateDetails.txt"

If(Test-Path $certFile)
{
    Remove-Item $certFile -Force 
}


(Get-ChildItem $LocalMachine -Recurse |  ForEach-Object {
(
    $CertDetails=Get-ChildItem $($LocalMachine+"\"+$_.Thumbprint))
    if($CertDetails.HasPrivateKey -and $CertDetails.Subject.Contains("CN=") -and $CertDetails.Issuer.Contains("CN="))
    {
        ($CertDetails.Subject -Split "CN=")[1].Split(",")[0] + ":" + $CertDetails.Thumbprint | Add-Content $certFile
    }
})

