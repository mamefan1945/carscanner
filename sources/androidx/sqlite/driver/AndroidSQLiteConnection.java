package androidx.sqlite.driver;

import android.database.sqlite.SQLiteDatabase;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import defpackage.b2;
import defpackage.je0;
import defpackage.uz1;
import defpackage.zz1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AndroidSQLiteConnection implements SQLiteConnection {
    public final SQLiteDatabase a;

    public AndroidSQLiteConnection(SQLiteDatabase sQLiteDatabase) {
        sQLiteDatabase.getClass();
        this.a = sQLiteDatabase;
    }

    @Override // java.lang.AutoCloseable
    public void close() {
        this.a.close();
    }

    public final SQLiteDatabase getDb() {
        return this.a;
    }

    @Override // androidx.sqlite.SQLiteConnection
    public boolean inTransaction() {
        return this.a.inTransaction();
    }

    @Override // androidx.sqlite.SQLiteConnection
    public SQLiteStatement prepare(String str) {
        str.getClass();
        SQLiteDatabase sQLiteDatabase = this.a;
        if (!sQLiteDatabase.isOpen()) {
            throw b2.h(21, "connection is closed");
        }
        uz1 uz1Var = zz1.Companion;
        je0 je0Var = new je0(sQLiteDatabase);
        uz1Var.getClass();
        return uz1.a(je0Var, str);
    }
}
