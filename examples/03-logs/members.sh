# Renews a loan about three times a second. One in every 20 is the slow one.
renew() {
  curl -s -o /dev/null -X POST "http://loans-api:8080/loans/$1/renewals"
}

i=0
while true; do
  i=$((i + 1))
  if [ $((i % 20)) -eq 0 ]; then
    renew loan-3 &
  elif [ $((i % 10)) -eq 5 ]; then
    renew loan-2
  else
    renew loan-1
  fi
  sleep 0.3
done
