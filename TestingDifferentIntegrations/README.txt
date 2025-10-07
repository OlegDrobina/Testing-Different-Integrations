--Remove added records via OData integration
DELETE FROM "Account"
WHERE "Name" LIKE 'Test Account from OData POST%';

--Remove added records via DataService integration
DELETE FROM "Account"
WHERE "Name" LIKE 'Test Account from DataService Insert POST%';
