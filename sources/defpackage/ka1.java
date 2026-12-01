package defpackage;

import androidx.sqlite.SQLiteStatement;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ka1 extends b02 implements Function1 {
    public final /* synthetic */ ma1 e;
    public final /* synthetic */ String f;
    public final /* synthetic */ Function1 g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ka1(ma1 ma1Var, String str, Function1 function1, Continuation continuation) {
        super(1, continuation);
        this.e = ma1Var;
        this.f = str;
        this.g = function1;
    }

    @Override // defpackage.je
    public final Continuation i(Continuation continuation) {
        return new ka1(this.e, this.f, this.g, continuation);
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        return ((ka1) i((Continuation) obj)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) throws Exception {
        d72.y(obj);
        SQLiteStatement sQLiteStatementPrepare = this.e.b.prepare(this.f);
        try {
            Object objInvoke = this.g.invoke(sQLiteStatementPrepare);
            gw.b(sQLiteStatementPrepare, null);
            return objInvoke;
        } catch (Throwable th) {
            try {
                throw th;
            } catch (Throwable th2) {
                gw.b(sQLiteStatementPrepare, th);
                throw th2;
            }
        }
    }
}
