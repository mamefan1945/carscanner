package androidx.room;

import defpackage.b02;
import defpackage.d72;
import defpackage.my1;
import defpackage.qt;
import defpackage.s52;
import defpackage.w82;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h extends b02 implements Function2 {
    public boolean e;
    public final /* synthetic */ InvalidationTracker f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public h(InvalidationTracker invalidationTracker, Continuation continuation) {
        super(2, continuation);
        this.f = invalidationTracker;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new h(this.f, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((h) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        if (!z) {
            d72.y(obj);
            s52 s52Var = this.f.c;
            this.e = true;
            if (s52Var.g(this) == qtVar) {
                return qtVar;
            }
        } else {
            if (!z) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(obj);
        }
        return w82.INSTANCE;
    }
}
