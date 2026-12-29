CREATE DATABASE EntityFrameworkCoreTest;
CREATE DATABASE GraphQLTest;
CREATE USER 'appuser'@'%' IDENTIFIED BY 'appuser01';
GRANT ALL PRIVILEGES ON EntityFrameworkCoreTest.* TO 'appuser'@'%';
GRANT ALL PRIVILEGES ON GraphQLTest.* TO 'appuser'@'%';
