@echo off
echo Testing API on different ports...
echo.

echo Trying https://localhost:7297/api/auth/register
powershell -Command "Invoke-RestMethod -Method Post -Uri 'https://localhost:7297/api/auth/register' -Headers @{'Content-Type'='application/json'} -Body '{\"email\":\"test@example.com\",\"firstName\":\"Test\",\"lastName\":\"User\",\"password\":\"test123\",\"confirmPassword\":\"test123\"}' -SkipCertificateCheck"

echo.
echo Trying http://localhost:5263/api/auth/register  
powershell -Command "Invoke-RestMethod -Method Post -Uri 'http://localhost:5263/api/auth/register' -Headers @{'Content-Type'='application/json'} -Body '{\"email\":\"test@example.com\",\"firstName\":\"Test\",\"lastName\":\"User\",\"password\":\"test123\",\"confirmPassword\":\"test123\"}'"

pause