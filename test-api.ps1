# Test Script simulating Postman API Requests
$ErrorActionPreference = "Stop"
$baseUrl = "http://localhost:5265"

Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "   Starting Automated Postman API Test Suite  " -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan

# 1. Admin Login
Write-Host "`n[1] Testing Admin Login..." -NoNewline
$loginBody = @{ email = "admin@example.com"; password = "Admin@12345" } | ConvertTo-Json
$adminRes = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method Post -Body $loginBody -ContentType "application/json"
$adminToken = $adminRes.token
Write-Host " SUCCESS! Token received." -ForegroundColor Green

$adminHeaders = @{ Authorization = "Bearer $adminToken" }

# 2. Register Customer
$uniqueEmail = "user_$([guid]::NewGuid().ToString().Substring(0,8))@example.com"
Write-Host "[2] Testing Customer Registration ($uniqueEmail)..." -NoNewline
$regBody = @{
    fullName = "Test Customer"
    email = $uniqueEmail
    password = "Customer@12345"
} | ConvertTo-Json
$regRes = Invoke-RestMethod -Uri "$baseUrl/api/auth/register" -Method Post -Body $regBody -ContentType "application/json"
Write-Host " SUCCESS! User ID: $($regRes.userId)" -ForegroundColor Green

# 3. Customer Login
Write-Host "[3] Testing Customer Login..." -NoNewline
$custLoginBody = @{ email = $uniqueEmail; password = "Customer@12345" } | ConvertTo-Json
$custRes = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method Post -Body $custLoginBody -ContentType "application/json"
$customerToken = $custRes.token
Write-Host " SUCCESS! Token received." -ForegroundColor Green
$customerHeaders = @{ Authorization = "Bearer $customerToken" }

# 4. Get Movies
Write-Host "[4] Testing GET Movies (Paged)..." -NoNewline
$moviesRes = Invoke-RestMethod -Uri "$baseUrl/api/movies?pageNumber=1&pageSize=5" -Method Get
Write-Host " SUCCESS! Found $($moviesRes.totalRecords) movies." -ForegroundColor Green

# 5. Create Theatre (Admin)
Write-Host "[5] Testing Create Theatre (Admin)..." -NoNewline
$theatreBody = @{
    name = "Test Cineplex $(Get-Random)"
    location = "Downtown City Center"
} | ConvertTo-Json
$theatreRes = Invoke-RestMethod -Uri "$baseUrl/api/theatres" -Method Post -Headers $adminHeaders -Body $theatreBody -ContentType "application/json"
$theatreId = $theatreRes.theatreId
Write-Host " SUCCESS! Theatre ID: $theatreId" -ForegroundColor Green

# 6. Create Screen (Admin)
Write-Host "[6] Testing Create Screen (Admin)..." -NoNewline
$screenBody = @{
    theatreId = $theatreId
    screenName = "Audi 1"
} | ConvertTo-Json
$screenRes = Invoke-RestMethod -Uri "$baseUrl/api/screens" -Method Post -Headers $adminHeaders -Body $screenBody -ContentType "application/json"
$screenId = $screenRes.screenId
Write-Host " SUCCESS! Screen ID: $screenId" -ForegroundColor Green

# 7. Bulk Create Seats (Admin)
Write-Host "[7] Testing Bulk Create Seats (Admin)..." -NoNewline
$seatsBody = @{
    seats = @(
        @{ screenId = $screenId; rowName = "A"; seatNumber = 1; seatType = "Regular" },
        @{ screenId = $screenId; rowName = "A"; seatNumber = 2; seatType = "Regular" },
        @{ screenId = $screenId; rowName = "B"; seatNumber = 1; seatType = "VIP" }
    )
} | ConvertTo-Json
$seatsRes = Invoke-RestMethod -Uri "$baseUrl/api/seats/bulk" -Method Post -Headers $adminHeaders -Body $seatsBody -ContentType "application/json"
Write-Host " SUCCESS! Created $($seatsRes.Count) seats." -ForegroundColor Green

# 8. Create Movie (Admin)
Write-Host "[8] Testing Create Movie (Admin)..." -NoNewline
$movieBody = @{
    title = "Mission Impossible $(Get-Random)"
    description = "Action-packed spy adventure"
    durationMinutes = 150
    releaseDate = (Get-Date).ToString("yyyy-MM-dd")
    language = "English"
    genre = "Action"
} | ConvertTo-Json
$movieRes = Invoke-RestMethod -Uri "$baseUrl/api/movies" -Method Post -Headers $adminHeaders -Body $movieBody -ContentType "application/json"
$movieId = $movieRes.movieId
Write-Host " SUCCESS! Movie ID: $movieId" -ForegroundColor Green

# 9. Create Show (Admin)
Write-Host "[9] Testing Create Show (Admin)..." -NoNewline
$start = (Get-Date).AddDays(1).ToUniversalTime()
$end = $start.AddHours(3)
$showBody = @{
    movieId = $movieId
    screenId = $screenId
    startTime = $start.ToString("yyyy-MM-ddTHH:mm:ssZ")
    endTime = $end.ToString("yyyy-MM-ddTHH:mm:ssZ")
    ticketPrice = 180.00
} | ConvertTo-Json
$showRes = Invoke-RestMethod -Uri "$baseUrl/api/shows" -Method Post -Headers $adminHeaders -Body $showBody -ContentType "application/json"
$showId = $showRes.showId
Write-Host " SUCCESS! Show ID: $showId with $($showRes.totalSeats) seats generated." -ForegroundColor Green

# 10. Get Show Seats
Write-Host "[10] Testing Get Show Seats (Availability)..." -NoNewline
$showSeats = Invoke-RestMethod -Uri "$baseUrl/api/shows/$showId/seats" -Method Get
$availableSeat = $showSeats | Where-Object { $_.status -eq "Available" } | Select-Object -First 1
Write-Host " SUCCESS! Found $($showSeats.Count) seats, selected Seat ID $($availableSeat.seatId)." -ForegroundColor Green

# 11. Create Booking (Customer)
Write-Host "[11] Testing Create Booking (Customer)..." -NoNewline
$bookingBody = @{
    showId = $showId
    customerName = "Test Customer"
    customerEmail = $uniqueEmail
    customerPhone = "9876543210"
    seatIds = @($availableSeat.seatId)
} | ConvertTo-Json
$bookingRes = Invoke-RestMethod -Uri "$baseUrl/api/bookings" -Method Post -Headers $customerHeaders -Body $bookingBody -ContentType "application/json"
$bookingId = $bookingRes.bookingId
Write-Host " SUCCESS! Booking Ref: $($bookingRes.bookingReference), Total: `$$($bookingRes.totalAmount)" -ForegroundColor Green

# 12. Cancel Booking (Customer)
Write-Host "[12] Testing Cancel Booking..." -NoNewline
$cancelRes = Invoke-RestMethod -Uri "$baseUrl/api/bookings/$bookingId/cancel" -Method Put -Headers $customerHeaders
Write-Host " SUCCESS! Booking status: $($cancelRes.status)" -ForegroundColor Green

Write-Host "`n=============================================" -ForegroundColor Cyan
Write-Host "   ALL 12 POSTMAN API TESTS PASSED 100%!      " -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Cyan

