#!/bin/bash
# Logs in to the local app and stores the session cookie in tmp_cookies.txt
set -e
BASE="https://localhost:5001"
rm -f ./tmp_cookies.txt ./tmp_login.html
curl -k -s -c ./tmp_cookies.txt -o ./tmp_login.html "$BASE/Identity/Account/Login"
TOKEN=$(grep -o 'name="__RequestVerificationToken"[^>]*value="[^"]*"' ./tmp_login.html | head -1 | sed 's/.*value="//;s/"//')
curl -k -s -b ./tmp_cookies.txt -c ./tmp_cookies.txt -o /dev/null -X POST "$BASE/Identity/Account/Login" \
  --data-urlencode "Email=${1:-buffytest@example.com}" \
  --data-urlencode "Password=${2:-BuffTest@12345}" \
  --data-urlencode "SelectedRole=${3:-Admin}" \
  --data-urlencode "__RequestVerificationToken=$TOKEN"
CODE=$(curl -k -s -b ./tmp_cookies.txt -o /dev/null -w "%{http_code}" "$BASE/Home/AdminDashboard")
echo "login_status=$CODE"
