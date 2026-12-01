package defpackage;

import androidx.sqlite.db.SupportSQLiteDatabase;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class hc extends ce1 {
    public static final hc INSTANCE = new hc("isWriteAheadLoggingEnabled", "isWriteAheadLoggingEnabled()Z");

    @Override // defpackage.ce1
    public final Object g(Object obj) {
        return Boolean.valueOf(((SupportSQLiteDatabase) obj).C());
    }
}
