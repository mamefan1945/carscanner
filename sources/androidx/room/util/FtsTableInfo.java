package androidx.room.util;

import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.driver.SupportSQLiteConnection;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import defpackage.gt1;
import defpackage.gw;
import defpackage.im0;
import defpackage.uo;
import defpackage.uy1;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class FtsTableInfo {
    public static final Companion Companion = new Companion(0);
    public final Set<String> columns;
    public final String name;
    public final Set<String> options;

    public FtsTableInfo(String str, Set<String> set, Set<String> set2) {
        str.getClass();
        set.getClass();
        set2.getClass();
        this.name = str;
        this.columns = set;
        this.options = set2;
    }

    public static final FtsTableInfo read(SQLiteConnection sQLiteConnection, String str) {
        return Companion.read(sQLiteConnection, str);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof FtsTableInfo)) {
            return false;
        }
        FtsTableInfo ftsTableInfo = (FtsTableInfo) obj;
        if (im0.c(this.name, ftsTableInfo.name) && im0.c(this.columns, ftsTableInfo.columns)) {
            return im0.c(this.options, ftsTableInfo.options);
        }
        return false;
    }

    public final int hashCode() {
        return this.options.hashCode() + ((this.columns.hashCode() + (this.name.hashCode() * 31)) * 31);
    }

    public final String toString() {
        return uy1.k("\n            |FtsTableInfo {\n            |   name = '" + this.name + "',\n            |   columns = {" + TableInfoKt.b(uo.S(this.columns)) + "\n            |   options = {" + TableInfoKt.b(uo.S(this.options)) + "\n            |}\n        ");
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final FtsTableInfo read(SQLiteConnection sQLiteConnection, String str) throws Exception {
            sQLiteConnection.getClass();
            str.getClass();
            gt1 gt1Var = new gt1();
            SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("PRAGMA table_info(`" + str + "`)");
            try {
                if (sQLiteStatementPrepare.step()) {
                    int iColumnIndexOf = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare, AppMeasurementSdk.ConditionalUserProperty.NAME);
                    do {
                        gt1Var.add(sQLiteStatementPrepare.getText(iColumnIndexOf));
                    } while (sQLiteStatementPrepare.step());
                }
                gw.b(sQLiteStatementPrepare, null);
                gt1 gt1VarA = gw.a(gt1Var);
                SQLiteStatement sQLiteStatementPrepare2 = sQLiteConnection.prepare("SELECT * FROM sqlite_master WHERE `name` = '" + str + '\'');
                try {
                    String text = sQLiteStatementPrepare2.step() ? sQLiteStatementPrepare2.getText(SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare2, "sql")) : "";
                    gw.b(sQLiteStatementPrepare2, null);
                    return new FtsTableInfo(str, gt1VarA, (Set<String>) SchemaInfoUtilKt.a(text));
                } catch (Throwable th) {
                    try {
                        throw th;
                    } catch (Throwable th2) {
                        gw.b(sQLiteStatementPrepare2, th);
                        throw th2;
                    }
                }
            } catch (Throwable th3) {
                try {
                    throw th3;
                } catch (Throwable th4) {
                    gw.b(sQLiteStatementPrepare, th3);
                    throw th4;
                }
            }
        }

        private Companion() {
        }

        public final FtsTableInfo read(SupportSQLiteDatabase supportSQLiteDatabase, String str) {
            supportSQLiteDatabase.getClass();
            str.getClass();
            return read(new SupportSQLiteConnection(supportSQLiteDatabase), str);
        }
    }

    public static final FtsTableInfo read(SupportSQLiteDatabase supportSQLiteDatabase, String str) {
        return Companion.read(supportSQLiteDatabase, str);
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public FtsTableInfo(String str, Set<String> set, String str2) {
        this(str, set, (Set<String>) SchemaInfoUtilKt.a(str2));
        str.getClass();
        set.getClass();
        str2.getClass();
    }
}
