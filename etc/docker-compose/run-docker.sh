#!/bin/bash

if [[ ! -d certs ]]
then
    mkdir certs
    cd certs/
    if [[ ! -f localhost.pfx ]]
    then
        dotnet dev-certs https -v -ep localhost.pfx -p 3c44d89b-12b7-4bcd-aed2-cc605f8b4e7b -t
    fi
    cd ../
fi

docker-compose up -d
