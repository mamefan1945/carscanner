package defpackage;

import java.lang.reflect.InvocationTargetException;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class sq extends ih {
    public final ch q;

    public sq(int i, ch chVar) {
        super(i);
        this.q = chVar;
        if (chVar == ch.SUSPEND) {
            jj1.l(pj1.a(ih.class).getSimpleName(), "This implementation does not support suspension for senders, use ", " instead");
            throw null;
        }
        if (i >= 1) {
            return;
        }
        p5.i(b2.k(i, "Buffered channel capacity must be at least 1, but ", " was specified"));
        throw null;
    }

    public final Object L(Object obj, boolean z) throws IllegalAccessException, InvocationTargetException {
        Function1<Object, w82> function1;
        tp tpVarC;
        if (this.q == ch.DROP_LATEST) {
            Object objJ = super.j(obj);
            if (!(objJ instanceof nl) || (objJ instanceof ll)) {
                return objJ;
            }
            if (z && (function1 = this.onUndeliveredElement) != null && (tpVarC = ah2.c(function1, obj, null)) != null) {
                throw tpVarC;
            }
            ml mlVar = ol.Companion;
            w82 w82Var = w82.INSTANCE;
            mlVar.getClass();
            return w82Var;
        }
        Object obj2 = obj;
        Object obj3 = kh.BUFFERED;
        pl plVar = (pl) ih.f.get(this);
        while (true) {
            long andIncrement = ih.b.getAndIncrement(this);
            long j = 1152921504606846975L & andIncrement;
            boolean zU = u(andIncrement, false);
            int i = kh.SEGMENT_SIZE;
            long j2 = i;
            long j3 = j / j2;
            int i2 = (int) (j % j2);
            if (plVar.id != j3) {
                pl plVarL = l(j3, plVar);
                if (plVarL != null) {
                    plVar = plVarL;
                } else if (zU) {
                    ml mlVar2 = ol.Companion;
                    Throwable thQ = q();
                    mlVar2.getClass();
                    return new ll(thQ);
                }
            }
            int I = I(plVar, i2, obj2, j, obj3, zU);
            if (I == 0) {
                plVar.b();
                ml mlVar3 = ol.Companion;
                w82 w82Var2 = w82.INSTANCE;
                mlVar3.getClass();
                return w82Var2;
            }
            if (I == 1) {
                ml mlVar4 = ol.Companion;
                w82 w82Var3 = w82.INSTANCE;
                mlVar4.getClass();
                return w82Var3;
            }
            if (I == 2) {
                if (zU) {
                    plVar.i();
                    ml mlVar5 = ol.Companion;
                    Throwable thQ2 = q();
                    mlVar5.getClass();
                    return new ll(thQ2);
                }
                ee2 ee2Var = obj3 instanceof ee2 ? (ee2) obj3 : null;
                if (ee2Var != null) {
                    ee2Var.a(plVar, i2 + i);
                }
                g((plVar.id * j2) + ((long) i2));
                ml mlVar6 = ol.Companion;
                w82 w82Var4 = w82.INSTANCE;
                mlVar6.getClass();
                return w82Var4;
            }
            if (I == 3) {
                my1.k("unexpected");
                return null;
            }
            if (I == 4) {
                if (j < p()) {
                    plVar.b();
                }
                ml mlVar7 = ol.Companion;
                Throwable thQ3 = q();
                mlVar7.getClass();
                return new ll(thQ3);
            }
            if (I == 5) {
                plVar.b();
            }
            obj2 = obj;
        }
    }

    @Override // defpackage.ih, defpackage.qs1
    public final Object j(Object obj) {
        return L(obj, false);
    }

    @Override // defpackage.ih, defpackage.qs1
    public final Object k(Object obj, Continuation continuation) throws Throwable {
        tp tpVarC;
        if (!(L(obj, true) instanceof ll)) {
            return w82.INSTANCE;
        }
        Function1<Object, w82> function1 = this.onUndeliveredElement;
        if (function1 == null || (tpVarC = ah2.c(function1, obj, null)) == null) {
            throw q();
        }
        e03.a(tpVarC, q());
        throw tpVarC;
    }

    @Override // defpackage.ih
    public final boolean x() {
        return this.q == ch.DROP_OLDEST;
    }
}
