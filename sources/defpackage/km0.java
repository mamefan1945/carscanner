package defpackage;

import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class km0 extends ss {
    public byte d;
    public final /* synthetic */ qm0 e;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public km0(c02 c02Var, CoroutineContext coroutineContext, qm0 qm0Var) {
        super(c02Var, coroutineContext);
        this.e = qm0Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        byte b = this.d;
        if (b == 0) {
            this.d = (byte) 1;
            d72.y(obj);
            qm0 qm0Var = this.e;
            d72.e(1, qm0Var);
            return qm0Var.invoke(this);
        }
        if (b != 1) {
            my1.k("This coroutine had already completed");
            return null;
        }
        this.d = (byte) 2;
        d72.y(obj);
        return obj;
    }
}
