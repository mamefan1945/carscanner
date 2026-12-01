package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zk3 extends pi3 {
    public final /* synthetic */ rl3 h;

    public zk3(rl3 rl3Var) {
        this.h = rl3Var;
    }

    @Override // defpackage.pi3
    public final String b() {
        bj3 bj3Var = (bj3) this.h.a.get();
        return bj3Var == null ? "Completer object has been garbage collected, future will fail soon" : b2.q("tag=[", String.valueOf(bj3Var.a), "]");
    }
}
