package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class s40 implements qk0 {
    public final boolean a;

    public s40(boolean z) {
        this.a = z;
    }

    @Override // defpackage.qk0
    public final boolean a() {
        return this.a;
    }

    @Override // defpackage.qk0
    public final y61 c() {
        return null;
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("Empty{");
        sb.append(this.a ? "Active" : "New");
        sb.append('}');
        return sb.toString();
    }
}
