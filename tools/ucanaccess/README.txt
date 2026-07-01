Per usare UCanAccess senza OLE DB:

1. Installa Java x64.
   Consigliato: Eclipse Temurin JDK 17 o superiore.

2. Scarica il pacchetto binario di UCanAccess.
   Esempio: UCanAccess-5.0.1-bin.zip

3. Estrai tutti i file .jar di UCanAccess e delle sue dipendenze in questa cartella
   oppure in una sua sottocartella.

4. Riavvia ExcelToSql.

L'app cerchera' automaticamente:
- java.exe tramite JAVA_HOME oppure PATH
- tutti i file .jar sotto tools\ucanaccess
- il file AccessTableReader.java in questa cartella

Se Java e i jar sono presenti, la lettura delle tabelle Access provera' prima UCanAccess
e solo dopo OLE DB.
