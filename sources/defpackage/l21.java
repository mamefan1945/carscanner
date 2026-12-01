package defpackage;

import java.util.concurrent.atomic.AtomicReferenceFieldUpdater;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class l21 implements ej, ee2 {
    public final /* synthetic */ m21 a;
    public final gj cont;
    public final Object owner = null;

    public l21(m21 m21Var, gj gjVar) {
        this.a = m21Var;
        this.cont = gjVar;
    }

    @Override // defpackage.ee2
    public final void a(js1 js1Var, int i) {
        this.cont.a(js1Var, i);
    }

    @Override // defpackage.ej
    public final i02 d(Object obj, hf0 hf0Var) {
        gj gjVar = this.cont;
        m21 m21Var = this.a;
        i02 i02VarD = gjVar.d((w82) obj, new dh(m21Var, this, (byte) 1));
        if (i02VarD != null) {
            m21.i.set(m21Var, this.owner);
        }
        return i02VarD;
    }

    @Override // defpackage.ej
    public final void f(at atVar, Object obj) {
        this.cont.f(atVar, (w82) obj);
    }

    @Override // defpackage.ej
    public final void g(Function1 function1) {
        this.cont.g(function1);
    }

    @Override // kotlin.coroutines.Continuation
    public final CoroutineContext getContext() {
        return this.cont.b;
    }

    @Override // defpackage.ej
    public final void h(Object obj, hf0 hf0Var) {
        AtomicReferenceFieldUpdater atomicReferenceFieldUpdater = m21.i;
        Object obj2 = this.owner;
        m21 m21Var = this.a;
        atomicReferenceFieldUpdater.set(m21Var, obj2);
        gj gjVar = this.cont;
        gjVar.C((w82) obj, gjVar.resumeMode, new fj(new kc(m21Var, this, (byte) 3), (byte) 0));
    }

    @Override // defpackage.ej
    public final void o(Object obj) {
        this.cont.o(obj);
    }

    @Override // kotlin.coroutines.Continuation
    public final void resumeWith(Object obj) {
        this.cont.resumeWith(obj);
    }
}
