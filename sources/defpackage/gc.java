package defpackage;

import androidx.sqlite.db.SupportSQLiteDatabase;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class gc extends of0 implements Function1 {
    public static final gc INSTANCE = new gc(1, SupportSQLiteDatabase.class, "inTransaction", "inTransaction()Z", 0);

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        SupportSQLiteDatabase supportSQLiteDatabase = (SupportSQLiteDatabase) obj;
        supportSQLiteDatabase.getClass();
        return Boolean.valueOf(supportSQLiteDatabase.inTransaction());
    }
}
