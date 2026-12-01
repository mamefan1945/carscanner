package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final /* synthetic */ class fj implements hf0 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ fj(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // defpackage.hf0
    public final Object c(Object obj, Object obj2, Object obj3) {
        byte b = this.a;
        Object obj4 = this.b;
        switch (b) {
            case 0:
                ((kc) obj4).invoke((Throwable) obj);
                break;
            default:
                ((ms1) obj4).d();
                break;
        }
        return w82.INSTANCE;
    }
}
