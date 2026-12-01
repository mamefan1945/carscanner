package defpackage;

import androidx.sqlite.db.SupportSQLiteOpenHelper;
import java.io.File;
import java.util.concurrent.Callable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lc1 implements SupportSQLiteOpenHelper.Factory {
    public final String a;
    public final File b;
    public final Callable c;
    public final SupportSQLiteOpenHelper.Factory d;

    public lc1(String str, File file, Callable callable, SupportSQLiteOpenHelper.Factory factory) {
        this.a = str;
        this.b = file;
        this.c = callable;
        this.d = factory;
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper.Factory
    public final SupportSQLiteOpenHelper create(SupportSQLiteOpenHelper.Configuration configuration) {
        configuration.getClass();
        return new kc1(configuration.context, this.a, this.b, this.c, configuration.callback.version, this.d.create(configuration));
    }
}
