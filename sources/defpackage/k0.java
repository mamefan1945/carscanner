package defpackage;

import java.util.Arrays;
import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.StateFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class k0 {
    public m0[] a;
    public int b;
    public int c;
    public fz1 d;

    public final m0 b() {
        m0 m0VarC;
        fz1 fz1Var;
        synchronized (this) {
            try {
                m0[] m0VarArrD = this.a;
                if (m0VarArrD == null) {
                    m0VarArrD = d();
                    this.a = m0VarArrD;
                } else if (this.b >= m0VarArrD.length) {
                    Object[] objArrCopyOf = Arrays.copyOf(m0VarArrD, m0VarArrD.length * 2);
                    this.a = (m0[]) objArrCopyOf;
                    m0VarArrD = (m0[]) objArrCopyOf;
                }
                int i = this.c;
                do {
                    m0VarC = m0VarArrD[i];
                    if (m0VarC == null) {
                        m0VarC = c();
                        m0VarArrD[i] = m0VarC;
                    }
                    i++;
                    if (i >= m0VarArrD.length) {
                        i = 0;
                    }
                } while (!m0VarC.a(this));
                this.c = i;
                this.b++;
                fz1Var = this.d;
            } catch (Throwable th) {
                throw th;
            }
        }
        if (fz1Var != null) {
            fz1Var.s(1);
        }
        return m0VarC;
    }

    public m0 c() {
        ku1 ku1Var = new ku1();
        ku1Var.index = -1L;
        return ku1Var;
    }

    public m0[] d() {
        return new ku1[2];
    }

    public final void e(m0 m0Var) {
        fz1 fz1Var;
        int i;
        Continuation[] continuationArrB;
        synchronized (this) {
            try {
                int i2 = this.b - 1;
                this.b = i2;
                fz1Var = this.d;
                if (i2 == 0) {
                    this.c = 0;
                }
                m0Var.getClass();
                continuationArrB = m0Var.b(this);
            } catch (Throwable th) {
                throw th;
            }
        }
        for (Continuation continuation : continuationArrB) {
            if (continuation != null) {
                continuation.resumeWith(w82.INSTANCE);
            }
        }
        if (fz1Var != null) {
            fz1Var.s(-1);
        }
    }

    public final StateFlow getSubscriptionCount() {
        fz1 fz1Var;
        synchronized (this) {
            fz1Var = this.d;
            if (fz1Var == null) {
                int i = this.b;
                fz1Var = new fz1(1, Integer.MAX_VALUE, ch.DROP_OLDEST);
                fz1Var.tryEmit(Integer.valueOf(i));
                this.d = fz1Var;
            }
        }
        return fz1Var;
    }
}
