package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lo2 extends gn2 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ lo2(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // defpackage.gn2
    public final void zza() {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                up2 up2Var = (up2) obj;
                if (up2Var.n != null) {
                    up2Var.b.d("Unbind from service.", new Object[0]);
                    up2Var.a.unbindService(up2Var.m);
                    up2Var.g = false;
                    up2Var.n = null;
                    up2Var.m = null;
                }
                up2Var.d();
                break;
            default:
                up2 up2Var2 = (up2) ((pp2) obj).b;
                up2Var2.b.d("unlinkToDeath", new Object[0]);
                up2Var2.n.asBinder().unlinkToDeath(up2Var2.k, 0);
                up2Var2.n = null;
                up2Var2.g = false;
                break;
        }
    }
}
