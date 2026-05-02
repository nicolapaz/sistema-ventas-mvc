------------------------------------------------------------------------------------------------------------------
-------------------------------------------------- PROYECTO FINAL 2024 -------------------------------------------
------------------------------------------------------------------------------------------------------------------
USE master
GO

IF (EXISTS (SELECT * FROM SysDataBases WHERE name = 'ProyectoFinal2024'))
BEGIN
    DROP DATABASE ProyectoFinal2024
END
GO

CREATE DATABASE ProyectoFinal2024
GO

USE ProyectoFinal2024
GO

----- CREACION DE USUARIO IIS
USE master
GO

CREATE LOGIN [IIS APPPOOL\DefaultAppPool] FROM WINDOWS 
GO

USE ProyectoFinal2024
GO

CREATE USER [IIS APPPOOL\DefaultAppPool] FOR LOGIN [IIS APPPOOL\DefaultAppPool]
GO

GRANT EXECUTE TO [IIS APPPOOL\DefaultAppPool]
GO

------------------------------------------------------------------------------------------------------------------
-------------------------------------                 TABLAS               ---------------------------------------
------------------------------------------------------------------------------------------------------------------
CREATE TABLE Empleado
(
    usuarioEmp VARCHAR(20) NOT NULL PRIMARY KEY CHECK(LEN(usuarioEmp) >= 2 AND LEN(usuarioEmp) <= 20),
    nombreEmp VARCHAR(50) NOT NULL CHECK(LEN(nombreEmp) >= 2 AND LEN(nombreEmp) <= 50),
	contraEmp VARCHAR(10) NOT NULL CHECK(LEN(contraEmp) >= 2 AND LEN(contraEmp) <= 10)
)
GO

CREATE TABLE Cliente
(
    CICliente INT NOT NULL PRIMARY KEY CHECK(CICliente > 9000000 AND CICliente < 99999999),
    nomCliente VARCHAR(50) NOT NULL CHECK(LEN(nomCliente) >= 2 AND LEN(nomCliente) <= 50),
	numTarjeta BIGINT NOT NULL CHECK(numTarjeta > 1000000000000000 AND numTarjeta < 9999999999999999),
	telCliente VARCHAR(9) NOT NULL CHECK(LEN(telCliente) >= 8 AND LEN(telCliente) <= 9 AND ISNUMERIC(telCliente) = 1)
)
GO

CREATE TABLE Categoria
(
	codigoCat VARCHAR(6) NOT NULL PRIMARY KEY CHECK(LEN(codigoCat)=6 AND codigoCat NOT LIKE '%[^A-Z0-9]%'),
	nombreCat VARCHAR(40) NOT NULL UNIQUE CHECK(LEN(nombreCat) >= 2 AND LEN(nombreCat) <= 40),
	activoC BIT NOT NULL DEFAULT(1)
)
GO

CREATE TABLE Articulo
(
	codigoArt VARCHAR(10) NOT NULL PRIMARY KEY CHECK(LEN(codigoArt)=10 AND codigoArt NOT LIKE '%[^A-Z0-9]%'),
	nombreArt VARCHAR(50) NOT NULL CHECK(LEN(nombreArt) >= 2 AND LEN(nombreArt) <= 50),
    precio int NOT NULL CHECK(precio > 0),
	tipoPresentacion VARCHAR(10) NOT NULL Check(tipoPresentacion LIKE 'Unidad' OR tipoPresentacion LIKE 'Blíster' OR tipoPresentacion LIKE 'Sobre' OR tipoPresentacion LIKE 'Frasco'),
    tamaño INT NOT NULL CHECK(tamaño > 0),
	fechaVenc DATETIME NOT NULL CHECK(fechaVenc > GetDate()),
	codCategoria VARCHAR(6) NOT NULL FOREIGN KEY REFERENCES Categoria(codigoCat),
	activoA BIT NOT NULL DEFAULT(1)
)
GO

CREATE TABLE Venta 
(
	numVenta INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	fechaV DATETIME NOT NULL DEFAULT GetDate(),
	dirEnvio VARCHAR(250) NOT NULL CHECK(LEN(dirEnvio) >= 2 AND LEN(dirEnvio) <= 250),
	precioTotal INT NOT NULL CHECK(precioTotal > 0),
	cedulaC INT NOT NULL FOREIGN KEY REFERENCES Cliente(CICliente)
)
GO

CREATE TABLE Estado
(
	codEstado INT NOT NULL PRIMARY KEY,
	estado VARCHAR(10) NOT NULL
)
GO

