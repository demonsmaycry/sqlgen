import java.sql.Connection;
import java.sql.DatabaseMetaData;
import java.sql.DriverManager;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.ResultSetMetaData;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.TreeSet;

public class AccessTableReader {
    public static void main(String[] args) throws Exception {
        if (args.length < 2) {
            System.err.println("Usage: AccessTableReader tables <access-file> | dump <access-file> <table>");
            System.exit(2);
        }

        String mode = args[0];
        String accessFile = args[1];
        String url = "jdbc:ucanaccess://" + accessFile.replace("\\", "/");
        Class.forName("net.ucanaccess.jdbc.UcanaccessDriver");

        try (Connection connection = DriverManager.getConnection(url)) {
            if ("tables".equalsIgnoreCase(mode)) {
                printTables(connection);
                return;
            }

            if ("dump".equalsIgnoreCase(mode) && args.length >= 3) {
                printTable(connection, args[2]);
                return;
            }
        }

        System.err.println("Invalid command.");
        System.exit(2);
    }

    private static void printTables(Connection connection) throws Exception {
        TreeSet<String> tables = new TreeSet<>(String.CASE_INSENSITIVE_ORDER);
        DatabaseMetaData metaData = connection.getMetaData();

        try (ResultSet rs = metaData.getTables(null, null, "%", new String[] { "TABLE" })) {
            while (rs.next()) {
                String tableName = rs.getString("TABLE_NAME");
                if (tableName != null && !tableName.startsWith("MSys")) {
                    tables.add(tableName);
                }
            }
        }

        for (String table : tables) {
            System.out.println(table);
        }
    }

    private static void printTable(Connection connection, String tableName) throws Exception {
        try (PreparedStatement ps = connection.prepareStatement("SELECT * FROM [" + tableName + "]");
             ResultSet rs = ps.executeQuery()) {
            ResultSetMetaData metaData = rs.getMetaData();
            int columnCount = metaData.getColumnCount();
            StringBuilder header = new StringBuilder();

            for (int i = 1; i <= columnCount; i++) {
                if (i > 1) header.append('\t');
                header.append(escape(metaData.getColumnLabel(i)));
            }

            System.out.println(header);

            while (rs.next()) {
                StringBuilder row = new StringBuilder();
                for (int i = 1; i <= columnCount; i++) {
                    if (i > 1) row.append('\t');
                    Object value = rs.getObject(i);
                    row.append(escape(formatValue(value)));
                }
                System.out.println(row);
            }
        }
    }

    private static String formatValue(Object value) {
        if (value == null) return "\\N";
        if (value instanceof Date) {
            return new SimpleDateFormat("yyyy-MM-dd HH:mm:ss").format((Date) value);
        }
        return String.valueOf(value);
    }

    private static String escape(String value) {
        return value.replace("\\", "\\\\").replace("\t", "\\t").replace("\n", "\\n").replace("\r", "\\r");
    }
}
