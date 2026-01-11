dotnet run --project FormGenerator.Server


alttki script calıştırılabilir.
ALTER TABLE formgenerator.dbo.Users UNUQUE KEY CONSTRAINT (Email,DeletedDate);

--generate db script
dotnet ef migrations script -o database_script.sql --project FormGenerator.Server

