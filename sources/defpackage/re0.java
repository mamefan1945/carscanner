package defpackage;

import android.content.Context;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteOpenHelper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class re0 implements SupportSQLiteOpenHelper {
    public static final ke0 Companion = new ke0();
    public final Context a;
    public final String b;
    public final SupportSQLiteOpenHelper.Callback c;
    public final boolean d;
    public final boolean e;
    public final j02 f;
    public boolean g;

    public re0(Context context, String str, SupportSQLiteOpenHelper.Callback callback, boolean z, boolean z2) {
        context.getClass();
        callback.getClass();
        this.a = context;
        this.b = str;
        this.c = callback;
        this.d = z;
        this.e = z2;
        this.f = new j02(new ob(this, (byte) 4));
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() {
        if (this.f.b != i82.INSTANCE) {
            ((qe0) this.f.getValue()).close();
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final String getDatabaseName() {
        return this.b;
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final void setWriteAheadLoggingEnabled(boolean z) {
        if (this.f.b != i82.INSTANCE) {
            ((qe0) this.f.getValue()).setWriteAheadLoggingEnabled(z);
        }
        this.g = z;
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final SupportSQLiteDatabase x() {
        return ((qe0) this.f.getValue()).a(false);
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final SupportSQLiteDatabase y() {
        return ((qe0) this.f.getValue()).a(true);
    }
}
