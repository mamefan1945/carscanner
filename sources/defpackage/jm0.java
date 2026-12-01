package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class jm0 extends pl1 {
    public byte b;
    public final /* synthetic */ qm0 c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public jm0(c02 c02Var, qm0 qm0Var) {
        super(c02Var);
        this.c = qm0Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        byte b = this.b;
        if (b == 0) {
            this.b = (byte) 1;
            d72.y(obj);
            qm0 qm0Var = this.c;
            d72.e(1, qm0Var);
            return qm0Var.invoke(this);
        }
        if (b != 1) {
            my1.k("This coroutine had already completed");
            return null;
        }
        this.b = (byte) 2;
        d72.y(obj);
        return obj;
    }
}
