package androidx.room.migration;

import androidx.sqlite.db.SupportSQLiteDatabase;
import defpackage.r01;
import defpackage.w82;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MigrationKt {
    public static final Migration Migration(int i, int i2, Function1<? super SupportSQLiteDatabase, w82> function1) {
        function1.getClass();
        return new r01(i, i2, function1);
    }
}
