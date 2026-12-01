package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class da0 extends ea0 {
    public final /* synthetic */ byte e;
    public final /* synthetic */ ha0 f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ da0(ha0 ha0Var, byte b) {
        super(ha0Var);
        this.e = b;
        this.f = ha0Var;
    }

    @Override // defpackage.ea0
    public final float a() {
        float f;
        float f2;
        byte b = this.e;
        ha0 ha0Var = this.f;
        switch (b) {
            case 0:
                f = ha0Var.h;
                f2 = ha0Var.i;
                break;
            case 1:
                f = ha0Var.h;
                f2 = ha0Var.j;
                break;
            default:
                return ha0Var.h;
        }
        return f + f2;
    }
}
