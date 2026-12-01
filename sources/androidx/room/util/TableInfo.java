package androidx.room.util;

import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.driver.SupportSQLiteConnection;
import com.google.android.gms.ads.AdError;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import defpackage.b50;
import defpackage.bz1;
import defpackage.ec0;
import defpackage.gt1;
import defpackage.gw;
import defpackage.im0;
import defpackage.kv0;
import defpackage.qw;
import defpackage.ty1;
import defpackage.u6;
import defpackage.uo;
import defpackage.uy1;
import defpackage.y40;
import defpackage.z40;
import java.util.ArrayList;
import java.util.Collection;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class TableInfo {
    public static final int CREATED_FROM_DATABASE = 2;
    public static final int CREATED_FROM_ENTITY = 1;
    public static final int CREATED_FROM_UNKNOWN = 0;
    public static final Companion Companion = new Companion(0);
    public final Map<String, Column> columns;
    public final Set<ForeignKey> foreignKeys;
    public final Set<Index> indices;
    public final String name;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ForeignKey {
        public final List<String> columnNames;
        public final String onDelete;
        public final String onUpdate;
        public final List<String> referenceColumnNames;
        public final String referenceTable;

        public ForeignKey(String str, String str2, String str3, List<String> list, List<String> list2) {
            str.getClass();
            str2.getClass();
            str3.getClass();
            list.getClass();
            list2.getClass();
            this.referenceTable = str;
            this.onDelete = str2;
            this.onUpdate = str3;
            this.columnNames = list;
            this.referenceColumnNames = list2;
        }

        public final boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!(obj instanceof ForeignKey)) {
                return false;
            }
            ForeignKey foreignKey = (ForeignKey) obj;
            if (im0.c(this.referenceTable, foreignKey.referenceTable) && im0.c(this.onDelete, foreignKey.onDelete) && im0.c(this.onUpdate, foreignKey.onUpdate) && im0.c(this.columnNames, foreignKey.columnNames)) {
                return im0.c(this.referenceColumnNames, foreignKey.referenceColumnNames);
            }
            return false;
        }

        public final int hashCode() {
            return this.referenceColumnNames.hashCode() + ((this.columnNames.hashCode() + ((this.onUpdate.hashCode() + ((this.onDelete.hashCode() + (this.referenceTable.hashCode() * 31)) * 31)) * 31)) * 31);
        }

        public final String toString() {
            return uy1.g(uy1.k("\n            |ForeignKey {\n            |   referenceTable = '" + this.referenceTable + "',\n            |   onDelete = '" + this.onDelete + "',\n            |   onUpdate = '" + this.onUpdate + "',\n            |   columnNames = {" + uy1.g(uo.L(uo.S(this.columnNames), ",", null, null, null, 62)).concat(uy1.g("},")) + "\n            |   referenceColumnNames = {" + uy1.g(uo.L(uo.S(this.referenceColumnNames), ",", null, null, null, 62)).concat(uy1.g(" }")) + "\n            |}\n        "));
        }
    }

    public TableInfo(String str, Map<String, Column> map, Set<ForeignKey> set, Set<Index> set2) {
        str.getClass();
        map.getClass();
        set.getClass();
        this.name = str;
        this.columns = map;
        this.foreignKeys = set;
        this.indices = set2;
    }

    public static final TableInfo read(SQLiteConnection sQLiteConnection, String str) {
        return Companion.read(sQLiteConnection, str);
    }

    public final boolean equals(Object obj) {
        Set<Index> set;
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof TableInfo)) {
            return false;
        }
        TableInfo tableInfo = (TableInfo) obj;
        if (!im0.c(this.name, tableInfo.name) || !im0.c(this.columns, tableInfo.columns) || !im0.c(this.foreignKeys, tableInfo.foreignKeys)) {
            return false;
        }
        Set<Index> set2 = this.indices;
        if (set2 == null || (set = tableInfo.indices) == null) {
            return true;
        }
        return im0.c(set2, set);
    }

    public final int hashCode() {
        return this.foreignKeys.hashCode() + ((this.columns.hashCode() + (this.name.hashCode() * 31)) * 31);
    }

    public final String toString() {
        Collection collectionT;
        StringBuilder sb = new StringBuilder("\n            |TableInfo {\n            |    name = '");
        sb.append(this.name);
        sb.append("',\n            |    columns = {");
        sb.append(TableInfoKt.b(uo.T(new u6((byte) 8), this.columns.values())));
        sb.append("\n            |    foreignKeys = {");
        sb.append(TableInfoKt.b(this.foreignKeys));
        sb.append("\n            |    indices = {");
        Set<Index> set = this.indices;
        if (set == null || (collectionT = uo.T(new u6((byte) 9), set)) == null) {
            collectionT = y40.INSTANCE;
        }
        sb.append(TableInfoKt.b(collectionT));
        sb.append("\n            |}\n        ");
        return uy1.k(sb.toString());
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Column {
        public static final Companion Companion = new Companion(0);
        public final int affinity;
        public final int createdFrom;
        public final String defaultValue;
        public final String name;
        public final boolean notNull;
        public final int primaryKeyPosition;
        public final String type;

        public Column(String str, String str2, boolean z, int i, String str3, int i2) {
            str.getClass();
            str2.getClass();
            this.name = str;
            this.type = str2;
            this.notNull = z;
            this.primaryKeyPosition = i;
            this.defaultValue = str3;
            this.createdFrom = i2;
            String upperCase = str2.toUpperCase(Locale.ROOT);
            upperCase.getClass();
            int i3 = 2;
            if (ty1.v(0, 2, upperCase, "INT", false) >= 0) {
                i3 = 3;
            } else if (ty1.v(0, 2, upperCase, "CHAR", false) < 0 && ty1.v(0, 2, upperCase, "CLOB", false) < 0 && ty1.v(0, 2, upperCase, "TEXT", false) < 0) {
                i3 = ty1.v(0, 2, upperCase, "BLOB", false) >= 0 ? 5 : (ty1.v(0, 2, upperCase, "REAL", false) < 0 && ty1.v(0, 2, upperCase, "FLOA", false) < 0 && ty1.v(0, 2, upperCase, "DOUB", false) < 0) ? 1 : 4;
            }
            this.affinity = i3;
        }

        public static final boolean defaultValueEquals(String str, String str2) {
            return Companion.defaultValueEquals(str, str2);
        }

        public final boolean equals(Object obj) {
            if (this != obj) {
                if (!(obj instanceof Column)) {
                    return false;
                }
                Column column = (Column) obj;
                if (isPrimaryKey() != column.isPrimaryKey() || !im0.c(this.name, column.name) || this.notNull != column.notNull) {
                    return false;
                }
                String str = this.defaultValue;
                String str2 = column.defaultValue;
                if (this.createdFrom == 1 && column.createdFrom == 2 && str != null && !TableInfoKt.a(str, str2)) {
                    return false;
                }
                if (this.createdFrom == 2 && column.createdFrom == 1 && str2 != null && !TableInfoKt.a(str2, str)) {
                    return false;
                }
                int i = this.createdFrom;
                if (i != 0 && i == column.createdFrom) {
                    if (str != null) {
                        if (!TableInfoKt.a(str, str2)) {
                            return false;
                        }
                    } else if (str2 != null) {
                        return false;
                    }
                }
                if (this.affinity != column.affinity) {
                    return false;
                }
            }
            return true;
        }

        public final int hashCode() {
            return (((((this.name.hashCode() * 31) + this.affinity) * 31) + (this.notNull ? 1231 : 1237)) * 31) + this.primaryKeyPosition;
        }

        public final boolean isPrimaryKey() {
            return this.primaryKeyPosition > 0;
        }

        public final String toString() {
            StringBuilder sb = new StringBuilder("\n            |Column {\n            |   name = '");
            sb.append(this.name);
            sb.append("',\n            |   type = '");
            sb.append(this.type);
            sb.append("',\n            |   affinity = '");
            sb.append(this.affinity);
            sb.append("',\n            |   notNull = '");
            sb.append(this.notNull);
            sb.append("',\n            |   primaryKeyPosition = '");
            sb.append(this.primaryKeyPosition);
            sb.append("',\n            |   defaultValue = '");
            String str = this.defaultValue;
            if (str == null) {
                str = AdError.UNDEFINED_DOMAIN;
            }
            sb.append(str);
            sb.append("'\n            |}\n        ");
            return uy1.g(uy1.k(sb.toString()));
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Companion {
            public /* synthetic */ Companion(int i) {
                this();
            }

            public final boolean defaultValueEquals(String str, String str2) {
                str.getClass();
                return TableInfoKt.a(str, str2);
            }

            private Companion() {
            }
        }

        /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
        public Column(String str, String str2, boolean z, int i) {
            this(str, str2, z, i, null, 0);
            str.getClass();
            str2.getClass();
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Index {
        public static final Companion Companion = new Companion(0);
        public static final String DEFAULT_PREFIX = "index_";
        public final List<String> columns;
        public final String name;
        public List<String> orders;
        public final boolean unique;

        /* JADX WARN: Multi-variable type inference failed */
        /* JADX WARN: Type inference failed for: r4v0, types: [java.lang.Object, java.util.Collection, java.util.List<java.lang.String>] */
        /* JADX WARN: Type inference failed for: r4v1, types: [java.util.List<java.lang.String>] */
        /* JADX WARN: Type inference failed for: r4v2, types: [java.util.ArrayList] */
        public Index(String str, boolean z, List<String> list, List<String> list2) {
            str.getClass();
            list.getClass();
            list2.getClass();
            this.name = str;
            this.unique = z;
            this.columns = list;
            this.orders = list2;
            if (list2.isEmpty()) {
                int size = list.size();
                list2 = new ArrayList<>(size);
                for (int i = 0; i < size; i++) {
                    list2.add("ASC");
                }
            }
            this.orders = list2;
        }

        public final boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!(obj instanceof Index)) {
                return false;
            }
            Index index = (Index) obj;
            if (this.unique == index.unique && im0.c(this.columns, index.columns) && im0.c(this.orders, index.orders)) {
                return bz1.t(this.name, DEFAULT_PREFIX) ? bz1.t(index.name, DEFAULT_PREFIX) : im0.c(this.name, index.name);
            }
            return false;
        }

        public final int hashCode() {
            return this.orders.hashCode() + ((this.columns.hashCode() + ((((bz1.t(this.name, DEFAULT_PREFIX) ? -1184239155 : this.name.hashCode()) * 31) + (this.unique ? 1 : 0)) * 31)) * 31);
        }

        public final String toString() {
            return uy1.g(uy1.k("\n            |Index {\n            |   name = '" + this.name + "',\n            |   unique = '" + this.unique + "',\n            |   columns = {" + uy1.g(uo.L(this.columns, ",", null, null, null, 62)).concat(uy1.g("},")) + "\n            |   orders = {" + uy1.g(uo.L(this.orders, ",", null, null, null, 62)).concat(uy1.g(" }")) + "\n            |}\n        "));
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Companion {
            public /* synthetic */ Companion(int i) {
                this();
            }

            private Companion() {
            }
        }

        public Index(String str, boolean z, List<String> list) {
            str.getClass();
            list.getClass();
            int size = list.size();
            ArrayList arrayList = new ArrayList(size);
            for (int i = 0; i < size; i++) {
                arrayList.add("ASC");
            }
            this(str, z, list, arrayList);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final TableInfo read(SQLiteConnection sQLiteConnection, String str) throws Exception {
            long j;
            Map mapB;
            gt1 gt1Var;
            sQLiteConnection.getClass();
            str.getClass();
            SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("PRAGMA table_info(`" + str + "`)");
            try {
                long j2 = 0;
                if (sQLiteStatementPrepare.step()) {
                    int iColumnIndexOf = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare, AppMeasurementSdk.ConditionalUserProperty.NAME);
                    int iColumnIndexOf2 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare, "type");
                    int iColumnIndexOf3 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare, "notnull");
                    int iColumnIndexOf4 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare, "pk");
                    int iColumnIndexOf5 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare, "dflt_value");
                    kv0 kv0Var = new kv0();
                    while (true) {
                        String text = sQLiteStatementPrepare.getText(iColumnIndexOf);
                        j = j2;
                        kv0Var.put(text, new Column(text, sQLiteStatementPrepare.getText(iColumnIndexOf2), sQLiteStatementPrepare.getLong(iColumnIndexOf3) != j2, (int) sQLiteStatementPrepare.getLong(iColumnIndexOf4), sQLiteStatementPrepare.isNull(iColumnIndexOf5) ? null : sQLiteStatementPrepare.getText(iColumnIndexOf5), 2));
                        if (!sQLiteStatementPrepare.step()) {
                            break;
                        }
                        j2 = j;
                    }
                    mapB = kv0Var.b();
                    gw.b(sQLiteStatementPrepare, null);
                } else {
                    mapB = z40.INSTANCE;
                    mapB.getClass();
                    gw.b(sQLiteStatementPrepare, null);
                    j = 0;
                }
                SQLiteStatement sQLiteStatementPrepare2 = sQLiteConnection.prepare("PRAGMA foreign_key_list(`" + str + "`)");
                try {
                    int iColumnIndexOf6 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare2, "id");
                    int iColumnIndexOf7 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare2, "seq");
                    int iColumnIndexOf8 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare2, "table");
                    int iColumnIndexOf9 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare2, "on_delete");
                    int iColumnIndexOf10 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare2, "on_update");
                    List listB = SchemaInfoUtilKt.b(sQLiteStatementPrepare2);
                    sQLiteStatementPrepare2.reset();
                    gt1 gt1Var2 = new gt1();
                    while (sQLiteStatementPrepare2.step()) {
                        if (sQLiteStatementPrepare2.getLong(iColumnIndexOf7) == j) {
                            int i = (int) sQLiteStatementPrepare2.getLong(iColumnIndexOf6);
                            ArrayList arrayList = new ArrayList();
                            ArrayList arrayList2 = new ArrayList();
                            int i2 = iColumnIndexOf6;
                            ArrayList arrayList3 = new ArrayList();
                            for (Object obj : listB) {
                                int i3 = iColumnIndexOf7;
                                List list = listB;
                                if (((ec0) obj).a == i) {
                                    arrayList3.add(obj);
                                }
                                iColumnIndexOf7 = i3;
                                listB = list;
                            }
                            int i4 = iColumnIndexOf7;
                            List list2 = listB;
                            int size = arrayList3.size();
                            int i5 = 0;
                            while (i5 < size) {
                                Object obj2 = arrayList3.get(i5);
                                i5++;
                                ec0 ec0Var = (ec0) obj2;
                                arrayList.add(ec0Var.c);
                                arrayList2.add(ec0Var.d);
                                arrayList3 = arrayList3;
                            }
                            gt1Var2.add(new ForeignKey(sQLiteStatementPrepare2.getText(iColumnIndexOf8), sQLiteStatementPrepare2.getText(iColumnIndexOf9), sQLiteStatementPrepare2.getText(iColumnIndexOf10), arrayList, arrayList2));
                            iColumnIndexOf6 = i2;
                            iColumnIndexOf7 = i4;
                            listB = list2;
                        }
                    }
                    gt1 gt1VarA = gw.a(gt1Var2);
                    gw.b(sQLiteStatementPrepare2, null);
                    SQLiteStatement sQLiteStatementPrepare3 = sQLiteConnection.prepare("PRAGMA index_list(`" + str + "`)");
                    try {
                        int iColumnIndexOf11 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare3, AppMeasurementSdk.ConditionalUserProperty.NAME);
                        int iColumnIndexOf12 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare3, AppMeasurementSdk.ConditionalUserProperty.ORIGIN);
                        int iColumnIndexOf13 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare3, "unique");
                        if (iColumnIndexOf11 == -1 || iColumnIndexOf12 == -1 || iColumnIndexOf13 == -1) {
                            gw.b(sQLiteStatementPrepare3, null);
                            gt1Var = null;
                        } else {
                            gt1 gt1Var3 = new gt1();
                            while (sQLiteStatementPrepare3.step()) {
                                if ("c".equals(sQLiteStatementPrepare3.getText(iColumnIndexOf12))) {
                                    Index indexC = SchemaInfoUtilKt.c(sQLiteConnection, sQLiteStatementPrepare3.getText(iColumnIndexOf11), sQLiteStatementPrepare3.getLong(iColumnIndexOf13) == 1);
                                    if (indexC == null) {
                                        gw.b(sQLiteStatementPrepare3, null);
                                        gt1Var = null;
                                    } else {
                                        gt1Var3.add(indexC);
                                    }
                                }
                            }
                            gt1 gt1VarA2 = gw.a(gt1Var3);
                            gw.b(sQLiteStatementPrepare3, null);
                            gt1Var = gt1VarA2;
                        }
                        return new TableInfo(str, mapB, gt1VarA, gt1Var);
                    } catch (Throwable th) {
                        try {
                            throw th;
                        } catch (Throwable th2) {
                            gw.b(sQLiteStatementPrepare3, th);
                            throw th2;
                        }
                    }
                } catch (Throwable th3) {
                    try {
                        throw th3;
                    } catch (Throwable th4) {
                        gw.b(sQLiteStatementPrepare2, th3);
                        throw th4;
                    }
                }
            } catch (Throwable th5) {
                try {
                    throw th5;
                } catch (Throwable th6) {
                    gw.b(sQLiteStatementPrepare, th5);
                    throw th6;
                }
            }
        }

        private Companion() {
        }

        public final TableInfo read(SupportSQLiteDatabase supportSQLiteDatabase, String str) {
            supportSQLiteDatabase.getClass();
            str.getClass();
            return read(new SupportSQLiteConnection(supportSQLiteDatabase), str);
        }
    }

    public static final TableInfo read(SupportSQLiteDatabase supportSQLiteDatabase, String str) {
        return Companion.read(supportSQLiteDatabase, str);
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public TableInfo(String str, Map<String, Column> map, Set<ForeignKey> set) {
        this(str, map, set, b50.INSTANCE);
        str.getClass();
        map.getClass();
        set.getClass();
    }

    public /* synthetic */ TableInfo(String str, Map map, Set set, Set set2, int i, qw qwVar) {
        this(str, map, set, (i & 8) != 0 ? null : set2);
    }
}
