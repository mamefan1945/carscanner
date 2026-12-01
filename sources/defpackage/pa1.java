package defpackage;

import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteDriver;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pa1 implements vq {
    public final SQLiteDriver a;
    public final String b;
    public final Function2 c;
    public final j02 d = new j02(new ob(this, 11));

    public pa1(SQLiteDriver sQLiteDriver, String str, Function2 function2) {
        this.a = sQLiteDriver;
        this.b = str;
        this.c = function2;
    }

    @Override // java.lang.AutoCloseable
    public final void close() throws Exception {
        j02 j02Var = this.d;
        if (j02Var.b != i82.INSTANCE) {
            ((SQLiteConnection) j02Var.getValue()).close();
        }
    }

    @Override // defpackage.vq
    public final Object p(boolean z, Function2 function2, Continuation continuation) {
        oa1 oa1Var = (oa1) continuation.getContext().get(oa1.Key);
        Continuation continuation2 = null;
        ma1 ma1Var = oa1Var != null ? oa1Var.a : null;
        if (ma1Var != null) {
            return function2.invoke(ma1Var, continuation);
        }
        ma1 ma1Var2 = new ma1(this.c, (SQLiteConnection) this.d.getValue());
        return oh.b(new oa1(ma1Var2), new hl(function2, ma1Var2, continuation2, (byte) 12), continuation);
    }
}
