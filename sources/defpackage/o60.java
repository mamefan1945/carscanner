package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class o60 extends p60 {
    public final Runnable b;

    public o60(Runnable runnable, long j) {
        super(j);
        this.b = runnable;
    }

    @Override // java.lang.Runnable
    public final void run() {
        this.b.run();
    }

    @Override // defpackage.p60
    public final String toString() {
        return super.toString() + this.b;
    }
}
