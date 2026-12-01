package androidx.room;

import defpackage.b02;
import defpackage.d72;
import defpackage.gj;
import defpackage.rl1;
import defpackage.w82;
import java.util.concurrent.Callable;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e extends b02 implements Function2 {
    public final /* synthetic */ Callable e;
    public final /* synthetic */ gj f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public e(Callable callable, gj gjVar, Continuation continuation) {
        super(2, continuation);
        this.e = callable;
        this.f = gjVar;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new e(this.e, this.f, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((e) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        gj gjVar = this.f;
        d72.y(obj);
        try {
            gjVar.resumeWith(this.e.call());
        } catch (Throwable th) {
            gjVar.resumeWith(new rl1(th));
        }
        return w82.INSTANCE;
    }
}
