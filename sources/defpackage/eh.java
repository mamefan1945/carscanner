package defpackage;

import java.util.concurrent.atomic.AtomicReferenceFieldUpdater;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class eh implements ee2 {
    public Object a = kh.n;
    public gj b;
    public final /* synthetic */ ih c;

    public eh(ih ihVar) {
        this.c = ihVar;
    }

    @Override // defpackage.ee2
    public final void a(js1 js1Var, int i) {
        gj gjVar = this.b;
        if (gjVar != null) {
            gjVar.a(js1Var, i);
        }
    }

    public final Object b(ja0 ja0Var) throws Throwable {
        pl plVar;
        Boolean bool;
        pl plVar2;
        Object obj = this.a;
        boolean z = true;
        if (obj == kh.n || obj == kh.j) {
            AtomicReferenceFieldUpdater atomicReferenceFieldUpdater = ih.g;
            ih ihVar = this.c;
            pl plVar3 = (pl) atomicReferenceFieldUpdater.get(ihVar);
            while (true) {
                byte b = 0;
                if (ihVar.v()) {
                    this.a = kh.j;
                    Throwable thO = ihVar.o();
                    if (thO == null) {
                        z = false;
                        break;
                    }
                    int i = mx1.a;
                    throw thO;
                }
                long andIncrement = ih.c.getAndIncrement(ihVar);
                long j = kh.SEGMENT_SIZE;
                long j2 = andIncrement / j;
                int i2 = (int) (andIncrement % j);
                if (plVar3.id != j2) {
                    pl plVarI = ihVar.i(j2, plVar3);
                    if (plVarI == null) {
                        continue;
                    } else {
                        plVar = plVarI;
                    }
                } else {
                    plVar = plVar3;
                }
                Object objH = ihVar.H(plVar, i2, andIncrement, null);
                i02 i02Var = kh.k;
                dh dhVar = null;
                if (objH == i02Var) {
                    my1.k("unreachable");
                    return null;
                }
                i02 i02Var2 = kh.m;
                if (objH != i02Var2) {
                    if (objH != kh.l) {
                        plVar.b();
                        this.a = objH;
                        break;
                    }
                    gj gjVarH = aj2.h(pl0.v(ja0Var));
                    try {
                        this.b = gjVarH;
                        Object objH2 = ihVar.H(plVar, i2, andIncrement, this);
                        if (objH2 != i02Var) {
                            if (objH2 == i02Var2) {
                                if (andIncrement < ihVar.r()) {
                                    plVar.b();
                                }
                                pl plVar4 = (pl) ih.g.get(ihVar);
                                while (true) {
                                    if (ihVar.v()) {
                                        gj gjVar = this.b;
                                        gjVar.getClass();
                                        this.b = null;
                                        this.a = kh.j;
                                        Throwable thO2 = ihVar.o();
                                        if (thO2 != null) {
                                            gjVar.resumeWith(new rl1(thO2));
                                            break;
                                        }
                                        gjVar.resumeWith(Boolean.FALSE);
                                        break;
                                    }
                                    long andIncrement2 = ih.c.getAndIncrement(ihVar);
                                    long j3 = kh.SEGMENT_SIZE;
                                    long j4 = andIncrement2 / j3;
                                    int i3 = (int) (andIncrement2 % j3);
                                    if (plVar4.id != j4) {
                                        pl plVarI2 = ihVar.i(j4, plVar4);
                                        if (plVarI2 != null) {
                                            plVar2 = plVarI2;
                                        }
                                    } else {
                                        plVar2 = plVar4;
                                    }
                                    Object objH3 = ihVar.H(plVar2, i3, andIncrement2, this);
                                    pl plVar5 = plVar2;
                                    if (objH3 == kh.k) {
                                        a(plVar5, i3);
                                        break;
                                    }
                                    if (objH3 == kh.m) {
                                        if (andIncrement2 < ihVar.r()) {
                                            plVar5.b();
                                        }
                                        plVar4 = plVar5;
                                    } else {
                                        if (objH3 == kh.l) {
                                            throw new IllegalStateException("unexpected");
                                        }
                                        plVar5.b();
                                        this.a = objH3;
                                        this.b = null;
                                        bool = Boolean.TRUE;
                                        Function1<Object, w82> function1 = ihVar.onUndeliveredElement;
                                        if (function1 != null) {
                                            dhVar = new dh(function1, objH3, b);
                                        }
                                    }
                                }
                            } else {
                                plVar.b();
                                this.a = objH2;
                                this.b = null;
                                bool = Boolean.TRUE;
                                Function1<Object, w82> function2 = ihVar.onUndeliveredElement;
                                if (function2 != null) {
                                    dhVar = new dh(function2, objH2, b);
                                }
                            }
                            gjVarH.h(bool, dhVar);
                            break;
                        }
                        a(plVar, i2);
                        return gjVarH.u();
                    } catch (Throwable th) {
                        gjVarH.B();
                        throw th;
                    }
                }
                if (andIncrement < ihVar.r()) {
                    plVar.b();
                }
                plVar3 = plVar;
            }
        }
        return Boolean.valueOf(z);
    }
}
