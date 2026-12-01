package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class n60 extends p60 {
    public final gj b;
    public final /* synthetic */ r60 c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public n60(r60 r60Var, long j, gj gjVar) {
        super(j);
        this.c = r60Var;
        this.b = gjVar;
    }

    @Override // java.lang.Runnable
    public final void run() {
        this.b.f(this.c, w82.INSTANCE);
    }

    @Override // defpackage.p60
    public final String toString() {
        return super.toString() + this.b;
    }
}
