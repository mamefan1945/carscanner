package defpackage;

import androidx.room.RoomDatabase;
import androidx.sqlite.db.SupportSQLiteOpenHelper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ye1 implements SupportSQLiteOpenHelper.Factory {
    public final SupportSQLiteOpenHelper.Factory a;
    public final qs b;
    public final RoomDatabase.QueryCallback c;

    public ye1(SupportSQLiteOpenHelper.Factory factory, qs qsVar, RoomDatabase.QueryCallback queryCallback) {
        queryCallback.getClass();
        this.a = factory;
        this.b = qsVar;
        this.c = queryCallback;
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper.Factory
    public final SupportSQLiteOpenHelper create(SupportSQLiteOpenHelper.Configuration configuration) {
        configuration.getClass();
        return new xe1(this.a.create(configuration), this.b, this.c);
    }
}
