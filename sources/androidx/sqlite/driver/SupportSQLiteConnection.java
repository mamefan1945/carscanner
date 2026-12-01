package androidx.sqlite.driver;

import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.sqlite.db.SupportSQLiteDatabase;
import defpackage.b2;
import defpackage.uz1;
import defpackage.zz1;
import java.io.IOException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SupportSQLiteConnection implements SQLiteConnection {
    public final SupportSQLiteDatabase a;

    public SupportSQLiteConnection(SupportSQLiteDatabase supportSQLiteDatabase) {
        supportSQLiteDatabase.getClass();
        this.a = supportSQLiteDatabase;
    }

    @Override // java.lang.AutoCloseable
    public void close() throws IOException {
        this.a.close();
    }

    public final SupportSQLiteDatabase getDb() {
        return this.a;
    }

    @Override // androidx.sqlite.SQLiteConnection
    public boolean inTransaction() {
        return this.a.inTransaction();
    }

    @Override // androidx.sqlite.SQLiteConnection
    public SQLiteStatement prepare(String str) {
        str.getClass();
        SupportSQLiteDatabase supportSQLiteDatabase = this.a;
        if (!supportSQLiteDatabase.isOpen()) {
            throw b2.h(21, "connection is closed");
        }
        zz1.Companion.getClass();
        return uz1.a(supportSQLiteDatabase, str);
    }
}
