package defpackage;

import java.util.List;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bf1 extends b02 implements Function2 {
    public final /* synthetic */ cf1 e;
    public final /* synthetic */ List f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public bf1(cf1 cf1Var, List list, Continuation continuation) {
        super(2, continuation);
        this.e = cf1Var;
        this.f = list;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new bf1(this.e, this.f, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((bf1) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        d72.y(obj);
        this.e.c.a();
        return w82.INSTANCE;
    }
}