CREATE TABLE VentaEstado
(
	codigoE INT NOT NULL FOREIGN KEY REFERENCES Estado(codEstado),
	nroVenta INT NOT NULL FOREIGN KEY REFERENCES Venta(numVenta),
	fechaE DATETIME NOT NULL DEFAULT GetDate(),
	PRIMARY KEY (codigoE, nroVenta)
)
GO

CREATE TABLE Linea
(
	nroVenta INT NOT NULL FOREIGN KEY REFERENCES Venta(numVenta),
	codArt VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES Articulo(codigoArt),
	cant int NOT NULL CHECK(cant > 0),
	PRIMARY KEY (nroVenta, codArt)
)
GO

------------------------------------------------------------------------------------------------------------------
-------------------------------------             INSERTO DATOS               ----------------------------------
------------------------------------------------------------------------------------------------------------------
INSERT Estado (codEstado,estado) VALUES(1,'Armado')
INSERT Estado (codEstado,estado) VALUES(2,'Envio')
INSERT Estado (codEstado,estado) VALUES(3,'Entregado')
INSERT Estado (codEstado,estado) VALUES(4,'Devuelto')
GO

INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(47776656,'Carlos Sosa',1654998578562145,'099333569')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(47776698,'Julieta Sosa',1654986512458855,'093654897')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(47776655,'Manuel Perez',6352178955221010,'099333569')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(47776661,'Santiago Perez',5263987744556311,'091222587')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(47776614,'Melina Costa',1234858599779674,'093654785')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(47776652,'Martin Bas',4566884112344122,'098888456')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(47776600,'Gaston Freire',1211336698745521,'099856321')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(47776611,'Facundo Ferreyra',2231524178968841,'098153654')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(47776622,'Nicolas Guelfi',2215554185210078,'098789632')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(47776633,'Sebastian Martinez',1456985541411102,'092521741')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(35552223,'Fernando Cassan',1236958474775211,'096456963')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(35552244,'Mariano Gonzalez',7485969923556564,'091333658')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(35552369,'Ernesto Zuluaga',1123859977859991,'092523687')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(35552894,'Pablo Diaz',8566789452133388,'096354741')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(35552111,'Flavia Salvat',8566993133450084,'094526384')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(35552547,'Alejandro Daniels',3222634158978574,'097485129')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(35552698,'Sofia Silva',4111213363528566,'097485613')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(35552963,'Sofia Salvat',2155859674852518,'096361497')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(35552331,'Ines Mantero',5284967489411126,'094415269')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(35552110,'Juan Rodriguez',5698857112358544,'092362584')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(23336352,'Francesco Trias',4598858877966999,'091456852')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(23338945,'Chayanne Gonzales',1589634185778911,'092524184')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(23331817,'Nahuel Hubert',6318457711285552,'098415268')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(23331895,'Carlos Massa',5288461123889674,'091477661')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(23334142,'Ariel Mozzo',6388561233447411,'099634178')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(23334666,'Bastian Lima',9564741152886399,'099361111')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(23339871,'Leon Gieco',5699632274581103,'093541177')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(23333210,'Martin Sierra',1287750301023310,'096851499')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(23330012,'Gabriela Rosso',5211854477133303,'095996311')
INSERT Cliente (CICliente,nomCliente,numTarjeta,telCliente) VALUES(23330055,'Felipe Terra',4103990155678602,'092211116')
GO

INSERT Categoria (codigoCat,nombreCat) VALUES('CPIE01','Cuidado de la piel')
INSERT Categoria (codigoCat,nombreCat) VALUES('CCAB02','Cuidado capilar')
INSERT Categoria (codigoCat,nombreCat) VALUES('CANA03','Analgésicos')
INSERT Categoria (codigoCat,nombreCat) VALUES('CANG04','Antigripales')
INSERT Categoria (codigoCat,nombreCat) VALUES('CANB05','Antibioticos')
INSERT Categoria (codigoCat,nombreCat) VALUES('CALE10','Antialérgicos')
INSERT Categoria (codigoCat,nombreCat) VALUES('CPSO06','Protectores solares')
INSERT Categoria (codigoCat,nombreCat) VALUES('CSYV07','Suplementos y vitaminas')
INSERT Categoria (codigoCat,nombreCat) VALUES('CLIM08','Limpieza')
INSERT Categoria (codigoCat,nombreCat) VALUES('CPER09','Cosmetica')
GO

INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('G01LIMPFAC','Gel limpieza facial',510,'Frasco',150,'20260301','CPIE01')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('AG01MICE22','Agua micelar',500,'Frasco',400,'20260502','CPIE01')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('G01AC1HIA6','Gel ácido hialurónico',590,'Frasco',150,'20260502','CPIE01')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('E01EXF5FAC','Exfoliante facial',575,'Frasco',100,'20270802','CPIE01')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('C01CRE2ACL','Crema aclarante',750,'Frasco',40,'20280202','CPIE01')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('TO01DESM15','Toallitas desmaquillantes',360,'Unidad',25,'20300102','CPIE01')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('G01LFACALO','Limpiador facial con aloe',450,'Frasco',200,'20280102','CPIE01')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('E01EXF5ACN','Exfoliante facial acné',620,'Frasco',100,'20260102','CPIE01')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('F02JAERO19','Fijador en aerosol',220,'Frasco',250,'20270402','CCAB02')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('S02SHANCA8','Shampoo anti canas',500,'Frasco',400,'20290502','CCAB02')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('A02CHIDINT','Acondicionador hidratacion intensa',300,'Frasco',200,'20270102','CCAB02')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('S02SHMFEX4','Shampoo men fuerza extrema',610,'Frasco',250,'20311001','CCAB02')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('T02TCAP8IR','Tratamiento capilar intense repair',600,'Frasco',250,'20260102','CCAB02')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('M02AS99HID','Mascara hidratante',520,'Frasco',270,'20280603','CCAB02')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('C02P7R6DEF','Crema para peinar rizos definidos',620,'Frasco',100,'20260102','CCAB02')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('G02GEL7FIJ','Gel fijador',80,'Frasco',250,'20260102','CCAB02')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('P03PER7FLX','Perifar Flex',195,'Blíster',8,'20280302','CANA03')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('P03RI400FR','Perifar 400',100,'Blíster',8,'20270402','CANA03')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('D03DOL89FX','Dolosedol Flex',190,'Blíster',8,'20260102','CANA03')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('D03DOR125X','Dorixina 125',280,'Blíster',8,'20251202','CANA03')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('N03NOV75FU','Novemina fuerte',100,'Blíster',10,'20281102','CANA03')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('I03IBU45FX','Ibupirac Flex',240,'Blíster',10,'20291002','CANA03')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('K03DOL8547','Kitadol 500',430,'Blíster',48,'20270902','CANA03')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('D03DIC52SP','Diclofenac Spray',580,'Frasco',50,'20280608','CANA03')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('P04GRIP745','Perifar Grip Caliente',320,'Unidad',5,'20300302','CANG04')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('P04PER4DES','Perifar Descongestivo',280,'Blíster',8,'20320202','CANG04')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('A04ASP555C','Aspirina C',650,'Unidad',12,'20260102','CANG04')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('F04FLO1GRI','Flodigrip',280,'Blíster',10,'20291202','CANG04')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('W04C78PLUS','Web C Plus',210,'Blíster',8,'20330102','CANG04')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('Z04ZOL7PLU','Zolben Plus',350,'Unidad',5,'20301202','CANG04')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('B04BIO15GP','Bio Grip C Plus',230,'Blíster',8,'20260102','CANG04')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('D04DOL8GP9','Dolex Grip',180,'Blíster',8,'20260102','CANG04')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('A05AMOX7PL','Amoxidal Plus',1280,'Frasco',70,'20290602','CANB05')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('A05XID6750','Amoxidal 750',535,'Blíster',10,'20270102','CANB05')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('A05MOX500G','Amoxidal 500',728,'Blíster',16,'20280102','CANB05')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('C05ISTE456','Cisterak 500',620,'Blíster',10,'20290102','CANB05')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('C05CLI2PED','Clinda Pediátrico',1007,'Frasco',75,'20300102','CANB05')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('M05XI750FA','Moxifar 750',760,'Blíster',20,'20270502','CANB05')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('T05TRI7FOR','Trimox Forte',554,'Blíster',10,'20280102','CANB05')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('A05ZITRO50','Azitromicina 500',417,'Blíster',3,'20260102','CANB05')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('H10STAP500','Histaplen',525,'Blíster',10,'20280702','CALE10')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('L10DEX85L6','Lordex',334,'Blíster',10,'20280102','CALE10')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('D10LORA32S','Desloratadina',545,'Blíster',30,'20251102','CALE10')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('K10LITRO48','Kalitron',553,'Blíster',20,'20260902','CALE10')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('L10RADIN41','Loradina',483,'Blíster',30,'20261105','CALE10')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('B10SOL6PED','Bisolvon Pediátrico',760,'Frasco',120,'20260102','CALE10')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('K10LIT5JAR','Kalitron jarabe',573,'Frasco',120,'20260102','CALE10')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('L10TAD1N4S','Loratadina',839,'Blíster',60,'20281003','CALE10')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('C06CNIV3AB','Crema Nivea Autobronceante',566,'Frasco',400,'20291102','CPSO06')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('P06PS50DER','Protector Solar Dermaglós Fps 50',1059,'Frasco',250,'20270202','CPSO06')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('P06PS60FAR','Protector Solar Facial Antiarrugas Fps 60',525,'Frasco',40,'20261025','CPSO06')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('P06MED5FAC','Protector Solar Medclinical Facial Fps60',450,'Frasco',60,'20251202','CPSO06')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('P06PSHT30Z','Protector Solar Hawaiian Tropic Zanahoria Fps30',1055,'Frasco',240,'20260102','CPSO06')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('G06PSOLAV1','Gel Post Solar Aloe Vera',205,'Frasco',120,'20271202','CPSO06')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('S06SPSVC10','Sérum Protector Solar Vitamina C',799,'Frasco',40,'20290306','CPSO06')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('P06PSEUC50','Protector Solar Eucerin Sun Kids Fps 50+',2220,'Frasco',200,'20271001','CPSO06')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('V07TAMINC0','Vitamina C',1560,'Frasco',500,'20300602','CSYV07')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('R07OXON551','Redoxon Naranja',436,'Blíster',10,'20251202','CSYV07')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('P07HARM1OP','Pharmaton Omega Plus',1460,'Blíster',30,'20271102','CSYV07')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('C07LAG4HID','Colágeno Hidrolizado',1130,'Sobre',5,'20260408','CSYV07')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('B07B1612BB','B1 B6 B12',806,'Blíster',30,'20260102','CSYV07')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('S07WHEYPCH','Suplemento Whey Protein Sylab Chocolate',925,'Sobre',400,'20261110','CSYV07')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('S07SYL2CRE','Suplemento Sylab Creatina',760,'Sobre',120,'20260102','CSYV07')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('O07MEG333O','Omega 3',620,'Frasco',120,'20260602','CSYV07')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('S08ROPA741','Suavizante de ropa',142,'Frasco',900,'20280102','CLIM08')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('J08POL8ROP','Jabón en polvo para ropa',179,'Sobre',800,'20260303','CLIM08')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('R08JAB7LIQ','Repuesto de jabón líquido para ropa',490,'Frasco',1000,'20260102','CLIM08')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('L08QUITA63','Limpiador quitamanchas',525,'Frasco',400,'20260110','CLIM08')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('P08PHULTRB','Papel higiénico ultra blanco',162,'Unidad',4,'20350102','CLIM08')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('D08INF7AER','Desinfectante de ambientes en aerosol',217,'Frasco',400,'20260102','CLIM08')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('D08NEVEX44','Detergente Nevex cristalino',140,'Frasco',500,'20280102','CLIM08')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('L08AG2JANE','Lavandina Agua Jane',153,'Frasco',500,'20270602','CLIM08')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('M09ASP8REV','Máscara de pestañas Revlon',1010,'Unidad',1,'20260102','CPER09')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('D09OJOSREV','Delineador de ojos Revlon',620,'Unidad',1,'20260102','CPER09')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('B09CSERREV','Base en sérum Revlon',1620,'Unidad',1,'20260102','CPER09')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('S09LABLIQ3','Set labiales líquidos',750,'Unidad',3,'20260102','CPER09')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('B09LAB287N','Brillo labial Naj Oleari',1080,'Unidad',1,'20280102','CPER09')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('R09MAYBSUN','Rubor Maybelline Sunkisser',649,'Unidad',1,'20280408','CPER09')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('D09DELMAX3','Delineador de cejas Max Factor',710,'Unidad',1,'20270502','CPER09')
INSERT Articulo (codigoArt,nombreArt,precio,tipoPresentacion,tamaño,fechaVenc,codCategoria) VALUES('B09MAX4FL1','Base Max Factor Light',830,'Unidad',1,'20260707','CPER09')
GO

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Rivera 2648',1020,47776656)
INSERT Linea (nroVenta,codArt,cant) VALUES(1,'G01LIMPFAC',2)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,1)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Salvatierra 269',153,35552331)
INSERT Linea (nroVenta,codArt,cant) VALUES(2,'L08AG2JANE',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,2)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Artigas 5610',728,47776652)
INSERT Linea (nroVenta,codArt,cant) VALUES(3,'A05MOX500G',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,3)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Rivera 1489',620,47776656)
INSERT Linea (nroVenta,codArt,cant) VALUES(4,'O07MEG333O',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,4)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Gral Flores 2555',1280,35552331)
INSERT Linea (nroVenta,codArt,cant) VALUES(5,'A05AMOX7PL',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,5)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Brasil 2001',860,47776656)
INSERT Linea (nroVenta,codArt,cant) VALUES(6,'K03DOL8547',2)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,6)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Mercedes 155',417,47776656)
INSERT Linea (nroVenta,codArt,cant) VALUES(7,'A05ZITRO50',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,7)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Libertador 2863',575,47776656)
INSERT Linea (nroVenta,codArt,cant) VALUES(8,'E01EXF5FAC',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,8)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Bolivia 4582',1000,35552110)
INSERT Linea (nroVenta,codArt,cant) VALUES(9,'AG01MICE22',2)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,9)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Cno Carrasco 217',760,35552110)
INSERT Linea (nroVenta,codArt,cant) VALUES(10,'M05XI750FA',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,10)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Ramirez 536',200,47776622)
INSERT Linea (nroVenta,codArt,cant) VALUES(11,'F04FLO1GRI',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,11)
INSERT VentaEstado (codigoE,nroVenta) VALUES(2,11)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Berreda 5412',806,47776633)
INSERT Linea (nroVenta,codArt,cant) VALUES(12,'B07B1612BB',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,12)
INSERT VentaEstado (codigoE,nroVenta) VALUES(2,12)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Barrantegui 412',620,47776698)
INSERT Linea (nroVenta,codArt,cant) VALUES(13,'C05ISTE456',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,13)
INSERT VentaEstado (codigoE,nroVenta) VALUES(2,13)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Gral Flores 2555',1280,35552331)
INSERT Linea (nroVenta,codArt,cant) VALUES(14,'A05AMOX7PL',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(14,'C01CRE2ACL',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,14)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Gral Flores 2555',1280,23331895)
INSERT Linea (nroVenta,codArt,cant) VALUES(15,'A05AMOX7PL',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(15,'C01CRE2ACL',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,15)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Gral Flores 2555',1280,23331895)
INSERT Linea (nroVenta,codArt,cant) VALUES(16,'A05AMOX7PL',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(16,'TO01DESM15',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,16)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Gral Flores 2555',1280,35552331)
INSERT Linea (nroVenta,codArt,cant) VALUES(17,'TO01DESM15',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(17,'C01CRE2ACL',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,17)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Gral Flores 2555',1280,23339871)
INSERT Linea (nroVenta,codArt,cant) VALUES(18,'TO01DESM15',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(18,'P03RI400FR',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,18)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Gral Flores 2555',1280,23331895)
INSERT Linea (nroVenta,codArt,cant) VALUES(19,'A05AMOX7PL',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(19,'TO01DESM15',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,19)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Gral Flores 2555',1280,23339871)
INSERT Linea (nroVenta,codArt,cant) VALUES(20,'A05AMOX7PL',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(20,'P03RI400FR',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,20)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Gral Flores 2555',1280,23330012)
INSERT Linea (nroVenta,codArt,cant) VALUES(21,'K03DOL8547',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(21,'P03RI400FR',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(21,'D03DIC52SP',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,21)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Gral Flores 2555',1280,23334666)
INSERT Linea (nroVenta,codArt,cant) VALUES(22,'A04ASP555C',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(22,'D04DOL8GP9',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(22,'A05AMOX7PL',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,22)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Gral Flores 2555',1280,23336352)
INSERT Linea (nroVenta,codArt,cant) VALUES(23,'A04ASP555C',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(23,'23336352',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(23,'F02JAERO19',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,23)

INSERT Venta (dirEnvio,precioTotal,cedulaC) VALUES('Av. Gral Flores 2555',1530, 35552547)
INSERT Linea (nroVenta,codArt,cant) VALUES(24,'A04ASP555C',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(24,'E01EXF5FAC',1)
INSERT Linea (nroVenta,codArt,cant) VALUES(24,'A02CHIDINT',1)
INSERT VentaEstado (codigoE,nroVenta) VALUES(1,24)
GO

------------------------------------------------------------------------------------------------------------------
-------------------------------------             PROCEDIMIENTOOS               ----------------------------------
------------------------------------------------------------------------------------------------------------------

--  CREAR USUARIO EMPLEADO
CREATE PROCEDURE AltaEmpleado @usuE VARCHAR(15), @nomE VARCHAR(50), @pass VARCHAR(10)
AS
BEGIN
	DECLARE @VarSentencia VARCHAR(200)

	-- valido en tabla empleado
	IF (EXISTS(SELECT * FROM Empleado WHERE usuarioEmp = @usuE))
	   RETURN -1
	   
	BEGIN TRAN
		-- Doy de alta en tabla empleado
		INSERT Empleado(usuarioEmp, nombreEmp, contraEmp) VALUES(@usuE, @nomE, @pass)
		IF (@@ERROR <> 0)
		BEGIN
			ROLLBACK TRAN
			RETURN -2
		END

		-- Creo el usuario de logueo
		SET @VarSentencia = 'CREATE LOGIN [' +  @usuE + '] WITH PASSWORD = ' + QUOTENAME(@pass, '''')
		EXEC (@VarSentencia)
		IF (@@ERROR <> 0)
		BEGIN
			ROLLBACK TRAN
			RETURN -3
		END
		
		--- Creo usuario BD
		SET @VarSentencia = 'Create User [' +  @usuE + '] From Login [' + @usuE + ']'
		EXEC (@VarSentencia)
		IF (@@ERROR <> 0)
		BEGIN
			ROLLBACK TRAN
			RETURN -4
		END

		--- Aisgno permisos genericos
		SET @VarSentencia = 'GRANT EXECUTE TO [' +  @usuE + ']'
		EXEC (@VarSentencia)
		IF (@@ERROR <> 0)
		BEGIN
			ROLLBACK TRAN
			RETURN -5
		END
	COMMIT TRAN
END
GO

CREATE PROCEDURE Logueo @usuE VARCHAR(15), @pass VARCHAR(10)
AS
BEGIN
	SELECT *
	FROM Empleado
	WHERE usuarioEmp = @usuE AND contraEmp = @pass
END
GO
--------------------------------------------- CLIENTE

--  ALTA CLIENTE
CREATE PROCEDURE AltaCliente @ci INT, @nomC VARCHAR(50), @tc BIGINT, @tel VARCHAR(9)
AS
BEGIN 
	IF (EXISTS (SELECT CICliente FROM Cliente WHERE CICliente = @ci))
		RETURN -1

	DECLARE @Error INT
	INSERT Cliente(CICliente, nomCliente, numTarjeta, telCliente) VALUES(@ci, @nomC, @tc, @tel)
	SET @Error=@@ERROR
	IF(@Error=0)
		RETURN 1
	ELSE
		RETURN -2
END
GO

--  MODIFICAR CLIENTE
CREATE PROCEDURE ModificarCliente @ci INT, @nomC VARCHAR(50), @tc BIGINT, @tel VARCHAR(9)
AS
BEGIN 
	IF (NOT EXISTS (SELECT CICliente FROM Cliente WHERE CICliente = @ci))
		RETURN -1

	DECLARE @Error INT
	UPDATE Cliente SET nomCliente = @nomC, numTarjeta= @tc, telCliente = @tel WHERE CICliente = @ci
	SET @Error=@@ERROR
	IF(@Error=0)
		RETURN 1
	ELSE
		RETURN -2
END
GO

--  BUSCAR CLIENTE
CREATE PROCEDURE BuscarCliente @ci INT
AS
BEGIN
    SELECT *
	FROM Cliente
    WHERE CICliente = @ci
END
GO

-- LISTAR CLIENTES
CREATE PROCEDURE ListarClientes
AS
BEGIN
	SELECT *
	FROM Cliente
END
GO

--------------------------------------------- CATEGORIA

-- ALTA CATEGORIA
CREATE PROCEDURE AltaCategoria @codC VARCHAR(6), @nomC VARCHAR(40)
AS
BEGIN
	IF (EXISTS (SELECT codigoCat FROM Categoria WHERE (codigoCat = @codC AND activoC = 1)))
		RETURN -1

	IF (EXISTS (SELECT codigoCat FROM Categoria WHERE (codigoCat = @codC AND activoC = 0)))
		BEGIN
			UPDATE Categoria
			SET nombreCat = @nomC, activoC = 1
			WHERE codigoCat = @codC
			RETURN 1
		END

	DECLARE @Error INT
	INSERT Categoria(codigoCat, nombreCat) VALUES(@codC, @nomC)
	SET @Error=@@ERROR
	IF(@Error=0)
		RETURN 1
	ELSE
		RETURN -2
END
GO

-- MODIFICAR CATEGORIA
CREATE PROCEDURE ModificarCategoria @codC VARCHAR(6), @nomC VARCHAR(40)
AS
BEGIN 
	IF (NOT EXISTS (SELECT codigoCat FROM Categoria WHERE codigoCat = @codC AND activoC = 1))
		RETURN -1

	DECLARE @Error INT
	UPDATE Categoria SET nombreCat = @nomC WHERE codigoCat = @codC
	SET @Error=@@ERROR
	IF(@Error=0)
		RETURN 1
	ELSE
		RETURN -2
END
GO

-- BAJA CATEGORIA
CREATE PROCEDURE BajaCategoria @codC VARCHAR(6)
AS
BEGIN 
	IF (NOT EXISTS (SELECT codigoCat FROM Categoria WHERE codigoCat = @codC))
		RETURN -1

	IF (EXISTS (SELECT codCategoria FROM Articulo WHERE codCategoria = @codC))
		BEGIN
			UPDATE Categoria
			SET activoC = 0
			WHERE codigoCat = @codC
			RETURN 1
		END

	DECLARE @Error INT
	DELETE FROM Categoria WHERE codigoCat = @codC
	SET @Error=@@ERROR
	IF(@Error=0)
		RETURN 1
	ELSE
		RETURN -2
END
GO

-- BUSCAR CATEGORIA ACTIVOS
CREATE PROCEDURE BuscarCategoriaActivos @codC VARCHAR(6)
AS
BEGIN
    SELECT *
	FROM Categoria
    WHERE codigoCat = @codC AND activoC = 1
END
GO

-- BUSCAR CATEGORIA TODOS
CREATE PROCEDURE BuscarCategoriaTodos @codC VARCHAR(6)
AS
BEGIN
    SELECT *
	FROM Categoria
    WHERE codigoCat = @codC
END
GO

-- LISTAR CATEGORIAS solo activos
CREATE PROCEDURE ListarCategorias
AS
BEGIN
    SELECT *
	FROM Categoria
    WHERE activoC = 1
END
GO


--------------------------------------------- ARTICULO

--  ALTA ARTICULO
CREATE PROCEDURE AltaArticulo @codA VARCHAR(10), @nomA VARCHAR(50), @pre INT, @tp VARCHAR(10), @tam INT, @fVenc DATETIME, @codC VARCHAR(6)
AS
BEGIN
	IF (NOT EXISTS (SELECT codigoCat FROM Categoria WHERE codigoCat = @codC AND activoC = 1))
		RETURN -1

	IF (EXISTS (SELECT codigoArt FROM Articulo WHERE (codigoArt = @codA AND activoA = 1)))
		RETURN -2

	IF (EXISTS (SELECT codigoArt FROM Articulo WHERE (codigoArt = @codA AND activoA = 0)))
		BEGIN
			UPDATE Articulo
			SET nombreArt = @nomA, precio = @pre, tipoPresentacion = @tp, tamaño = @tam, fechaVenc = @fVenc, codCategoria = @codC, activoA = 1
			WHERE codigoArt = @codA
			RETURN 1
		END

	DECLARE @Error INT
	INSERT Articulo(codigoArt, nombreArt, precio, tipoPresentacion, tamaño, fechaVenc, codCategoria) VALUES(@codA, @nomA, @pre, @tp, @tam, @fVenc, @codC)
	SET @Error=@@ERROR
	IF(@Error=0)
		RETURN 1
	ELSE
		RETURN -3
END
GO

--  MODIFICAR ARTICULO
CREATE PROCEDURE ModificarArticulo @codA VARCHAR(10), @nomA VARCHAR(50), @pre INT, @tp VARCHAR(10), @tam INT, @fVenc DATETIME, @codC VARCHAR(6)
AS
BEGIN
	IF (NOT EXISTS (SELECT codigoCat FROM Categoria WHERE codigoCat = @codC AND activoC = 1))
		RETURN -1
	IF (NOT EXISTS (SELECT codigoArt FROM Articulo WHERE codigoArt = @codA AND activoA = 1))
		RETURN -2

	DECLARE @Error INT
	UPDATE Articulo SET nombreArt = @nomA, precio = @pre, tipoPresentacion = @tp, tamaño = @tam, fechaVenc = @fVenc, codCategoria = @codC WHERE codigoArt = @codA
	SET @Error=@@ERROR
	IF(@Error=0)
		RETURN 1
	ELSE
		RETURN -3
END
GO

--  BAJA ARTICULO
CREATE PROCEDURE BajaArticulo @codA VARCHAR(10)
AS
BEGIN 
	IF (NOT EXISTS (SELECT codigoArt FROM Articulo WHERE codigoArt = @codA))
		RETURN -1

	IF (EXISTS (SELECT codArt FROM Linea WHERE codArt = @codA))
		BEGIN
			UPDATE Articulo
			SET activoA = 0
			WHERE codigoArt = @codA
			RETURN 1
		END

	DECLARE @Error INT
	DELETE FROM Articulo WHERE codigoArt = @codA
	SET @Error=@@ERROR
	IF(@Error=0)
		RETURN 1
	ELSE
		RETURN -2
END
GO

--  BUSCAR ARTICULO ACTIVOS
CREATE PROCEDURE BuscarArticuloActivo @codA VARCHAR(10)
AS
BEGIN
    SELECT *
	FROM Articulo
    WHERE codigoArt = @codA AND activoA = 1
END
GO

--  BUSCAR ARTICULO TODOS
CREATE PROCEDURE BuscarArticuloTodos @codA VARCHAR(10)
AS
BEGIN
    SELECT *
	FROM Articulo
    WHERE codigoArt = @codA
END
GO

--  LISTAR ARTICULOS solo activos
CREATE PROCEDURE ListarArticulos
AS
BEGIN
    SELECT *
	FROM Articulo
    WHERE activoA = 1
END
GO


--------------------------------------------- VENTA - LINEAS - VENTAESTADO

--  ALTA LINEA
CREATE PROCEDURE AltaLinea @nroV INT, @codA VARCHAR(10), @cant INT
AS
BEGIN
	IF (NOT EXISTS (SELECT numVenta FROM Venta WHERE numVenta = @nroV))
		RETURN -1
	IF (NOT EXISTS (SELECT codigoArt FROM Articulo WHERE codigoArt = @codA AND activoA = 1))
		RETURN -2
	IF (EXISTS (SELECT nroVenta FROM Linea WHERE (nroVenta = @nroV AND codArt = @codA)))
		RETURN -3
	
	DECLARE @Error INT
	INSERT Linea(nroVenta, codArt, cant) VALUES(@nroV, @codA, @cant)	
	SET @Error=@@ERROR
	IF(@Error=0)
		RETURN 1
	ELSE
		RETURN -4
END
GO

--  LISTAR LINEAS
CREATE PROCEDURE ListarLineas @nroV INT
AS
BEGIN
    SELECT *
	FROM Linea
    WHERE nroVenta = @nroV
END
GO

--  ALTA VENTA 
CREATE PROCEDURE AltaVenta @dir VARCHAR(250), @pre INT, @ci INT
AS
BEGIN
	IF (NOT EXISTS (SELECT CICliente FROM Cliente WHERE CICliente = @ci))
		RETURN -1
	
	DECLARE @Error INT, @NumVenta INT
	
		INSERT Venta(dirEnvio, precioTotal, cedulaC) VALUES(@dir, @pre, @ci)
		SET @Error=@@ERROR
		IF(@Error<>0)
			RETURN -2
		
		SET @NumVenta = SCOPE_IDENTITY()
		-- Asigno estado "1" - Armado
		INSERT VentaEstado(codigoE, nroVenta) VALUES(1, @NumVenta)
		SET @Error=@@ERROR
		IF(@Error<>0)
			RETURN -3
	RETURN @NumVenta
END
GO

--  LISTAR VENTAS
CREATE PROCEDURE ListarVentas
AS
BEGIN
    SELECT *
	FROM Venta
END
GO

--  ACTUALIZAR ESTADO-VENTA
CREATE PROCEDURE ActualizarEstado @nroV INT
AS
BEGIN
    IF (NOT EXISTS (SELECT numVenta FROM Venta WHERE numVenta = @nroV))
		RETURN -1
	
	DECLARE @Error INT
	DECLARE @Var INT

	SELECT TOP 1 @Var = codigoE
	FROM VentaEstado
	WHERE nroVenta = @nroV
	ORDER BY fechaE DESC

	INSERT VentaEstado(codigoE, nroVenta) VALUES(@Var + 1, @nroV)
		SET @Error=@@ERROR
		IF(@Error<>0)
			RETURN -2
END
GO


--  LISTAR ESTADOS DE UNA VENTA
CREATE PROCEDURE ListarEstados @nroV INT
AS
BEGIN
    SELECT *
	FROM VentaEstado
    WHERE nroVenta = @nroV
END
GO

-- BUSCAR ESTADO
CREATE PROCEDURE BuscarEstado @codE INT
AS
BEGIN
    SELECT *
	FROM Estado
    WHERE codEstado = @codE
END
GO

-- LISTAR ESTADOS
CREATE PROCEDURE ListaEstados
AS
BEGIN
    SELECT *
	FROM Estado
END
GO

------------------------------------------------------------------------------------------------------------------
-------------------------------------                SP EMPLEADOS               ----------------------------------
------------------------------------------------------------------------------------------------------------------
EXEC AltaEmpleado 'niclapaz','Nicolas Lapaz','12345'
GO

EXEC AltaEmpleado 'calop','Carlos Lopez','54321'
GO

EXEC AltaEmpleado 'julfri','Julieta Frigerio','0826'
GO

EXEC AltaEmpleado 'sergipe','Sergio Perez','32321'
GO

EXEC AltaEmpleado 'matvilla','Matias Villa','4331'
GO

EXEC AltaEmpleado 'federico','Federico Rico','85964'
GO

EXEC AltaEmpleado 'marioyan','Mario Yañez','11333'
GO

EXEC AltaEmpleado 'ignasua','Ignacio Suarez','554433'
GO

EXEC AltaEmpleado 'peterfer','Peter Fernandez','12345'
GO

EXEC AltaEmpleado 'aldolema','Aldo Lema','12345'
GO