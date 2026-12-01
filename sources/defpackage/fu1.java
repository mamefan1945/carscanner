package defpackage;

import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class fu1 implements b00 {
    public final Continuation<w82> cont;
    public final iu1 flow;
    public long index;
    public final Object value;

    public fu1(iu1 iu1Var, long j, Object obj, gj gjVar) {
        this.flow = iu1Var;
        this.index = j;
        this.value = obj;
        this.cont = gjVar;
    }

    @Override // defpackage.b00
    public final void e() {
        iu1 iu1Var = this.flow;
        synchronized (iu1Var) {
            if (this.index >= iu1Var.l()) {
                Object[] objArr = iu1Var.h;
                objArr.getClass();
                long j = this.index;
                if (objArr[((int) j) & (objArr.length - 1)] == this) {
                    ju1.c(objArr, j, ju1.NO_VALUE);
                    iu1Var.g();
                }
            }
        }
    }
}
