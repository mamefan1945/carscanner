package defpackage;

import java.util.concurrent.atomic.AtomicInteger;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class gp extends b02 implements Function2 {
    public boolean e;
    public final /* synthetic */ Flow[] f;
    public final /* synthetic */ int g;
    public final /* synthetic */ AtomicInteger h;
    public final /* synthetic */ ih i;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public gp(Flow[] flowArr, int i, AtomicInteger atomicInteger, ih ihVar, Continuation continuation) {
        super(2, continuation);
        this.f = flowArr;
        this.g = i;
        this.h = atomicInteger;
        this.i = ihVar;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new gp(this.f, this.g, this.h, this.i, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((gp) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        AtomicInteger atomicInteger = this.h;
        ih ihVar = this.i;
        try {
            if (!z) {
                d72.y(obj);
                Flow[] flowArr = this.f;
                int i = this.g;
                Flow flow = flowArr[i];
                fp fpVar = new fp(ihVar, i);
                this.e = true;
                if (flow.collect(fpVar, this) == qtVar) {
                    return qtVar;
                }
            } else {
                if (!z) {
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                d72.y(obj);
            }
            if (atomicInteger.decrementAndGet() == 0) {
                ihVar.b(null);
            }
            return w82.INSTANCE;
        } catch (Throwable th) {
            if (atomicInteger.decrementAndGet() == 0) {
                ihVar.b(null);
            }
            throw th;
        }
    }
}
