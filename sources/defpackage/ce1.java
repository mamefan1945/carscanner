package defpackage;

import androidx.sqlite.db.SupportSQLiteDatabase;
import kotlin.jvm.functions.Function1;
import kotlin.reflect.KCallable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class ce1 extends de1 implements qp0, Function1 {
    public ce1(String str, String str2) {
        super(ui.NO_RECEIVER, SupportSQLiteDatabase.class, str, str2, 0);
    }

    @Override // defpackage.ui
    public final KCallable d() {
        pj1.a.getClass();
        return this;
    }

    public Object g(Object obj) {
        return ((SupportSQLiteDatabase) obj).e();
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        return g(obj);
    }
}
