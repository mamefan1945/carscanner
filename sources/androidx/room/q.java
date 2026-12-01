package androidx.room;

import androidx.sqlite.db.SupportSQLiteDatabase;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q extends RoomDatabase.Callback {
    public final /* synthetic */ defpackage.i a;

    public q(defpackage.i iVar) {
        this.a = iVar;
    }

    @Override // androidx.room.RoomDatabase.Callback
    public final void onOpen(SupportSQLiteDatabase supportSQLiteDatabase) {
        supportSQLiteDatabase.getClass();
        this.a.invoke(supportSQLiteDatabase);
    }
}
