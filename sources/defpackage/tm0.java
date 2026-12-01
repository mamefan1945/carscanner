package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class tm0 extends jn0 {
    public static final /* synthetic */ long e = qb.a.objectFieldOffset(tm0.class.getDeclaredField("_invoked$volatile"));
    private volatile /* synthetic */ int _invoked$volatile;
    public final qm0 d;

    public tm0(qm0 qm0Var) {
        this.d = qm0Var;
    }

    @Override // defpackage.jn0
    public final boolean m() {
        return true;
    }

    @Override // defpackage.jn0
    public final void n(Throwable th) {
        if (qb.a.compareAndSwapInt(this, e, 0, 1)) {
            this.d.invoke(th);
        }
    }
}
