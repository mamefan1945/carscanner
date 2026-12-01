package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qu2 extends vu2 {
    public final transient int f;
    public final transient int g;
    public final /* synthetic */ vu2 h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public qu2(vu2 vu2Var, int i, int i2) {
        super((byte) 1);
        this.h = vu2Var;
        this.f = i;
        this.g = i2;
    }

    @Override // defpackage.em2
    public final int e() {
        return this.h.g() + this.f + this.g;
    }

    @Override // defpackage.em2
    public final int g() {
        return this.h.g() + this.f;
    }

    @Override // java.util.List
    public final Object get(int i) {
        vo.s(i, this.g);
        return this.h.get(i + this.f);
    }

    @Override // defpackage.em2
    public final Object[] i() {
        return this.h.i();
    }

    @Override // defpackage.vu2, java.util.List
    /* JADX INFO: renamed from: k */
    public final vu2 subList(int i, int i2) {
        vo.v(i, i2, this.g);
        int i3 = this.f;
        return this.h.subList(i + i3, i2 + i3);
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final int size() {
        return this.g;
    }
}
