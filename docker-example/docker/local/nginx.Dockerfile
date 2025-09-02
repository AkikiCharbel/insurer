FROM alpine AS certs
WORKDIR /ssl

RUN apk update && \
  apk add --no-cache openssl && \
  rm -rf /var/cache/apk/*

COPY docker/ssl.ext /ssl

RUN openssl rand -base64 48 > /pass
RUN openssl genrsa -des3 -passout file:/pass -out laravelAbirootapiCA.key 2048
RUN openssl req -x509 -new -passin file:/pass -nodes -key laravelAbirootapiCA.key -sha256 -days 825 -out laravelAbirootapiCA.pem \
-subj "/C=UK/O=abiroot/OU=Domain Control Validated/CN=*.laravel-abiroot.loc"

RUN openssl rsa -in laravelAbirootapiCA.key -passin file:/pass -out laravelAbirootapiCA.key

RUN openssl genrsa -passout file:/pass -out laravelAbirootapi.key 2048
RUN openssl req -new -passin file:/pass -key laravelAbirootapi.key -out laravelAbirootapi.csr \
-subj "/C=UK/O=abiroot/OU=Domain Control Validated/CN=*.laravel-abiroot.loc"

RUN openssl x509 -req -in laravelAbirootapi.csr -CA laravelAbirootapiCA.pem -CAkey laravelAbirootapiCA.key -CAcreateserial \
    -out laravelAbirootapi.crt -days 825 -sha256 -extfile ssl.ext

FROM nginx:latest
COPY --from=certs /ssl /ssl
