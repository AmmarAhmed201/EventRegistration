./build-image.ps1 -ProjectPath "../../src/EventRegistration.DbMigrator/EventRegistration.DbMigrator.csproj" -ImageName eventregistration/dbmigrator
./build-image.ps1 -ProjectPath "../../src/EventRegistration.HttpApi.Host/EventRegistration.HttpApi.Host.csproj" -ImageName eventregistration/httpapihost
./build-image.ps1 -ProjectPath "../../angular" -ImageName eventregistration/angular -ProjectType "angular"
