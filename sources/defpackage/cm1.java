package defpackage;

import androidx.room.r;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteOpenHelper;
import androidx.sqlite.driver.SupportSQLiteConnection;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cm1 extends SupportSQLiteOpenHelper.Callback {
    public final /* synthetic */ r a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public cm1(r rVar, int i) {
        super(i);
        this.a = rVar;
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper.Callback
    public final void onCreate(SupportSQLiteDatabase supportSQLiteDatabase) throws Exception {
        supportSQLiteDatabase.getClass();
        this.a.onCreate(new SupportSQLiteConnection(supportSQLiteDatabase));
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper.Callback
    public final void onDowngrade(SupportSQLiteDatabase supportSQLiteDatabase, int i, int i2) throws Exception {
        supportSQLiteDatabase.getClass();
        onUpgrade(supportSQLiteDatabase, i, i2);
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper.Callback
    public final void onOpen(SupportSQLiteDatabase supportSQLiteDatabase) throws Exception {
        supportSQLiteDatabase.getClass();
        SupportSQLiteConnection supportSQLiteConnection = new SupportSQLiteConnection(supportSQLiteDatabase);
        r rVar = this.a;
        rVar.onOpen(supportSQLiteConnection);
        rVar.h = supportSQLiteDatabase;
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper.Callback
    public final void onUpgrade(SupportSQLiteDatabase supportSQLiteDatabase, int i, int i2) throws Exception {
        supportSQLiteDatabase.getClass();
        this.a.onMigrate(new SupportSQLiteConnection(supportSQLiteDatabase), i, i2);
    }
}
