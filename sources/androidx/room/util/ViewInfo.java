package androidx.room.util;

import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.driver.SupportSQLiteConnection;
import defpackage.gw;
import defpackage.im0;
import defpackage.uy1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ViewInfo {
    public static final Companion Companion = new Companion(0);
    public final String name;
    public final String sql;

    public ViewInfo(String str, String str2) {
        str.getClass();
        this.name = str;
        this.sql = str2;
    }

    public static final ViewInfo read(SQLiteConnection sQLiteConnection, String str) {
        return Companion.read(sQLiteConnection, str);
    }

    public final boolean equals(Object obj) {
        boolean zC;
        if (this != obj) {
            if (obj instanceof ViewInfo) {
                ViewInfo viewInfo = (ViewInfo) obj;
                if (im0.c(this.name, viewInfo.name)) {
                    String str = this.sql;
                    String str2 = viewInfo.sql;
                    if (str != null) {
                        zC = im0.c(str, str2);
                    } else {
                        zC = str2 == null;
                    }
                    if (zC) {
                    }
                }
            }
            return false;
        }
        return true;
    }

    public final int hashCode() {
        int iHashCode = this.name.hashCode() * 31;
        String str = this.sql;
        return iHashCode + (str != null ? str.hashCode() : 0);
    }

    public final String toString() {
        return uy1.k("\n            |ViewInfo {\n            |   name = '" + this.name + "',\n            |   sql = '" + this.sql + "'\n            |}\n        ");
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final ViewInfo read(SQLiteConnection sQLiteConnection, String str) throws Exception {
            sQLiteConnection.getClass();
            str.getClass();
            SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("SELECT name, sql FROM sqlite_master WHERE type = 'view' AND name = '" + str + '\'');
            try {
                ViewInfo viewInfo = sQLiteStatementPrepare.step() ? new ViewInfo(sQLiteStatementPrepare.getText(0), sQLiteStatementPrepare.getText(1)) : new ViewInfo(str, null);
                gw.b(sQLiteStatementPrepare, null);
                return viewInfo;
            } catch (Throwable th) {
                try {
                    throw th;
                } catch (Throwable th2) {
                    gw.b(sQLiteStatementPrepare, th);
                    throw th2;
                }
            }
        }

        private Companion() {
        }

        public final ViewInfo read(SupportSQLiteDatabase supportSQLiteDatabase, String str) {
            supportSQLiteDatabase.getClass();
            str.getClass();
            return read(new SupportSQLiteConnection(supportSQLiteDatabase), str);
        }
    }

    public static final ViewInfo read(SupportSQLiteDatabase supportSQLiteDatabase, String str) {
        return Companion.read(supportSQLiteDatabase, str);
    }
}
