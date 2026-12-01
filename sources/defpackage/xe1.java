package defpackage;

import androidx.room.RoomDatabase;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteOpenHelper;
import java.io.IOException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xe1 implements SupportSQLiteOpenHelper, xx {
    public final SupportSQLiteOpenHelper a;
    public final qs b;
    public final RoomDatabase.QueryCallback c;

    public xe1(SupportSQLiteOpenHelper supportSQLiteOpenHelper, qs qsVar, RoomDatabase.QueryCallback queryCallback) {
        supportSQLiteOpenHelper.getClass();
        queryCallback.getClass();
        this.a = supportSQLiteOpenHelper;
        this.b = qsVar;
        this.c = queryCallback;
    }

    @Override // defpackage.xx
    public final SupportSQLiteOpenHelper a() {
        return this.a;
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() throws IOException {
        this.a.close();
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final String getDatabaseName() {
        return this.a.getDatabaseName();
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final void setWriteAheadLoggingEnabled(boolean z) {
        this.a.setWriteAheadLoggingEnabled(z);
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final SupportSQLiteDatabase x() {
        return new we1(this.a.x(), this.b, this.c);
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final SupportSQLiteDatabase y() {
        return new we1(this.a.y(), this.b, this.c);
    }
}
