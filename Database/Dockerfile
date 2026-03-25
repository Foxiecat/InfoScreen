FROM mcr.microsoft.com/server:2025-latest

ENV ACCEPT_EULA=Y
ENV MSSQL_PID=Developer

WORKDIR /usr/src/app

COPY ./Data/ /docker-entrypoint-initdb.d/
COPY ./entrypoint.sh /docker-entrypoint-initdb.d/

EXPOSE 1433
